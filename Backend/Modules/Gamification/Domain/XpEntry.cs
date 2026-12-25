namespace Backend.Modules.Gamification.Domain;

public sealed class XpEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public string SourceModule { get; set; } = string.Empty;
    public Guid SourceId { get; set; }
    public string RewardKey { get; set; } = string.Empty;
    public int Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsReversal { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
