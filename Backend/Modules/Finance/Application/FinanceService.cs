using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Finance.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Finance.Application;

public sealed class FinanceService(AppDbContext db, IActivityService activityService) : IFinanceService
{
    public async Task<IReadOnlyList<FinanceAccount>> ListAccountsAsync(Guid ownerId, CancellationToken ct) =>
        await db.FinanceAccounts.Where(a => a.OwnerId == ownerId).OrderBy(a => a.Name).ToListAsync(ct);

    public async Task<FinanceAccount> CreateAccountAsync(Guid ownerId, CreateAccountRequest request, CancellationToken ct)
    {
        var account = new FinanceAccount
        {
            OwnerId = ownerId,
            Name = request.Name.Trim(),
            AccountType = request.AccountType.Trim(),
            CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant(),
            Balance = request.InitialBalance
        };
        db.FinanceAccounts.Add(account);
        await db.SaveChangesAsync(ct);
        return account;
    }

    public async Task<FinanceTransaction> RecordTransactionAsync(
        Guid ownerId, CreateTransactionRequest request, CancellationToken ct)
    {
        var kind = request.Kind.Trim().ToLowerInvariant();
        if (kind is not ("income" or "expense"))
            throw new DomainException("Kind must be 'income' or 'expense'.");

        var account = await db.FinanceAccounts.FirstOrDefaultAsync(a => a.Id == request.AccountId && a.OwnerId == ownerId, ct)
                      ?? throw new KeyNotFoundException("Account not found.");

        account.Balance += kind == "income" ? request.Amount : -request.Amount;
        account.UpdatedAtUtc = DateTimeOffset.UtcNow;
        account.Version++;

        var tx = new FinanceTransaction
        {
            OwnerId = ownerId,
            AccountId = account.Id,
            Kind = kind,
            Category = request.Category.Trim(),
            Amount = request.Amount,
            LocalDate = request.LocalDate,
            Notes = request.Notes?.Trim()
        };
        db.FinanceTransactions.Add(tx);

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        // Recordkeeping contribution (CG-01: measures logging, not spending volume; no XP for spending)
        await activityService.UpsertAsync(new UpsertActivityCommand(
            OwnerId: ownerId,
            SourceModule: "finance",
            SourceType: "finance_transaction",
            SourceId: tx.Id,
            OccurrenceId: null,
            SourceVersion: tx.Version,
            ActivityKind: "finance_logged",
            LifeArea: "finance",
            Title: $"Finance {kind}: {tx.Category}",
            OccurredAtUtc: DateTimeOffset.UtcNow,
            TimezoneId: tz,
            DurationSeconds: null,
            Status: "completed"), ct);

        await db.SaveChangesAsync(ct);
        return tx;
    }

    public async Task<(FinanceTransaction Out, FinanceTransaction In)> TransferAsync(
        Guid ownerId, TransferRequest request, CancellationToken ct)
    {
        if (request.FromAccountId == request.ToAccountId)
            throw new DomainException("Source and destination accounts must differ.");

        var from = await db.FinanceAccounts.FirstOrDefaultAsync(a => a.Id == request.FromAccountId && a.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Source account not found.");
        var to = await db.FinanceAccounts.FirstOrDefaultAsync(a => a.Id == request.ToAccountId && a.OwnerId == ownerId, ct)
                 ?? throw new KeyNotFoundException("Destination account not found.");

        from.Balance -= request.Amount;
        to.Balance += request.Amount;
        from.Version++;
        to.Version++;

        var groupId = Guid.NewGuid();
        var txOut = new FinanceTransaction
        {
            OwnerId = ownerId,
            AccountId = from.Id,
            Kind = "transfer_out",
            Category = "transfer",
            Amount = request.Amount,
            LocalDate = request.LocalDate,
            Notes = request.Notes?.Trim(),
            TransferGroupId = groupId
        };
        var txIn = new FinanceTransaction
        {
            OwnerId = ownerId,
            AccountId = to.Id,
            Kind = "transfer_in",
            Category = "transfer",
            Amount = request.Amount,
            LocalDate = request.LocalDate,
            Notes = request.Notes?.Trim(),
            TransferGroupId = groupId
        };

        db.FinanceTransactions.AddRange(txOut, txIn);
        await db.SaveChangesAsync(ct);
        return (txOut, txIn);
    }

    public async Task<FinanceBudget> UpsertBudgetAsync(Guid ownerId, UpsertBudgetRequest request, CancellationToken ct)
    {
        var category = request.Category.Trim();
        var existing = await db.FinanceBudgets.FirstOrDefaultAsync(
            b => b.OwnerId == ownerId && b.Category == category && b.Year == request.Year && b.Month == request.Month, ct);

        if (existing is not null)
        {
            existing.LimitAmount = request.LimitAmount;
            existing.UpdatedAtUtc = DateTimeOffset.UtcNow;
            existing.Version++;
            await db.SaveChangesAsync(ct);
            return existing;
        }

        var budget = new FinanceBudget
        {
            OwnerId = ownerId,
            Category = category,
            Year = request.Year,
            Month = request.Month,
            LimitAmount = request.LimitAmount
        };
        db.FinanceBudgets.Add(budget);
        await db.SaveChangesAsync(ct);
        return budget;
    }

    public async Task<IReadOnlyList<FinanceTransaction>> ListTransactionsAsync(
        Guid ownerId, int? year, int? month, CancellationToken ct)
    {
        var query = db.FinanceTransactions.Where(t => t.OwnerId == ownerId);
        if (year.HasValue)
            query = query.Where(t => t.LocalDate.Year == year.Value);
        if (month.HasValue)
            query = query.Where(t => t.LocalDate.Month == month.Value);

        return await query
            .OrderByDescending(t => t.LocalDate)
            .ThenByDescending(t => t.CreatedAtUtc)
            .Take(100)
            .ToListAsync(ct);
    }

    public async Task<IReadOnlyList<FinanceBudgetProgressDto>> ListBudgetsAsync(
        Guid ownerId, int year, int month, CancellationToken ct)
    {
        var budgets = await db.FinanceBudgets
            .Where(b => b.OwnerId == ownerId && b.Year == year && b.Month == month)
            .OrderBy(b => b.Category)
            .ToListAsync(ct);

        var expenses = await db.FinanceTransactions
            .Where(t => t.OwnerId == ownerId
                        && t.Kind == "expense"
                        && t.LocalDate.Year == year
                        && t.LocalDate.Month == month)
            .ToListAsync(ct);

        var spentByCategory = expenses
            .GroupBy(t => t.Category.Trim().ToLowerInvariant())
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Amount));

        return budgets
            .Select(b => new FinanceBudgetProgressDto(
                b.Id,
                b.Category,
                b.Year,
                b.Month,
                b.LimitAmount,
                spentByCategory.GetValueOrDefault(b.Category.Trim().ToLowerInvariant(), 0m)))
            .ToList();
    }

    public async Task<FinanceSummaryDto> GetSummaryAsync(
        Guid ownerId, int year, int month, CancellationToken ct)
    {
        var totalBalance = await db.FinanceAccounts
            .Where(a => a.OwnerId == ownerId)
            .SumAsync(a => (decimal?)a.Balance, ct) ?? 0m;

        var monthTxs = await db.FinanceTransactions
            .Where(t => t.OwnerId == ownerId
                        && t.LocalDate.Year == year
                        && t.LocalDate.Month == month
                        && (t.Kind == "income" || t.Kind == "expense"))
            .ToListAsync(ct);

        var totalIncome = monthTxs.Where(t => t.Kind == "income").Sum(t => t.Amount);
        var totalExpense = monthTxs.Where(t => t.Kind == "expense").Sum(t => t.Amount);

        return new FinanceSummaryDto(
            year,
            month,
            totalBalance,
            totalIncome,
            totalExpense,
            totalIncome - totalExpense);
    }
}
