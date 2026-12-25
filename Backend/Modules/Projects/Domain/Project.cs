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

public sealed class ProjectDeliverable : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Status { get; set; } = "planned"; // planned, in_progress, delivered
}

public sealed class ProjectRelease : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid ProjectId { get; set; }
    public string VersionTag { get; set; } = string.Empty;
    public string? Notes { get; set; }
    public DateTimeOffset ReleasedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ProjectRisk : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid ProjectId { get; set; }
    public string Description { get; set; } = string.Empty;
    public string Severity { get; set; } = "medium"; // low, medium, high
    public string Status { get; set; } = "open"; // open, mitigated, closed
}
