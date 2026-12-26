using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Planning.Domain;

public sealed class ScheduleTemplate : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "active"; // active, archived
    public bool IsDefault { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
}

public sealed class TemplateRule : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid TemplateId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string LifeArea { get; set; } = "productivity";
    public string BlockKind { get; set; } = "Flexible"; // Fixed, Flexible, Buffer
    public string WeekdaysCsv { get; set; } = "1,2,3,4,5"; // ISO 1=Mon .. 7=Sun
    public TimeOnly StartTime { get; set; }
    public TimeOnly EndTime { get; set; }
    public string TimezoneId { get; set; } = "Asia/Kolkata";
    public Guid? CategoryId { get; set; }
    public Guid? TaskId { get; set; }
    public Guid? HabitId { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? SkillId { get; set; }
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public bool IsActive { get; set; } = true;
}

public sealed class ScheduleOverride : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid TemplateRuleId { get; set; }
    public DateOnly OccurrenceDate { get; set; }
    public string OverrideType { get; set; } = "Modified"; // Modified, Skipped
    public TimeOnly? StartTime { get; set; }
    public TimeOnly? EndTime { get; set; }
    public string? Title { get; set; }
    public string? Reason { get; set; }
}

public sealed class BlockActualLink : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid ScheduleBlockId { get; set; }
    public string SourceType { get; set; } = "focus_session"; // focus_session, time_log, activity
    public Guid SourceId { get; set; }
    public int AllocatedMinutes { get; set; }
    public string? Notes { get; set; }
}

public sealed class DailyPriorityLink : BaseEntity
{
    public Guid OwnerId { get; set; }
    public DateOnly Date { get; set; }
    public Guid? TaskId { get; set; }
    public Guid? GoalId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int Rank { get; set; } = 1;
}
