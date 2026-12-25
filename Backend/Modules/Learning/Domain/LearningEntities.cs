using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Learning.Domain;

public sealed class Skill : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Name { get; set; } = string.Empty;
    public string Category { get; set; } = "technical";
    public int TargetHours { get; set; } = 50;
    public int TotalMinutesLogged { get; set; }
}

public sealed class LearningSession : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid SkillId { get; set; }
    public string Topic { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class LearningTopic : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid SkillId { get; set; }
    public string Title { get; set; } = string.Empty;
    public int OrderIndex { get; set; }
    public string Status { get; set; } = "pending"; // pending, in_progress, mastered
}

public sealed class LearningAssessment : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid SkillId { get; set; }
    public string Title { get; set; } = string.Empty;
    public decimal ScorePercent { get; set; }
    public DateTimeOffset AssessedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
