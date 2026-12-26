using System.ComponentModel.DataAnnotations;
using Backend.Modules.Gamification.Domain;

namespace Backend.Modules.Gamification.Application;

public sealed record XpSummaryDto(
    int TotalXp,
    int Level,
    int XpIntoCurrentLevel,
    int XpForNextLevel,
    IReadOnlyList<XpEntry> RecentEntries,
    int GrossEarnedXp = 0,
    int AppliedDeductionsXp = 0,
    int NetXp = 0,
    bool ImpactEnabled = false,
    int TodayGrossXp = 0,
    int TodayCapXp = 0,
    int TodayAppliedDeductionXp = 0,
    int TodayNetXp = 0);

public sealed record UpdateImpactPolicyRequest(
    bool IsEnabled,
    [Range(0, 200)] int MaxDailyDeductionXp = 40,
    [Range(0, 100)] int MaxDailyFractionPercent = 30,
    [Range(0, 100)] int MaxGroupDeductionXp = 20,
    DateOnly? EffectiveFrom = null);

public sealed record ImpactPolicyViewDto(
    XpImpactPolicyVersion ActiveOrDefaultPolicy,
    IReadOnlyList<XpImpactPolicyVersion> History);

public sealed record XpLedgerPageDto(
    int TotalGrossXp,
    int TotalImpactDeductionXp,
    int TotalNetXp,
    IReadOnlyList<XpEntry> Entries);

public interface IGamificationService
{
    Task<XpEntry> AwardXpAsync(
        Guid ownerId, string sourceModule, Guid sourceId, string rewardKey, int amount, string reason, CancellationToken ct);
    Task<XpEntry?> ReverseXpAsync(
        Guid ownerId, string sourceModule, Guid sourceId, string originalRewardKey, string reason, CancellationToken ct);
    Task<XpSummaryDto> GetSummaryAsync(Guid ownerId, CancellationToken ct);

    Task<ImpactPolicyViewDto> GetImpactPolicyAsync(Guid ownerId, CancellationToken ct);
    Task<XpImpactPolicyVersion> UpdateImpactPolicyAsync(Guid ownerId, UpdateImpactPolicyRequest request, CancellationToken ct);
    Task<XpLedgerPageDto> GetLedgerAsync(Guid ownerId, string? entryType, DateOnly? from, DateOnly? to, int limit, CancellationToken ct);
    Task<DailyImpactReconciliation> ReconcileDayImpactAsync(Guid ownerId, DateOnly date, CancellationToken ct);
}
