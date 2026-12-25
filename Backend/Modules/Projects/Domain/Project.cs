using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Projects.Domain;

public sealed class Project : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string Status { get; set; } = "active"; // idea, active, paused, completed, archived
    public int DailyTargetMinutes { get; set; }
    public int WeeklyTargetMinutes { get; set; }
    public DateOnly? TargetDate { get; set; }
}

public sealed class ProjectIdea : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public Guid? PromotedProjectId { get; set; }
}

public sealed class ProjectMilestone : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly? TargetDate { get; set; }
    public bool IsAccepted { get; set; }
    public DateTimeOffset? AcceptedAtUtc { get; set; }
}

public sealed class ProjectWorkSession : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid ProjectId { get; set; }
    public Guid? LinkedTaskId { get; set; }
    public Guid? LinkedSkillId { get; set; }
    public string Summary { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; }
}
