using Backend.Modules.Focus.Application;

namespace Backend.Modules.Analytics.Application;

public sealed record CategoryAllocationDto(
    Guid? CategoryId,
    string CategorySlug,
    string CategoryName,
    string Color,
    int Minutes,
    double PercentOfAccounted);

public sealed record BudgetTargetStatusDto(
    Guid BudgetId,
    Guid CategoryId,
    string CategoryName,
    string CategoryColor,
    string Kind, // target, limit
    int TargetMinutes,
    int? ActualMinutes,
    string Status, // missing, under, met, over
    bool CountsDurationOnly);

public sealed record TimeOverviewResponseDto(
    DateOnly Date,
    string Timezone,
    string MinuteUnit,
    int DayLengthMinutes,
    int ElapsedDayMinutes,
    int AccountedElapsedMinutes,
    int UnknownElapsedMinutes,
    int FutureMinutes,
    int UntimedReportedMinutes,
    double? Coverage,
    int PlannedMinutes,
    int NetFlexibleCapacityMinutes,
    IReadOnlyList<CategoryAllocationDto> PrimaryAllocation,
    IReadOnlyList<BudgetTargetStatusDto> Targets,
    bool IsProvisional,
    int ProvisionalActiveMinutes,
    DateTimeOffset ProjectionAsOfUtc);

public sealed record DayPlannedBlockDto(
    Guid? SourceId,
    string Title,
    string LifeArea,
    DateTimeOffset StartUtc,
    DateTimeOffset EndUtc,
    TimeOnly LocalStartTime,
    TimeOnly LocalEndTime,
    int DurationMinutes,
    int MatchedActualMinutes,
    bool IsProtected,
    string Status);

public sealed record DayActualIntervalDto(
    Guid SourceId,
    string SourceType, // time_log, focus_segment, sleep, workout
    string Title,
    Guid? CategoryId,
    string CategoryName,
    string CategoryColor,
    DateTimeOffset StartUtc,
    DateTimeOffset EndUtc,
    TimeOnly LocalStartTime,
    TimeOnly LocalEndTime,
    int DurationMinutes,
    Guid? TaskId,
    Guid? ProjectId,
    Guid? SkillId,
    Guid? ScheduleBlockId,
    bool HasOverlap,
    int Version);

public sealed record UnknownGapDto(
    DateTimeOffset StartUtc,
    DateTimeOffset EndUtc,
    TimeOnly LocalStartTime,
    TimeOnly LocalEndTime,
    int DurationMinutes);

public sealed record TimeOverlapDto(
    DateTimeOffset StartUtc,
    DateTimeOffset EndUtc,
    int OverlapMinutes,
    IReadOnlyList<Guid> SourceIds);

public sealed record UntimedReportDto(
    Guid SourceId,
    string SourceType,
    string Title,
    Guid? CategoryId,
    string CategoryName,
    int DurationMinutes,
    string LifeArea);

public sealed record DayAuditResponseDto(
    TimeOverviewResponseDto Overview,
    IReadOnlyList<DayPlannedBlockDto> PlannedBlocks,
    IReadOnlyList<DayActualIntervalDto> ActualIntervals,
    IReadOnlyList<UnknownGapDto> UnknownGaps,
    IReadOnlyList<TimeOverlapDto> Overlaps,
    IReadOnlyList<UntimedReportDto> UntimedReports,
    FocusSessionDetailDto? ActiveSession);

public sealed record PeriodCategoryBreakdownDto(
    Guid? CategoryId,
    string CategoryName,
    string CategoryColor,
    int Minutes,
    double SharePercent,
    int? BudgetMinutes,
    string? BudgetKind);

public sealed record PeriodDailyPointDto(
    DateOnly Date,
    int AccountedMinutes,
    int UnknownMinutes,
    int UntimedMinutes,
    int PlannedMinutes,
    int FocusMinutes,
    int ScreenMinutes);

public sealed record TaskEstimateComparisonDto(
    Guid TaskId,
    string Title,
    int EstimatedMinutes,
    int ActualMinutes,
    int VarianceMinutes);

public sealed record TimeDistractionSummaryDto(
    int InterruptionCount,
    int InterruptionMinutes,
    int ObservedScreenMinutes,
    int IntentionalScreenMinutes,
    int UnwantedScreenMinutes);

public sealed record TimeAnalyticsResponseDto(
    string Period,
    DateOnly From,
    DateOnly To,
    string Timezone,
    int TotalElapsedMinutes,
    int TotalAccountedMinutes,
    int TotalUnknownMinutes,
    double? Coverage,
    int TotalUntimedMinutes,
    int FocusMinutes,
    int PlannedMinutes,
    int MatchedActualMinutes,
    int UnscheduledActualMinutes,
    int? PreviousPeriodAccountedMinutes,
    int? AccountedDeltaMinutes,
    IReadOnlyList<PeriodCategoryBreakdownDto> Categories,
    IReadOnlyList<PeriodDailyPointDto> DailySeries,
    IReadOnlyList<TaskEstimateComparisonDto> EstimateComparisons,
    TimeDistractionSummaryDto Distractions);

public interface ITimeAnalyticsService
{
    Task<TimeOverviewResponseDto> GetOverviewAsync(Guid ownerId, DateOnly date, string? zone, CancellationToken ct);
    Task<DayAuditResponseDto> GetDayAuditAsync(Guid ownerId, DateOnly date, string? zone, CancellationToken ct);
    Task<TimeAnalyticsResponseDto> GetAnalyticsAsync(
        Guid ownerId, string period, DateOnly? from, DateOnly? to, Guid? categoryId, string? zone, CancellationToken ct);
}
