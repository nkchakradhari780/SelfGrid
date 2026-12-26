using System.ComponentModel.DataAnnotations;
using Backend.Modules.Planning.Domain;

namespace Backend.Modules.Planning.Application;

public sealed record CreateScheduleTemplateRequest(
    [Required, MaxLength(120)] string Name,
    [MaxLength(400)] string? Description = null,
    bool IsDefault = false,
    DateOnly? EffectiveFrom = null);

public sealed record AddTemplateRuleRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(64)] string LifeArea = "learning",
    [MaxLength(16)] string BlockKind = "Flexible",
    [Required, MaxLength(32)] string WeekdaysCsv = "1,2,3,4,5", // 1=Mon..7=Sun
    TimeOnly StartTime = default,
    TimeOnly EndTime = default,
    Guid? CategoryId = null,
    Guid? TaskId = null,
    Guid? HabitId = null,
    Guid? ProjectId = null,
    Guid? SkillId = null);

public sealed record ScheduleTemplateDetailDto(
    ScheduleTemplate Template,
    IReadOnlyList<TemplateRule> Rules);

public sealed record CreateScheduleOverrideRequest(
    Guid TemplateRuleId,
    DateOnly OccurrenceDate,
    [Required, MaxLength(16)] string OverrideType, // Modified, Skipped
    TimeOnly? StartTime = null,
    TimeOnly? EndTime = null,
    [MaxLength(160)] string? Title = null,
    [MaxLength(300)] string? Reason = null);

public sealed record CreateScheduleDraftRequest(
    [MaxLength(160)] string? Title = null,
    DateOnly? StartDate = null,
    DateOnly? EndDate = null,
    [MaxLength(32)] string Horizon = "weekly",
    Guid? TemplateId = null,
    Guid? CopyFromPlanId = null,
    [MaxLength(120)] string? ClientRequestId = null);

public sealed record UpsertDraftBlockRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(64)] string LifeArea = "learning",
    [MaxLength(16)] string BlockKind = "Flexible",
    DateOnly Date = default,
    TimeOnly StartTime = default,
    TimeOnly EndTime = default,
    Guid? CategoryId = null,
    Guid? TaskId = null,
    Guid? HabitId = null,
    Guid? ProjectId = null,
    Guid? SkillId = null,
    Guid? GoalId = null,
    int? ExpectedVersion = null);

public sealed record SplitBlockRequest(
    [Range(5, 720)] int FirstDurationMinutes,
    DateOnly SecondDate,
    TimeOnly SecondStartTime,
    int? ExpectedVersion = null);

public sealed record SetBlockOutcomeRequest(
    [Required, MaxLength(32)] string Status, // Scheduled, Completed, Partial, Missed, Skipped, Excused, Cancelled
    [MaxLength(300)] string? Reason = null,
    int? ExpectedVersion = null);

public sealed record LinkActualToBlockRequest(
    [Required, MaxLength(32)] string SourceType, // focus_session, time_log, activity
    Guid SourceId,
    [Range(1, 1440)] int AllocatedMinutes,
    [MaxLength(300)] string? Notes = null);

public sealed record DailyPriorityItemInput(
    Guid? TaskId,
    Guid? GoalId,
    [Required, MaxLength(160)] string Title,
    [Range(1, 5)] int Rank = 1);

public sealed record SetDailyPrioritiesRequest(
    IReadOnlyList<DailyPriorityItemInput> Items);

public sealed record ScheduleBlockViewDto(
    Guid Id,
    Guid PlanId,
    Guid LogicalBlockId,
    bool IsDraft,
    string Title,
    string LifeArea,
    string BlockKind,
    string Status,
    string? StatusReason,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    int PlannedDurationMinutes,
    int MatchedActualMinutes,
    Guid? CategoryId,
    Guid? TaskId,
    Guid? HabitId,
    Guid? ProjectId,
    Guid? SkillId,
    Guid? GoalId,
    Guid? RescheduledFromBlockId,
    int Version);

public sealed record ScheduleDayCapacityDto(
    DateOnly Date,
    int GrossMinutes,
    int ProtectedWorkAndCommuteMinutes,
    int ProtectedSleepMinutes,
    int NetFlexibleMinutes,
    int PlannedFlexibleMinutes,
    int UnallocatedFlexibleMinutes,
    bool IsOverbooked);

public sealed record ScheduleConflictDto(
    DateOnly Date,
    string Severity, // hard, soft
    string Message,
    IReadOnlyList<Guid> BlockIds);

public sealed record ScheduleDayColumnDto(
    DateOnly Date,
    string DayLabel,
    ScheduleDayCapacityDto Capacity,
    IReadOnlyList<ScheduleBlockViewDto> PublishedBlocks,
    IReadOnlyList<ScheduleBlockViewDto> DraftBlocks,
    IReadOnlyList<DailyPriorityLink> Priorities);

public sealed record UnscheduledTaskItemDto(
    Guid Id,
    string Title,
    string Priority,
    string LifeArea,
    DateOnly? DueDate,
    int EstimatedMinutes,
    Guid? GoalId,
    Guid? ProjectId);

public sealed record WeeklyScheduleDto(
    DateOnly WeekStart,
    DateOnly WeekEnd,
    string Timezone,
    Plan? ActivePublishedPlan,
    Plan? ActiveDraftPlan,
    int TotalNetFlexibleMinutes,
    int TotalPlannedFlexibleMinutes,
    int TotalMatchedActualMinutes,
    int TotalUnscheduledDemandMinutes,
    IReadOnlyList<ScheduleDayColumnDto> Days,
    IReadOnlyList<ScheduleConflictDto> Conflicts,
    IReadOnlyList<UnscheduledTaskItemDto> UnscheduledTasks,
    IReadOnlyList<Mission> ActiveMissions);

public sealed record DailyScheduleDto(
    DateOnly Date,
    string Timezone,
    TimeOnly ProtectedWorkStart,
    TimeOnly ProtectedWorkEnd,
    int ProtectedCommuteMinutes,
    ScheduleDayCapacityDto Capacity,
    IReadOnlyList<ScheduleBlockViewDto> PublishedBlocks,
    IReadOnlyList<ScheduleBlockViewDto> DraftBlocks,
    IReadOnlyList<DailyPriorityLink> Priorities,
    IReadOnlyList<ScheduleConflictDto> Conflicts,
    IReadOnlyList<UnscheduledTaskItemDto> UnscheduledTasks);

public sealed record DraftDiffItemDto(
    string ChangeType, // added, moved, unchanged, removed
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime,
    string Title,
    Guid LogicalBlockId);

public sealed record DraftPreviewDto(
    Guid PlanId,
    int PlanVersion,
    string DiffHash,
    bool CanPublish,
    IReadOnlyList<ScheduleConflictDto> HardConflicts,
    IReadOnlyList<ScheduleConflictDto> Warnings,
    IReadOnlyList<DraftDiffItemDto> Diffs);

public sealed record PublishDraftRequest(
    int ExpectedVersion,
    [MaxLength(120)] string? DiffHash = null,
    [MaxLength(120)] string? ClientRequestId = null);

public sealed record ReplanRequest(
    DateOnly FromDate,
    DateOnly? TargetDate = null,
    IReadOnlyList<Guid>? BlockIds = null,
    [MaxLength(16)] string Action = "Move", // Move, Defer, Excuse, Cancel
    [MaxLength(300)] string? Reason = null,
    bool CreateAsDraft = false);

public sealed record ReplanResultDto(
    int MovedCount,
    int UnplacedCount,
    Guid? DraftPlanId,
    IReadOnlyList<ScheduleBlockViewDto> UpdatedBlocks,
    IReadOnlyList<string> UnplacedTitles);

public interface ISchedulingService
{
    Task<WeeklyScheduleDto> GetWeeklyScheduleAsync(Guid ownerId, DateOnly weekStart, string? zone, CancellationToken ct);
    Task<DailyScheduleDto> GetDailyScheduleAsync(Guid ownerId, DateOnly date, string? zone, CancellationToken ct);

    Task<IReadOnlyList<ScheduleTemplateDetailDto>> ListTemplatesAsync(Guid ownerId, bool includeArchived, CancellationToken ct);
    Task<ScheduleTemplate> CreateTemplateAsync(Guid ownerId, CreateScheduleTemplateRequest request, CancellationToken ct);
    Task<TemplateRule> AddTemplateRuleAsync(Guid ownerId, Guid templateId, AddTemplateRuleRequest request, CancellationToken ct);
    Task<ScheduleTemplate> SetTemplateStatusAsync(Guid ownerId, Guid templateId, string status, CancellationToken ct);
    Task<ScheduleOverride> UpsertOverrideAsync(Guid ownerId, CreateScheduleOverrideRequest request, CancellationToken ct);

    Task<Plan> CreateDraftAsync(Guid ownerId, CreateScheduleDraftRequest request, CancellationToken ct);
    Task<ScheduleBlock> AddDraftBlockAsync(Guid ownerId, Guid planId, UpsertDraftBlockRequest request, CancellationToken ct);
    Task<ScheduleBlock> UpdateDraftBlockAsync(Guid ownerId, Guid planId, Guid blockId, UpsertDraftBlockRequest request, CancellationToken ct);
    Task DeleteDraftBlockAsync(Guid ownerId, Guid planId, Guid blockId, CancellationToken ct);
    Task<IReadOnlyList<ScheduleBlock>> SplitBlockAsync(Guid ownerId, Guid planId, Guid blockId, SplitBlockRequest request, CancellationToken ct);
    Task<DraftPreviewDto> PreviewDraftAsync(Guid ownerId, Guid planId, CancellationToken ct);
    Task<Plan> PublishDraftAsync(Guid ownerId, Guid planId, PublishDraftRequest request, CancellationToken ct);

    Task<ScheduleBlock> SetBlockOutcomeAsync(Guid ownerId, Guid blockId, SetBlockOutcomeRequest request, CancellationToken ct);
    Task<BlockActualLink> LinkActualToBlockAsync(Guid ownerId, Guid blockId, LinkActualToBlockRequest request, CancellationToken ct);
    Task<IReadOnlyList<DailyPriorityLink>> SetDailyPrioritiesAsync(Guid ownerId, DateOnly date, SetDailyPrioritiesRequest request, CancellationToken ct);
    Task<ReplanResultDto> ReplanAsync(Guid ownerId, ReplanRequest request, CancellationToken ct);
}
