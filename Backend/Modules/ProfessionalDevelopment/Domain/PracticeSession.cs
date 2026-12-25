using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.ProfessionalDevelopment.Domain;

public sealed class PracticeSession : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string PracticeType { get; set; } = "communication"; // communication, speaking, writing, mock_interview, networking
    public string Topic { get; set; } = string.Empty;
    public int DurationMinutes { get; set; }
    public int? SelfRating { get; set; } // 1..5
    public string? Notes { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
