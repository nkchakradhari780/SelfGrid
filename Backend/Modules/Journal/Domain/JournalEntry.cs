using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Journal.Domain;

public sealed class JournalEntry : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string PeriodType { get; set; } = "daily"; // daily, weekly, monthly, yearly
    public DateOnly LocalDate { get; set; }
    public string Content { get; set; } = string.Empty;
    public int? MoodScore { get; set; } // 1..5
    public int? EnergyScore { get; set; } // 1..5
    public bool IsPrivate { get; set; } = true;
}
