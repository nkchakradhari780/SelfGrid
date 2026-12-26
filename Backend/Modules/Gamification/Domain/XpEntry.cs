namespace Backend.Modules.Gamification.Domain;

public sealed class XpEntry
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public string SourceModule { get; set; } = string.Empty;
    public Guid SourceId { get; set; }
    public string RewardKey { get; set; } = string.Empty;
    public string EntryType { get; set; } = "Earned"; // Earned, EarnedReversal, ImpactDeduction, ImpactAdjustment
    public int Amount { get; set; }
    public string Reason { get; set; } = string.Empty;
    public bool IsReversal { get; set; }
    public DateOnly AttributedLocalDate { get; set; } = DateOnly.FromDateTime(DateTime.UtcNow);
    public string? ChargeGroupKey { get; set; }
    public Guid? AssessmentId { get; set; }
    public int? RuleVersion { get; set; }
    public int? PolicyVersion { get; set; }
    public int? CalculationRevision { get; set; }
    public Guid? CorrectionRefEntryId { get; set; }
    public DateTimeOffset OccurredAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
