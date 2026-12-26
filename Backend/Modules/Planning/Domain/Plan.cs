using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Planning.Domain;

public sealed class Mission : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Status { get; set; } = "active";
}

public sealed class Plan : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid? MissionId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Horizon { get; set; } = "weekly"; // yearly, quarterly, monthly, weekly, daily
    public DateOnly StartDate { get; set; }
    public DateOnly EndDate { get; set; }
    public string Status { get; set; } = "published"; // draft, published, archived
    public Guid? PredecessorPlanId { get; set; }
    public DateTimeOffset? PublishedAtUtc { get; set; }
    public int ActiveVersionNumber { get; set; } = 1;
}

public sealed class PlanVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public Guid PlanId { get; set; }
    public int VersionNumber { get; set; }
    public string Summary { get; set; } = string.Empty;
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ScheduleBlock : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid PlanId { get; set; }
    public int PlanVersionNumber { get; set; }
    public Guid LogicalBlockId { get; set; } = Guid.NewGuid();
    public bool IsDraft { get; set; }
    public string Title { get; set; } = string.Empty;
    public string LifeArea { get; set; } = "productivity";
    public string BlockKind { get; set; } = "Flexible"; // Fixed, Flexible, Buffer
    public string Status { get; set; } = "Scheduled"; // Scheduled, Completed, Partial, Missed, Skipped, Excused, Cancelled, Rescheduled
    public string? StatusReason { get; set; }
    public DateOnly Date { get; set; }
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string TimezoneId { get; set; } = "Asia/Kolkata";
    public int PlannedDurationMinutes { get; set; }
    public Guid? CategoryId { get; set; }
    public Guid? TaskId { get; set; }
    public Guid? HabitId { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? SkillId { get; set; }
    public Guid? GoalId { get; set; }
    public Guid? OriginTemplateRuleId { get; set; }
    public string? OccurrenceKey { get; set; }
    public Guid? RescheduledFromBlockId { get; set; }
}

public sealed class TargetVersion
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public string LifeArea { get; set; } = string.Empty;
    public string MetricKey { get; set; } = string.Empty;
    public decimal TargetValue { get; set; }
    public string Unit { get; set; } = "minutes";
    public DateOnly EffectiveFrom { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
