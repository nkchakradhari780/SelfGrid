using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Gamification.Domain;

public sealed class XpImpactPolicyVersion : BaseEntity
{
    public Guid OwnerId { get; set; }
    public int PolicyVersion { get; set; } = 1;
    public bool IsEnabled { get; set; }
    public int MaxDailyDeductionXp { get; set; } = 40;
    public int MaxDailyFractionPercent { get; set; } = 30;
    public int MaxGroupDeductionXp { get; set; } = 20;
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public DateTimeOffset? ConsentedAtUtc { get; set; }
}

public sealed class DailyImpactReconciliation : BaseEntity
{
    public Guid OwnerId { get; set; }
    public DateOnly LocalDate { get; set; }
    public int PolicyVersion { get; set; } = 1;
    public int GrossEarnedXp { get; set; }
    public int RawEligibleXp { get; set; }
    public int CapXp { get; set; }
    public int AppliedDeductionXp { get; set; }
    public int NetXp { get; set; }
    public int CalculationRevision { get; set; } = 1;
    public string AllocationTraceJson { get; set; } = "[]";
}
