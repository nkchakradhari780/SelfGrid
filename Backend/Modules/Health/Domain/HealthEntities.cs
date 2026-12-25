using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Health.Domain;

public sealed class WorkoutLog : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string WorkoutType { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class SleepLog : BaseEntity
{
    public Guid OwnerId { get; set; }
    public DateTimeOffset SleepStartUtc { get; set; }
    public DateTimeOffset SleepEndUtc { get; set; }
    public int DurationMinutes { get; set; }
    public int? QualityRating { get; set; } // 1..5
}

public sealed class MealLog : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string MealType { get; set; } = "lunch"; // breakfast, lunch, dinner, snack
    public string Description { get; set; } = string.Empty;
    public int? Calories { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class WaterLog : BaseEntity
{
    public Guid OwnerId { get; set; }
    public int Milliliters { get; set; }
    public DateOnly LocalDate { get; set; }
}
