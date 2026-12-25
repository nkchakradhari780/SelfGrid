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

        var entry = new XpEntry
        {
            OwnerId = ownerId,
            SourceModule = sourceModule,
            SourceId = sourceId,
            RewardKey = rewardKey,
            Amount = amount,
            Reason = reason,
            OccurredAtUtc = DateTimeOffset.UtcNow
        };
        db.XpEntries.Add(entry);
        return entry;
    }

    public async Task<XpEntry?> ReverseXpAsync(
        Guid ownerId, string sourceModule, Guid sourceId, string originalRewardKey, string reason, CancellationToken ct)
    {
        var original = await db.XpEntries.FirstOrDefaultAsync(
            x => x.OwnerId == ownerId && x.RewardKey == originalRewardKey && !x.IsReversal, ct);
        if (original is null) return null;

        var reversalKey = $"{originalRewardKey}:reversal:{Guid.NewGuid():N}";
        var alreadyReversed = await db.XpEntries.AnyAsync(
            x => x.OwnerId == ownerId && x.SourceId == sourceId && x.IsReversal, ct);
        if (alreadyReversed) return null;

        var reversal = new XpEntry
        {
            OwnerId = ownerId,
            SourceModule = sourceModule,
            SourceId = sourceId,
            RewardKey = reversalKey,
            Amount = -Math.Abs(original.Amount),
            Reason = reason,
            IsReversal = true,
            OccurredAtUtc = DateTimeOffset.UtcNow
        };
        db.XpEntries.Add(reversal);
        return reversal;
    }

    public async Task<XpSummaryDto> GetSummaryAsync(Guid ownerId, CancellationToken ct)
    {
        var totalXp = await db.XpEntries
            .Where(x => x.OwnerId == ownerId)
            .SumAsync(x => x.Amount, ct);

        var safeTotal = Math.Max(0, totalXp);
        var level = (safeTotal / 500) + 1;
        var xpIntoLevel = safeTotal % 500;

        var recent = await db.XpEntries
            .Where(x => x.OwnerId == ownerId)
            .OrderByDescending(x => x.OccurredAtUtc)
            .Take(20)
            .ToListAsync(ct);

        return new XpSummaryDto(safeTotal, level, xpIntoLevel, 500, recent);
    }
}
