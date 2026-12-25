using Backend.Modules.Analytics.Application;

namespace Backend.Modules.Analytics.Application;

public sealed record ContributionDayDto(
    DateOnly Date,
    decimal Value,
    int Count,
    int Level,
    string State);

public sealed record ContributionGraphResponse(
    string Timezone,
    string Metric,
    string Unit,
    string RuleVersion,
    DateTimeOffset GeneratedAt,
    int Totals,
    int ActiveDays,
    int CurrentStreak,
    int LongestStreak,
    IReadOnlyList<ContributionDayDto> Days);

public sealed record DashboardSummaryDto(
    DateOnly TodayLocalDate,
    int TotalXp,
    int Level,
    int OpenTasksCount,
    int CompletedTasksToday,
    int ActiveGoalsCount,
    int ActiveProjectsCount,
    int TodayActivityCount,
    IReadOnlyList<ActivityDto> RecentActivities);

public interface IAnalyticsService
{
    Task<ContributionGraphResponse> GetContributionsAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, string dimensionType, string? dimensionId, string metric, CancellationToken ct);
    Task<IReadOnlyList<ActivityDto>> GetContributionDayActivitiesAsync(
        Guid ownerId, DateOnly date, string dimensionType, string? dimensionId, CancellationToken ct);
    Task<DashboardSummaryDto> GetDashboardAsync(Guid ownerId, CancellationToken ct);
}
