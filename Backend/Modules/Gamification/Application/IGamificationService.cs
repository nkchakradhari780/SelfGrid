using Backend.Modules.Gamification.Domain;

namespace Backend.Modules.Gamification.Application;

public sealed record XpSummaryDto(
    int TotalXp,
    int Level,
    int XpIntoCurrentLevel,
    int XpForNextLevel,
    IReadOnlyList<XpEntry> RecentEntries);

public interface IGamificationService
{
    Task<XpEntry> AwardXpAsync(
        Guid ownerId, string sourceModule, Guid sourceId, string rewardKey, int amount, string reason, CancellationToken ct);
    Task<XpEntry?> ReverseXpAsync(
        Guid ownerId, string sourceModule, Guid sourceId, string originalRewardKey, string reason, CancellationToken ct);
    Task<XpSummaryDto> GetSummaryAsync(Guid ownerId, CancellationToken ct);
}
