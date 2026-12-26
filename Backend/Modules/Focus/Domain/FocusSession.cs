using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Focus.Domain;

public sealed class FocusSession : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Mode { get; set; } = "pomodoro"; // pomodoro, countdown, stopwatch, deep_work, time_block
    public string LifeArea { get; set; } = "focus";
    public Guid? PrimaryCategoryId { get; set; }
    public Guid? TaskId { get; set; }
    public Guid? ProjectId { get; set; }
    public Guid? SkillId { get; set; }
    public Guid? ScheduleBlockId { get; set; }
    public int? TargetDurationMinutes { get; set; }
    public string? Notes { get; set; }
    public bool IsLongSessionConfirmed { get; set; }
    public string Status { get; set; } = "running"; // running, paused, completed, discarded
    public DateTimeOffset StartedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset? LastResumedAtUtc { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
    public int AccumulatedActiveSeconds { get; set; }
}
