namespace Backend.Modules.Analytics.Domain;

public sealed class ActivityProjection
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public string SourceModule { get; set; } = string.Empty;
    public string SourceType { get; set; } = string.Empty;
    public Guid SourceId { get; set; }
    public string OccurrenceId { get; set; } = string.Empty; // empty string for null-safe unique index
    public int SourceVersion { get; set; } = 1;
    public string ActivityKind { get; set; } = string.Empty;
    public string LifeArea { get; set; } = "productivity";
    public string Title { get; set; } = string.Empty;
    public DateTimeOffset OccurredAtUtc { get; set; }
    public DateOnly LocalDate { get; set; }
    public string TimezoneAtOccurrence { get; set; } = "Asia/Kolkata";
    public int? DurationSeconds { get; set; }
    public string Status { get; set; } = "completed";
    public string Visibility { get; set; } = "normal";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class ActivityLink
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public Guid ActivityId { get; set; }
    public string TargetType { get; set; } = string.Empty;
    public Guid TargetId { get; set; }
}
