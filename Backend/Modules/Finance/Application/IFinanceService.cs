using System.ComponentModel.DataAnnotations;
using Backend.Modules.Finance.Domain;

namespace Backend.Modules.Finance.Application;

public sealed record CreateAccountRequest(
    [Required, MaxLength(120)] string Name,
    [MaxLength(32)] string AccountType = "bank",
    [StringLength(3, MinimumLength = 3)] string CurrencyCode = "INR",
    decimal InitialBalance = 0m);

public sealed record CreateTransactionRequest(
    Guid AccountId,
    [Required, MaxLength(16)] string Kind, // income, expense
    [Required, MaxLength(64)] string Category,
    [Range(0.01, 100000000)] decimal Amount,
    DateOnly LocalDate,
    [MaxLength(300)] string? Notes = null);

public sealed record TransferRequest(
    Guid FromAccountId,
    Guid ToAccountId,
    [Range(0.01, 100000000)] decimal Amount,
    DateOnly LocalDate,
    [MaxLength(300)] string? Notes = null);

public sealed record UpsertBudgetRequest(
    [Required, MaxLength(64)] string Category,
    [Range(2020, 2100)] int Year,
    [Range(1, 12)] int Month,
    [Range(0.01, 100000000)] decimal LimitAmount);

public sealed record FinanceBudgetProgressDto(
    Guid Id,
    string Category,
    int Year,
    int Month,
    decimal LimitAmount,
    decimal SpentAmount);

public sealed record FinanceSummaryDto(
    int Year,
    int Month,
    decimal TotalBalance,
    decimal TotalIncome,
    decimal TotalExpense,
    decimal NetCashFlow);

public interface IFinanceService
{
    Task<IReadOnlyList<FinanceAccount>> ListAccountsAsync(Guid ownerId, CancellationToken ct);
    Task<FinanceAccount> CreateAccountAsync(Guid ownerId, CreateAccountRequest request, CancellationToken ct);
    Task<IReadOnlyList<FinanceTransaction>> ListTransactionsAsync(Guid ownerId, int? year, int? month, CancellationToken ct);
    Task<FinanceTransaction> RecordTransactionAsync(Guid ownerId, CreateTransactionRequest request, CancellationToken ct);
    Task<(FinanceTransaction Out, FinanceTransaction In)> TransferAsync(Guid ownerId, TransferRequest request, CancellationToken ct);
    Task<IReadOnlyList<FinanceBudgetProgressDto>> ListBudgetsAsync(Guid ownerId, int year, int month, CancellationToken ct);
    Task<FinanceBudget> UpsertBudgetAsync(Guid ownerId, UpsertBudgetRequest request, CancellationToken ct);
    Task<FinanceSummaryDto> GetSummaryAsync(Guid ownerId, int year, int month, CancellationToken ct);
}
