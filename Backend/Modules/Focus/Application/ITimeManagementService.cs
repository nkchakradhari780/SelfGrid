using System.ComponentModel.DataAnnotations;
using Backend.Modules.Focus.Domain;

namespace Backend.Modules.Focus.Application;

public sealed record CreateTimeCategoryRequest(
    [Required, MaxLength(120)] string Name,
    [MaxLength(64)] string LifeArea = "general",
    Guid? ParentId = null,
    [MaxLength(32)] string DisplayColor = "#6366f1",
    bool IsPrivate = false,
    int SortOrder = 100);

public sealed record UpdateTimeCategoryRequest(
    [MaxLength(120)] string? Name = null,
    [MaxLength(64)] string? LifeArea = null,
    Guid? ParentId = null,
    bool ClearParent = false,
    [MaxLength(32)] string? DisplayColor = null,
    bool? IsPrivate = null,
    bool? IsArchived = null,
    int? ExpectedVersion = null);

public sealed record UpsertTimeBudgetRequest(
    Guid CategoryId,
    [Required, MaxLength(16)] string PeriodType, // daily, weekly, monthly
    [MaxLength(16)] string Kind = "target",      // target, limit
    [Range(1, 50000)] int Minutes = 60,
    DateOnly? EffectiveFrom = null,
    DateOnly? EffectiveTo = null,
    bool CountsDurationOnly = true,
    int? ExpectedVersion = null);

public sealed record TimeCapacitySummaryDto(
    int GrossPeriodMinutes,
    int ReservedWorkAndCommuteMinutes,
    int ReservedSleepMinutes,
    int NetFlexibleMinutes,
    int AllocatedFlexibleTargetMinutes,
    bool IsOverallocated);

public sealed record TimeBudgetDto(
    Guid Id,
    Guid CategoryId,
    string CategoryName,
    string CategoryColor,
    string PeriodType,
    string Kind,
    int Minutes,
    DateOnly EffectiveFrom,
    DateOnly? EffectiveTo,
    bool CountsDurationOnly,
    int Version);

public sealed record TimeBudgetsResponseDto(
    string PeriodType,
    DateOnly AnchorDate,
    TimeCapacitySummaryDto Capacity,
    IReadOnlyList<TimeBudgetDto> Budgets);

public sealed record CreateTimeLogRequest(
    [Required, MaxLength(200)] string Title,
    [MaxLength(16)] string PrecisionMode = "Interval", // Interval, DurationOnly
    DateTimeOffset? StartUtc = null,
    DateTimeOffset? EndUtc = null,
    DateOnly? LocalDate = null,
    [Range(1, 1440)] int? DurationMinutes = null,
    Guid? PrimaryCategoryId = null,
    [MaxLength(32)] string Source = "manual",
    Guid? SourceActivityId = null,
    Guid? TaskId = null,
    Guid? ProjectId = null,
    Guid? SkillId = null,
    Guid? ScheduleBlockId = null,
    [MaxLength(120)] string? ClientId = null,
    [MaxLength(1000)] string? Notes = null);

public sealed record UpdateTimeLogRequest(
    [MaxLength(200)] string? Title = null,
    DateTimeOffset? StartUtc = null,
    DateTimeOffset? EndUtc = null,
    DateOnly? LocalDate = null,
    [Range(1, 1440)] int? DurationMinutes = null,
    Guid? PrimaryCategoryId = null,
    Guid? TaskId = null,
    Guid? ProjectId = null,
    Guid? SkillId = null,
    [MaxLength(1000)] string? Notes = null,
    int? ExpectedVersion = null);

public sealed record TimeLogResultDto(
    TimeLog Log,
    bool OverlapDetected,
    IReadOnlyList<Guid> OverlappingLogIds);

public sealed record ResolveTimeLogOverlapRequest(
    DateTimeOffset StartUtc,
    DateTimeOffset EndUtc,
    int? ExpectedVersion = null);

public sealed record LogDistractionRequest(
    [Required, MaxLength(160)] string Trigger,
    [MaxLength(64)] string Category = "interruption",
    [Range(1, 1440)] int? DurationMinutes = null,
    Guid? FocusSessionId = null,
    DateOnly? LocalDate = null,
    [MaxLength(500)] string? Notes = null);

public sealed record LogScreenTimeRequest(
    [Required, MaxLength(120)] string AppOrCategory,
    [Range(1, 1440)] int Minutes,
    DateOnly LocalDate,
    bool IsIntentional = false,
    DateTimeOffset? StartUtc = null,
    DateTimeOffset? EndUtc = null,
    [MaxLength(500)] string? Notes = null);

public interface ITimeManagementService
{
    Task<IReadOnlyList<TimeCategory>> ListCategoriesAsync(Guid ownerId, bool includeArchived, CancellationToken ct);
    Task<TimeCategory> CreateCategoryAsync(Guid ownerId, CreateTimeCategoryRequest request, CancellationToken ct);
    Task<TimeCategory> UpdateCategoryAsync(Guid ownerId, Guid categoryId, UpdateTimeCategoryRequest request, CancellationToken ct);

    Task<TimeBudgetsResponseDto> ListBudgetsAsync(Guid ownerId, string periodType, DateOnly? anchorDate, CancellationToken ct);
    Task<TimeBudgetVersion> UpsertBudgetAsync(Guid ownerId, UpsertTimeBudgetRequest request, CancellationToken ct);

    Task<IReadOnlyList<TimeLog>> ListLogsAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, Guid? categoryId, string? precisionMode, int limit, int offset, CancellationToken ct);
    Task<TimeLogResultDto> CreateLogAsync(Guid ownerId, CreateTimeLogRequest request, CancellationToken ct);
    Task<TimeLogResultDto> UpdateLogAsync(Guid ownerId, Guid logId, UpdateTimeLogRequest request, CancellationToken ct);
    Task DeleteLogAsync(Guid ownerId, Guid logId, int? expectedVersion, CancellationToken ct);
    Task<TimeLogResultDto> ResolveOverlapAsync(Guid ownerId, Guid logId, ResolveTimeLogOverlapRequest request, CancellationToken ct);

    Task<IReadOnlyList<DistractionLog>> ListDistractionsAsync(Guid ownerId, DateOnly? from, DateOnly? to, CancellationToken ct);
    Task<DistractionLog> LogDistractionAsync(Guid ownerId, LogDistractionRequest request, CancellationToken ct);

    Task<IReadOnlyList<ScreenTimeLog>> ListScreenTimeAsync(Guid ownerId, DateOnly? from, DateOnly? to, CancellationToken ct);
    Task<ScreenTimeLog> LogScreenTimeAsync(Guid ownerId, LogScreenTimeRequest request, CancellationToken ct);
}
