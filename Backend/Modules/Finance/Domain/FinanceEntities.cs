using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Finance.Domain;

public sealed class FinanceAccount : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string AccountType { get; set; } = "bank"; // bank, cash, wallet, investment
    public string CurrencyCode { get; set; } = "INR";
    public decimal Balance { get; set; }
}

public sealed class FinanceTransaction : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid AccountId { get; set; }
    public string Kind { get; set; } = "expense"; // income, expense, transfer_out, transfer_in
    public string Category { get; set; } = "general";
    public decimal Amount { get; set; }
    public DateOnly LocalDate { get; set; }
    public string? Notes { get; set; }
    public Guid? TransferGroupId { get; set; }
}

public sealed class FinanceBudget : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Category { get; set; } = string.Empty;
    public int Year { get; set; }
    public int Month { get; set; }
    public decimal LimitAmount { get; set; }
}
