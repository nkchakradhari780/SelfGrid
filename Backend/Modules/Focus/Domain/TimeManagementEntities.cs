using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Focus.Domain;

public sealed class FocusSegment
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public Guid FocusSessionId { get; set; }
    public string SegmentType { get; set; } = "active"; // active, paused, break
    public DateTimeOffset StartUtc { get; set; }
    public DateTimeOffset? EndUtc { get; set; }
}

public sealed class TimeCategory : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid? ParentId { get; set; }
    public string Slug { get; set; } = string.Empty;
    public string Name { get; set; } = string.Empty;
    public string LifeArea { get; set; } = "general";
    public string DisplayColor { get; set; } = "#6366f1";
    public bool IsSystem { get; set; }
    public bool IsArchived { get; set; }
    public bool IsPrivate { get; set; }
    public int SortOrder { get; set; }
}

public sealed class TimeBudgetVersion : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid CategoryId { get; set; }
    public string PeriodType { get; set; } = "daily"; // daily, weekly, monthly
    public string Kind { get; set; } = "target"; // target, limit
    public int Minutes { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public bool CountsDurationOnly { get; set; } = true;
    public bool IsArchived { get; set; }
}

public sealed class TimeLog : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string PrecisionMode { get; set; } = "Interval"; // Interval, DurationOnly
    public DateTimeOffset? StartUtc { get; set; }
    public DateTimeOffset? EndUtc { get; set; }
    public DateOnly LocalDate { get; set; }
    public string TimezoneAtOccurrence { get; set; } = "Asia/Kolkata";
    public int DurationSeconds { get; set; }
    public Guid? PrimaryCategoryId { get; set; }
    public string LifeArea { get; set; } = "general";
    public string Source { get; set; } = "manual"; // manual, audit_gap, import
    public Guid? SourceActivityId { get; set; }
    public Guid? TaskId { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? SkillId { get; set; }
    public Guid? ScheduleBlockId { get; set; }
    public string? ClientId { get; set; }
    public string? Notes { get; set; }
    public bool IsOverlapResolved { get; set; }
    public bool IsDeleted { get; set; }
}

public sealed class DistractionLog : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid? FocusSessionId { get; set; }
    public DateOnly LocalDate { get; set; }
    public string Trigger { get; set; } = string.Empty;
    public string Category { get; set; } = "interruption";
    public int? DurationMinutes { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public string? Notes { get; set; }
}

public sealed class ScreenTimeLog : BaseEntity
{
    public Guid OwnerId { get; set; }
    public DateOnly LocalDate { get; set; }
    public string AppOrCategory { get; set; } = string.Empty;
    public int Minutes { get; set; }
    public bool IsIntentional { get; set; }
    public string Source { get; set; } = "manual"; // manual
    public DateTimeOffset? StartUtc { get; set; }
    public DateTimeOffset? EndUtc { get; set; }
    public string? Notes { get; set; }
}
