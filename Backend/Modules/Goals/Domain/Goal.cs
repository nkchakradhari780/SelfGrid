using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Goals.Domain;

public sealed class Goal : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid? ParentGoalId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string LifeArea { get; set; } = "productivity";
    public string Horizon { get; set; } = "annual"; // vision, long_term, annual, quarterly
    public string Status { get; set; } = "active"; // active, paused, completed, archived
    public DateOnly? TargetDate { get; set; }
    public decimal ProgressPercent { get; set; }
}

public sealed class GoalMilestone : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid GoalId { get; set; }
    public string Title { get; set; } = string.Empty;
    public DateOnly? DueDate { get; set; }
    public bool IsCompleted { get; set; }
    public DateTimeOffset? CompletedAtUtc { get; set; }
}
