namespace Backend.Modules.Analytics.Application;

public sealed record ContributionDayDto(
    DateOnly Date,
    decimal Value,
    int Count,
    int Level,
    string State,
    int DurationMinutes = 0,
    string? Summary = null);

public sealed record ContributionGraphResponse(
    string Timezone,
    string Metric,
    string Unit,
    string RuleVersion,
    DateTimeOffset GeneratedAt,
    int SelectedYear,
    int AccountCreatedYear,
    IReadOnlyList<int> AvailableYears,
    int Totals,
    int ActiveDays,
    int CurrentStreak,
    int LongestStreak,
    IReadOnlyList<ContributionDayDto> Days);

public sealed record DashboardScheduleBlockDto(
    Guid Id,
    string Title,
    string LifeArea,
    TimeOnly StartTime,
    TimeOnly EndTime);

public sealed record DashboardTaskDto(
    Guid Id,
    string Title,
    string Priority,
    string Status,
    DateOnly? DueDate,
    int? EstimatedMinutes,
    int Version);

public sealed record DashboardHabitDto(
    Guid Id,
    string Name,
    decimal TargetValue,
    string Unit,
    int CurrentStreak,
    decimal LoggedValue,
    bool IsRestDay,
    bool IsCompleted);

public sealed record DashboardSummaryDto(
    DateOnly TodayLocalDate,
    string TimezoneId,
    DateTimeOffset AsOfUtc,
    TimeOnly WorkStartTime,
    TimeOnly WorkEndTime,
    int CommuteMinutes,
    int DailyStudyMinutesTarget,
    int StudyMinutesActual,
    int TotalXp,
    int Level,
    int OpenTasksCount,
    int CompletedTasksToday,
    int ActiveGoalsCount,
    int ActiveProjectsCount,
    int TodayActivityCount,
    IReadOnlyList<DashboardScheduleBlockDto> ScheduleBlocks,
    IReadOnlyList<DashboardTaskDto> Tasks,
    IReadOnlyList<DashboardHabitDto> Habits,
    IReadOnlyList<ActivityDto> RecentActivities);

public interface IAnalyticsService
{
    Task<ContributionGraphResponse> GetContributionsAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, int? year, string dimensionType, string? dimensionId, string metric, CancellationToken ct);
    Task<IReadOnlyList<ActivityDto>> GetContributionDayActivitiesAsync(
        Guid ownerId, DateOnly date, string dimensionType, string? dimensionId, CancellationToken ct);
    Task<DashboardSummaryDto> GetDashboardAsync(Guid ownerId, DateOnly? date, CancellationToken ct);
}
