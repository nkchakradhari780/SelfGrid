using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Gamification.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Gamification.Application;

public sealed class GamificationService(AppDbContext db) : IGamificationService
{
    public async Task<XpEntry> AwardXpAsync(
        Guid ownerId, string sourceModule, Guid sourceId, string rewardKey, int amount, string reason, CancellationToken ct)
    {
        var existing = await db.XpEntries.FirstOrDefaultAsync(
            x => x.OwnerId == ownerId && x.RewardKey == rewardKey, ct);
        if (existing is not null)
        {
            return existing;
        }

        var now = DateTimeOffset.UtcNow;
        var tz = await GetTimezoneAsync(ownerId, ct);
        var localDate = GetLocalDate(now, tz);

        var entry = new XpEntry
        {
            OwnerId = ownerId,
            SourceModule = sourceModule,
            SourceId = sourceId,
            RewardKey = rewardKey,
            EntryType = "Earned",
            Amount = amount,
            Reason = reason,
            AttributedLocalDate = localDate,
            OccurredAtUtc = now
        };
        db.XpEntries.Add(entry);
        await ReconcileDayImpactInternalAsync(ownerId, localDate, tz, ct);
        return entry;
    }

    public async Task<XpEntry?> ReverseXpAsync(
        Guid ownerId, string sourceModule, Guid sourceId, string originalRewardKey, string reason, CancellationToken ct)
    {
        var original = await db.XpEntries.FirstOrDefaultAsync(
            x => x.OwnerId == ownerId && x.RewardKey == originalRewardKey && !x.IsReversal, ct);
        if (original is null) return null;

        var reversalPrefix = $"{originalRewardKey}:reversal:";
        var alreadyReversed = await db.XpEntries.AnyAsync(
            x => x.OwnerId == ownerId && x.SourceId == sourceId && x.IsReversal && x.RewardKey.StartsWith(reversalPrefix), ct)
            || db.XpEntries.Local.Any(
                x => x.OwnerId == ownerId && x.SourceId == sourceId && x.IsReversal && x.RewardKey.StartsWith(reversalPrefix));
        if (alreadyReversed) return null;

        var now = DateTimeOffset.UtcNow;
        var reversal = new XpEntry
        {
            OwnerId = ownerId,
            SourceModule = sourceModule,
            SourceId = sourceId,
            RewardKey = $"{reversalPrefix}{Guid.NewGuid():N}",
            EntryType = "EarnedReversal",
            Amount = -Math.Abs(original.Amount),
            Reason = reason,
            IsReversal = true,
            AttributedLocalDate = original.AttributedLocalDate,
            CorrectionRefEntryId = original.Id,
            OccurredAtUtc = now
        };
        db.XpEntries.Add(reversal);

        var tz = await GetTimezoneAsync(ownerId, ct);
        await ReconcileDayImpactInternalAsync(ownerId, original.AttributedLocalDate, tz, ct);
        return reversal;
    }

    public async Task<XpSummaryDto> GetSummaryAsync(Guid ownerId, CancellationToken ct)
    {
        var tz = await GetTimezoneAsync(ownerId, ct);
        var today = GetLocalDate(DateTimeOffset.UtcNow, tz);

        var entries = await db.XpEntries
            .Where(x => x.OwnerId == ownerId)
            .OrderByDescending(x => x.OccurredAtUtc)
            .ToListAsync(ct);

        var gross = Math.Max(0, entries
            .Where(x => x.EntryType is "Earned" or "EarnedReversal")
            .Sum(x => x.Amount));
        var impactSigned = entries
            .Where(x => x.EntryType is "ImpactDeduction" or "ImpactAdjustment")
            .Sum(x => x.Amount);
        var applied = Math.Max(0, -impactSigned);
        var net = Math.Max(0, entries.Sum(x => x.Amount));

        var level = (net / 500) + 1;
        var xpIntoLevel = net % 500;

        var policy = await GetEffectivePolicyAsync(ownerId, today, ct);
        var rec = await db.DailyImpactReconciliations
            .FirstOrDefaultAsync(r => r.OwnerId == ownerId && r.LocalDate == today, ct);

        int todayGross = rec?.GrossEarnedXp ?? Math.Max(0, entries
            .Where(x => x.AttributedLocalDate == today && x.EntryType is "Earned" or "EarnedReversal")
            .Sum(x => x.Amount));
        int todayCap = rec?.CapXp ?? (policy.IsEnabled
            ? Math.Min(policy.MaxDailyDeductionXp, Math.Min((todayGross * policy.MaxDailyFractionPercent) / 100, todayGross))
            : 0);
        int todayApplied = rec?.AppliedDeductionXp ?? Math.Max(0, -entries
            .Where(x => x.AttributedLocalDate == today && x.EntryType is "ImpactDeduction" or "ImpactAdjustment")
            .Sum(x => x.Amount));
        int todayNet = Math.Max(0, todayGross - todayApplied);

        return new XpSummaryDto(
            net, level, xpIntoLevel, 500, entries.Take(20).ToList(),
            gross, applied, net, policy.IsEnabled, todayGross, todayCap, todayApplied, todayNet);
    }

    public async Task<ImpactPolicyViewDto> GetImpactPolicyAsync(Guid ownerId, CancellationToken ct)
    {
        var tz = await GetTimezoneAsync(ownerId, ct);
        var today = GetLocalDate(DateTimeOffset.UtcNow, tz);
        var history = await db.XpImpactPolicyVersions
            .Where(p => p.OwnerId == ownerId)
            .OrderByDescending(p => p.PolicyVersion)
            .ToListAsync(ct);

        var active = history.FirstOrDefault(p => p.EffectiveFrom <= today && (p.EffectiveTo == null || p.EffectiveTo >= today))
                     ?? history.FirstOrDefault()
                     ?? new XpImpactPolicyVersion
                     {
                         OwnerId = ownerId,
                         PolicyVersion = 0,
                         IsEnabled = false,
                         MaxDailyDeductionXp = 40,
                         MaxDailyFractionPercent = 30,
                         MaxGroupDeductionXp = 20,
                         EffectiveFrom = today
                     };

        return new ImpactPolicyViewDto(active, history);
    }

    public async Task<XpImpactPolicyVersion> UpdateImpactPolicyAsync(
        Guid ownerId, UpdateImpactPolicyRequest request, CancellationToken ct)
    {
        var tz = await GetTimezoneAsync(ownerId, ct);
        var today = GetLocalDate(DateTimeOffset.UtcNow, tz);
        var effectiveFrom = request.EffectiveFrom ?? (request.IsEnabled ? today.AddDays(1) : today);
        if (effectiveFrom < today)
            throw new DomainException("Impact XP policy changes cannot be backdated into past days.");

        var history = await db.XpImpactPolicyVersions
            .Where(p => p.OwnerId == ownerId)
            .OrderByDescending(p => p.PolicyVersion)
            .ToListAsync(ct);

        var now = DateTimeOffset.UtcNow;
        var nextVersion = (history.FirstOrDefault()?.PolicyVersion ?? 0) + 1;

        foreach (var prev in history.Where(p => p.EffectiveTo == null || p.EffectiveTo >= effectiveFrom))
        {
            if (prev.EffectiveFrom >= effectiveFrom)
            {
                prev.EffectiveTo = prev.EffectiveFrom.AddDays(-1);
            }
            else
            {
                prev.EffectiveTo = effectiveFrom.AddDays(-1);
            }
            prev.UpdatedAtUtc = now;
            prev.Version++;
        }

        var nextPolicy = new XpImpactPolicyVersion
        {
            OwnerId = ownerId,
            PolicyVersion = nextVersion,
            IsEnabled = request.IsEnabled,
            MaxDailyDeductionXp = request.MaxDailyDeductionXp,
            MaxDailyFractionPercent = request.MaxDailyFractionPercent,
            MaxGroupDeductionXp = request.MaxGroupDeductionXp,
            EffectiveFrom = effectiveFrom,
            ConsentedAtUtc = request.IsEnabled ? now : null
        };
        db.XpImpactPolicyVersions.Add(nextPolicy);
        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Gamification.ImpactPolicyChanged",
            Payload = JsonSerializer.Serialize(new { ownerId, nextPolicy.PolicyVersion, nextPolicy.IsEnabled, nextPolicy.EffectiveFrom })
        });

        await db.SaveChangesAsync(ct);
        return nextPolicy;
    }

    public async Task<XpLedgerPageDto> GetLedgerAsync(
        Guid ownerId, string? entryType, DateOnly? from, DateOnly? to, int limit, CancellationToken ct)
    {
        var query = db.XpEntries.Where(x => x.OwnerId == ownerId);
        if (from.HasValue) query = query.Where(x => x.AttributedLocalDate >= from.Value);
        if (to.HasValue) query = query.Where(x => x.AttributedLocalDate <= to.Value);

        var allFiltered = await query
            .OrderByDescending(x => x.OccurredAtUtc)
            .ToListAsync(ct);

        var gross = Math.Max(0, allFiltered.Where(x => x.EntryType is "Earned" or "EarnedReversal").Sum(x => x.Amount));
        var applied = Math.Max(0, -allFiltered.Where(x => x.EntryType is "ImpactDeduction" or "ImpactAdjustment").Sum(x => x.Amount));
        var net = Math.Max(0, allFiltered.Sum(x => x.Amount));

        if (!string.IsNullOrWhiteSpace(entryType))
        {
            var typeNorm = entryType.Trim();
            allFiltered = allFiltered
                .Where(x => string.Equals(x.EntryType, typeNorm, StringComparison.OrdinalIgnoreCase))
                .ToList();
        }

        var take = Math.Clamp(limit <= 0 ? 50 : limit, 1, 200);
        return new XpLedgerPageDto(gross, applied, net, allFiltered.Take(take).ToList());
    }

    public async Task<DailyImpactReconciliation> ReconcileDayImpactAsync(Guid ownerId, DateOnly date, CancellationToken ct)
    {
        var tz = await GetTimezoneAsync(ownerId, ct);
        return await ReconcileDayImpactInternalAsync(ownerId, date, tz, ct);
    }

    private async Task<DailyImpactReconciliation> ReconcileDayImpactInternalAsync(
        Guid ownerId, DateOnly date, string tz, CancellationToken ct)
    {
        var policy = await GetEffectivePolicyAsync(ownerId, date, ct);
        var optInEarliestUtc = await db.XpImpactPolicyVersions
            .Where(p => p.OwnerId == ownerId && p.IsEnabled && p.ConsentedAtUtc != null)
            .OrderBy(p => p.ConsentedAtUtc)
            .Select(p => p.ConsentedAtUtc)
            .FirstOrDefaultAsync(ct);

        var dbEntries = await db.XpEntries
            .Where(x => x.OwnerId == ownerId && x.AttributedLocalDate == date)
            .ToListAsync(ct);
        var localEntries = db.XpEntries.Local
            .Where(x => x.OwnerId == ownerId && x.AttributedLocalDate == date)
            .ToList();
        var dayEntries = dbEntries
            .Concat(localEntries)
            .DistinctBy(x => x.Id)
            .ToList();

        var grossXp = Math.Max(0, dayEntries
            .Where(x => x.EntryType is "Earned" or "EarnedReversal")
            .Sum(x => x.Amount));

        var dayAssessments = await db.BreachAssessments
            .Where(a => a.OwnerId == ownerId && a.LocalDate == date)
            .ToListAsync(ct);
        var localAssessments = db.BreachAssessments.Local
            .Where(a => a.OwnerId == ownerId && a.LocalDate == date)
            .ToList();
        var allAssessments = dayAssessments
            .Concat(localAssessments)
            .DistinctBy(x => x.Id)
            .ToList();

        int capXp = policy.IsEnabled
            ? Math.Min(policy.MaxDailyDeductionXp, Math.Min((grossXp * policy.MaxDailyFractionPercent) / 100, grossXp))
            : 0;

        // Only confirmed assessments created after opt-in and on an enabled policy day are eligible.
        var confirmedEligible = allAssessments
            .Where(a => a.Status == "Confirmed"
                        && a.RawCandidateXp > 0
                        && policy.IsEnabled
                        && date >= policy.EffectiveFrom
                        && (!optInEarliestUtc.HasValue || a.CreatedAtUtc >= optInEarliestUtc.Value || a.ConfirmedAtUtc >= optInEarliestUtc.Value))
            .ToList();

        var grouped = confirmedEligible
            .GroupBy(a => string.IsNullOrWhiteSpace(a.ChargeGroupKey) ? a.Id.ToString() : a.ChargeGroupKey)
            .Select(g => new
            {
                Key = g.Key,
                MinCreated = g.Min(x => x.CreatedAtUtc),
                Primary = g.OrderByDescending(x => x.RawCandidateXp).ThenBy(x => x.Id).First(),
                RawGroupXp = Math.Min(policy.MaxGroupDeductionXp, g.Max(x => x.RawCandidateXp)),
                Members = g.ToList()
            })
            .OrderBy(g => g.MinCreated)
            .ThenBy(g => g.Key, StringComparer.Ordinal)
            .ToList();

        var rawTotal = grouped.Sum(g => g.RawGroupXp);
        var remainingCap = capXp;
        var targetByGroup = new Dictionary<string, int>(StringComparer.Ordinal);
        var trace = new List<object>();

        var rec = await db.DailyImpactReconciliations
            .FirstOrDefaultAsync(r => r.OwnerId == ownerId && r.LocalDate == date, ct)
            ?? db.DailyImpactReconciliations.Local
                .FirstOrDefault(r => r.OwnerId == ownerId && r.LocalDate == date);

        var nextCalcRevision = (rec?.CalculationRevision ?? 0) + 1;

        foreach (var grp in grouped)
        {
            var alloc = Math.Min(grp.RawGroupXp, remainingCap);
            remainingCap -= alloc;
            targetByGroup[grp.Key] = alloc;

            foreach (var member in grp.Members)
            {
                if (member.Id == grp.Primary.Id)
                {
                    member.AppliedXp = alloc;
                    member.PolicyVersion = policy.PolicyVersion;
                    member.CalculationRevision = nextCalcRevision;
                    member.PenaltyStatus = alloc == 0 ? "ZeroDueToCap"
                        : alloc < grp.RawGroupXp ? "PartiallyApplied"
                        : "Applied";
                }
                else
                {
                    member.AppliedXp = 0;
                    member.PolicyVersion = policy.PolicyVersion;
                    member.CalculationRevision = nextCalcRevision;
                    member.PenaltyStatus = "NotEligible";
                }
                member.UpdatedAtUtc = DateTimeOffset.UtcNow;
                member.Version++;
            }

            trace.Add(new { grp.Key, grp.RawGroupXp, AppliedXp = alloc, PrimaryAssessmentId = grp.Primary.Id });
        }

        // Any non-confirmed or ineligible assessments on this date should reflect non-applied state cleanly
        var eligibleIds = confirmedEligible.Select(x => x.Id).ToHashSet();
        foreach (var other in allAssessments.Where(a => !eligibleIds.Contains(a.Id)))
        {
            if (other.AppliedXp > 0)
            {
                other.AppliedXp = 0;
                other.CalculationRevision = nextCalcRevision;
                other.PenaltyStatus = other.Status is "Dismissed" or "Corrected" or "Voided"
                    ? "Reversed"
                    : (!policy.IsEnabled ? "Disabled" : "NotEligible");
                other.UpdatedAtUtc = DateTimeOffset.UtcNow;
                other.Version++;
            }
            else if (other.Status == "Confirmed" && !policy.IsEnabled)
            {
                other.PenaltyStatus = "Disabled";
            }
        }

        // Reconcile signed ledger adjustments per ChargeGroupKey (append-only, never mutate existing XpEntries!)
        var existingByGroup = dayEntries
            .Where(x => x.EntryType is "ImpactDeduction" or "ImpactAdjustment")
            .GroupBy(x => x.ChargeGroupKey ?? string.Empty)
            .ToDictionary(g => g.Key, g => -g.Sum(x => x.Amount), StringComparer.Ordinal);

        var allGroupKeys = targetByGroup.Keys.Union(existingByGroup.Keys, StringComparer.Ordinal).Where(k => !string.IsNullOrEmpty(k));
        var now = DateTimeOffset.UtcNow;

        foreach (var grpKey in allGroupKeys)
        {
            var oldApplied = existingByGroup.GetValueOrDefault(grpKey, 0);
            var newApplied = targetByGroup.GetValueOrDefault(grpKey, 0);
            var signedDelta = oldApplied - newApplied;
            if (signedDelta == 0) continue;

            var isRefund = signedDelta > 0;
            var primaryAssessment = grouped.FirstOrDefault(g => g.Key == grpKey)?.Primary;

            db.XpEntries.Add(new XpEntry
            {
                OwnerId = ownerId,
                SourceModule = "discipline",
                SourceId = primaryAssessment?.Id ?? ownerId,
                RewardKey = $"{(isRefund ? "impactadj" : "impact")}:{date:yyyy-MM-dd}:{grpKey}:rev{nextCalcRevision}",
                EntryType = isRefund ? "ImpactAdjustment" : "ImpactDeduction",
                Amount = signedDelta,
                Reason = isRefund
                    ? $"Impact XP reconciliation refund (rev {nextCalcRevision})"
                    : $"Impact XP deduction ({grpKey}, rev {nextCalcRevision})",
                IsReversal = isRefund,
                AttributedLocalDate = date,
                ChargeGroupKey = grpKey,
                AssessmentId = primaryAssessment?.Id,
                RuleVersion = primaryAssessment?.RuleVersion,
                PolicyVersion = policy.PolicyVersion,
                CalculationRevision = nextCalcRevision,
                OccurredAtUtc = now
            });
        }

        var totalApplied = targetByGroup.Values.Sum();
        var netXp = Math.Max(0, grossXp - totalApplied);

        if (rec is null)
        {
            rec = new DailyImpactReconciliation
            {
                OwnerId = ownerId,
                LocalDate = date,
                PolicyVersion = policy.PolicyVersion,
                GrossEarnedXp = grossXp,
                RawEligibleXp = rawTotal,
                CapXp = capXp,
                AppliedDeductionXp = totalApplied,
                NetXp = netXp,
                CalculationRevision = nextCalcRevision,
                AllocationTraceJson = JsonSerializer.Serialize(trace)
            };
            db.DailyImpactReconciliations.Add(rec);
        }
        else
        {
            rec.PolicyVersion = policy.PolicyVersion;
            rec.GrossEarnedXp = grossXp;
            rec.RawEligibleXp = rawTotal;
            rec.CapXp = capXp;
            rec.AppliedDeductionXp = totalApplied;
            rec.NetXp = netXp;
            rec.CalculationRevision = nextCalcRevision;
            rec.AllocationTraceJson = JsonSerializer.Serialize(trace);
            rec.UpdatedAtUtc = now;
            rec.Version++;
        }

        return rec;
    }

    private async Task<XpImpactPolicyVersion> GetEffectivePolicyAsync(Guid ownerId, DateOnly date, CancellationToken ct)
    {
        var list = await db.XpImpactPolicyVersions
            .Where(p => p.OwnerId == ownerId && p.EffectiveFrom <= date && (p.EffectiveTo == null || p.EffectiveTo >= date))
            .OrderByDescending(p => p.EffectiveFrom)
            .ThenByDescending(p => p.PolicyVersion)
            .ToListAsync(ct);

        if (list.Count > 0) return list[0];

        var local = db.XpImpactPolicyVersions.Local
            .Where(p => p.OwnerId == ownerId && p.EffectiveFrom <= date && (p.EffectiveTo == null || p.EffectiveTo >= date))
            .OrderByDescending(p => p.EffectiveFrom)
            .ThenByDescending(p => p.PolicyVersion)
            .FirstOrDefault();

        return local ?? new XpImpactPolicyVersion
        {
            OwnerId = ownerId,
            PolicyVersion = 0,
            IsEnabled = false,
            MaxDailyDeductionXp = 40,
            MaxDailyFractionPercent = 30,
            MaxGroupDeductionXp = 20,
            EffectiveFrom = date
        };
    }

    private async Task<string> GetTimezoneAsync(Guid ownerId, CancellationToken ct) =>
        await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

    private static DateOnly GetLocalDate(DateTimeOffset utc, string timezoneId)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, tz).Date);
        }
        catch
        {
            return DateOnly.FromDateTime(utc.UtcDateTime);
        }
    }
}
