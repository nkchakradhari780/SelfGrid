using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Knowledge.Domain;

public sealed class Book : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Author { get; set; }
    public int TotalPages { get; set; }
    public int PagesRead { get; set; }
    public string Status { get; set; } = "reading"; // queued, reading, completed
}

public sealed class ReadingSession : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid BookId { get; set; }
    public int PagesRead { get; set; }
    public int DurationMinutes { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class KnowledgeNote : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Content { get; set; } = string.Empty;
    public string TagsCsv { get; set; } = string.Empty;
}
