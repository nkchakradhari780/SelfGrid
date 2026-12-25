using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Reviews.Domain;

public sealed class PeriodReview : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string PeriodType { get; set; } = "weekly"; // daily, weekly, monthly, quarterly, yearly
    public DateOnly PeriodStart { get; set; }
    public DateOnly PeriodEnd { get; set; }
    public string TimezoneId { get; set; } = "Asia/Kolkata";
    public string Status { get; set; } = "draft"; // draft, final, revised
    public int ReviewVersion { get; set; } = 1;
    public string MetricsSnapshotJson { get; set; } = "{}";
    public string? UserReflection { get; set; }
    public DateTimeOffset? FinalizedAtUtc { get; set; }
}

public sealed class ImprovementAction : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid ReviewId { get; set; }
    public string LifeArea { get; set; } = "productivity";
    public string ProblemSummary { get; set; } = string.Empty;
    public string? BaselineMetric { get; set; }
    public string? TargetMetric { get; set; }
    public DateOnly? DueDate { get; set; }
    public string Status { get; set; } = "proposed"; // proposed, accepted, rejected, deferred, completed
    public string? OutcomeNotes { get; set; }
}
