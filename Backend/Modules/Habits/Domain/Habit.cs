using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Habits.Domain;

public sealed class Habit : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid? GoalId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string LifeArea { get; set; } = "habits";
    public string RecurrenceType { get; set; } = "daily"; // daily, weekly, custom
    public string MetricKind { get; set; } = "boolean"; // boolean, numeric, duration
    public decimal TargetValue { get; set; } = 1;
    public string Unit { get; set; } = "count";
    public bool IsPaused { get; set; }
    public int CurrentStreak { get; set; }
    public int LongestStreak { get; set; }
}

public sealed class HabitLog
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public Guid HabitId { get; set; }
    public DateOnly LocalDate { get; set; }
    public decimal Value { get; set; } = 1;
    public bool IsRestDay { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset LoggedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
