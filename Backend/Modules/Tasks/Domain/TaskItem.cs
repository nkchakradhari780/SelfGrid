using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Tasks.Domain;

public sealed class TaskItem : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid? GoalId { get; set; }
    public Guid? ProjectId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Description { get; set; }
    public string LifeArea { get; set; } = "productivity";
    public string Priority { get; set; } = "medium"; // low, medium, high
    public string Status { get; set; } = "todo"; // todo, in_progress, completed, archived
    public DateOnly? DueDate { get; set; }
    public int? EstimatedMinutes { get; set; }
    public bool IsRecurring { get; set; }
    public string? RecurrenceRule { get; set; } // daily, weekly, weekdays
    public DateTimeOffset? CompletedAtUtc { get; set; }
}

public sealed class TaskChecklistItem
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public Guid TaskId { get; set; }
    public string Text { get; set; } = string.Empty;
    public bool IsDone { get; set; }
    public int OrderIndex { get; set; }
}
