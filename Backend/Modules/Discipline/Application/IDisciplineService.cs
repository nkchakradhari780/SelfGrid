using System.ComponentModel.DataAnnotations;
using Backend.Modules.Discipline.Domain;

namespace Backend.Modules.Discipline.Application;

public sealed record CreateAvoidanceRuleRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(300)] string? Purpose = null,
    [MaxLength(64)] string LifeArea = "habits",
    [Required, MaxLength(32)] string RuleType = "ObserveOnly",
    [Range(0, 1440)] int? TargetMinutes = null,
    [Range(0, 200)] int? TargetCount = null,
    TimeOnly? WindowStartTime = null,
    TimeOnly? WindowEndTime = null,
    [MaxLength(32)] string WeekdaysCsv = "1,2,3,4,5,6,7",
    DateOnly? EffectiveFrom = null,
    DateOnly? EffectiveTo = null,
    [MaxLength(200)] string? ReplacementAction = null,
    bool PenaltyEnabled = false,
    [MaxLength(32)] string PenaltyMode = "ObserveOnly",
    [MaxLength(120)] string? ClientId = null);

public sealed record UpdateAvoidanceRuleRequest(
    [MaxLength(160)] string? Title = null,
    [MaxLength(300)] string? Purpose = null,
    [MaxLength(32)] string? Status = null, // active, paused, archived
    [Range(0, 1440)] int? TargetMinutes = null,
    [Range(0, 200)] int? TargetCount = null,
    TimeOnly? WindowStartTime = null,
    TimeOnly? WindowEndTime = null,
    [MaxLength(32)] string? WeekdaysCsv = null,
    DateOnly? EffectiveTo = null,
    [MaxLength(200)] string? ReplacementAction = null,
    bool? PenaltyEnabled = null,
    [MaxLength(32)] string? PenaltyMode = null,
    int? ExpectedVersion = null);

public sealed record AvoidanceRuleViewDto(
    AvoidanceRule Rule,
    bool HasOverlapWarning,
    int ObservedDaysCount,
    int AdheredCount,
    int BreachCount);

public sealed record CheckInAvoidanceRequest(
    [Required, MaxLength(32)] string Status, // ConfirmedAdhered, WithinLimit, BreachOccurred, Unobserved, Excused, Rest
    [Range(0, 1440)] int? ObservedMinutes = null,
    [Range(0, 500)] int? ObservedCount = null,
    [MaxLength(300)] string? Notes = null,
    bool LogIncidentOnBreach = true,
    int? ExpectedVersion = null);

public sealed record ImpactLinkInput(
    [Required, MaxLength(32)] string TargetType,
    Guid TargetId,
    DateOnly? AffectedDate = null,
    [MaxLength(32)] string Outcome = "interrupted",
    DateTimeOffset? VerifiedStartUtc = null,
    DateTimeOffset? VerifiedEndUtc = null,
    [Range(0, 1440)] int? ConfirmedMinutes = null,
    [Range(0, 1440)] int? EstimatedMinutes = null,
    [MaxLength(32)] string EvidenceType = "ReportedEstimate",
    [MaxLength(300)] string? Notes = null);

public sealed record CreateDisruptionIncidentRequest(
    [Required, MaxLength(160)] string Title,
    DateOnly? LocalDate = null,
    [MaxLength(16)] string PrecisionMode = "Unknown", // Interval, DurationOnly, Unknown
    DateTimeOffset? StartUtc = null,
    DateTimeOffset? EndUtc = null,
    [Range(0, 1440)] int? DurationMinutes = null,
    [MaxLength(64)] string Category = "other",
    [MaxLength(500)] string? Description = null,
    [MaxLength(300)] string? TriggerNotes = null,
    [MaxLength(32)] string Classification = "Uncertain", // Avoidable, Unavoidable, Approved, Uncertain
    Guid? RuleId = null,
    [MaxLength(32)] string? SourceType = null,
    Guid? SourceId = null,
    [MaxLength(32)] string EvidenceType = "ReportedEstimate",
    IReadOnlyList<ImpactLinkInput>? ImpactLinks = null,
    [MaxLength(120)] string? ClientId = null);

public sealed record UpdateDisruptionIncidentRequest(
    [MaxLength(160)] string? Title = null,
    DateOnly? LocalDate = null,
    [MaxLength(16)] string? PrecisionMode = null,
    DateTimeOffset? StartUtc = null,
    DateTimeOffset? EndUtc = null,
    [Range(0, 1440)] int? DurationMinutes = null,
    [MaxLength(64)] string? Category = null,
    [MaxLength(500)] string? Description = null,
    [MaxLength(300)] string? TriggerNotes = null,
    [MaxLength(32)] string? Classification = null,
    Guid? RuleId = null,
    [MaxLength(32)] string? EvidenceType = null,
    int? ExpectedVersion = null);

public sealed record ConfirmBreachAssessmentRequest(
    int ExpectedVersion,
    [Required, MaxLength(128)] string EvidenceHash,
    [MaxLength(32)] string? ClassificationOverride = null,
    [MaxLength(120)] string? IdempotencyKey = null);

public sealed record DismissBreachAssessmentRequest(
    int ExpectedVersion,
    [Required, MaxLength(300)] string Reason);

public sealed record ChecklistTaskItemDto(Guid Id, string Title, string Status, string Priority, int? EstimatedMinutes);
public sealed record ChecklistHabitItemDto(Guid Id, string Name, string Status, decimal Value, decimal TargetValue, string Unit);
public sealed record ChecklistBlockItemDto(Guid Id, string Title, string BlockKind, string Status, TimeOnly StartTime, TimeOnly EndTime);
public sealed record ChecklistAvoidItemDto(
    Guid OccurrenceId,
    Guid RuleId,
    string Title,
    string RuleType,
    int? TargetMinutes,
    string Status,
    int? ObservedMinutes,
    bool PenaltyEnabled,
    string? ReplacementAction);

public sealed record DailyChecklistDto(
    DateOnly Date,
    string Timezone,
    int GrossEarnedXp,
    int RawCandidateXp,
    int AppliedDeductionXp,
    int DailyCapXp,
    int NetXp,
    bool ImpactEnabled,
    int AvoidableDisruptionCount,
    int NeutralDisruptionCount,
    int UncertainDisruptionCount,
    IReadOnlyList<ChecklistTaskItemDto> ToDoTasks,
    IReadOnlyList<ChecklistHabitItemDto> ToDoHabits,
    IReadOnlyList<ChecklistBlockItemDto> ToDoBlocks,
    IReadOnlyList<ChecklistAvoidItemDto> ToAvoidOccurrences);

public sealed record IncidentDetailDto(
    DisruptionIncident Incident,
    IReadOnlyList<ImpactLink> Links,
    IReadOnlyList<BreachAssessment> Assessments);

public sealed record EvaluateIncidentDto(
    Guid IncidentId,
    IReadOnlyList<BreachAssessment> Assessments,
    int DailyGrossXp,
    int DailyCapXp,
    int EstimatedAdditionalAppliedXp,
    bool ImpactPolicyEnabled,
    string? Message);

public sealed record ConfirmAssessmentResultDto(
    BreachAssessment Assessment,
    int DayGrossEarnedXp,
    int DayCapXp,
    int DayAppliedDeductionXp,
    int DayNetXp);

public sealed record RuleImpactBreakdownDto(
    Guid RuleId,
    string Title,
    int BreachCount,
    int RawCandidateXp,
    int AppliedXp);

public sealed record ImpactAnalyticsDto(
    DateOnly From,
    DateOnly To,
    string Period,
    int EligibleElapsedOccurrences,
    int ObservedOccurrences,
    double CoveragePercent,
    double? ObservedAdherencePercent,
    int ConfirmedBreachCount,
    int AvoidableIncidentCount,
    int NeutralIncidentCount,
    int UncertainIncidentCount,
    int DistinctAffectedCommitmentsCount,
    int ConfirmedImpactedMinutes,
    int ReportedEstimatedImpactMinutes,
    int GrossEarnedXp,
    int RawCandidateXp,
    int AppliedDeductionXp,
    int NetXp,
    IReadOnlyList<RuleImpactBreakdownDto> ByRule,
    IReadOnlyList<DisruptionIncident> Incidents);

public interface IDisciplineService
{
    Task<DailyChecklistDto> GetDailyChecklistAsync(Guid ownerId, DateOnly? date, CancellationToken ct);

    Task<IReadOnlyList<AvoidanceRuleViewDto>> ListRulesAsync(Guid ownerId, bool includeArchived, CancellationToken ct);
    Task<AvoidanceRule> CreateRuleAsync(Guid ownerId, CreateAvoidanceRuleRequest request, CancellationToken ct);
    Task<AvoidanceRule> UpdateRuleAsync(Guid ownerId, Guid ruleId, UpdateAvoidanceRuleRequest request, CancellationToken ct);

    Task<IReadOnlyList<AvoidanceOccurrence>> GetOccurrencesAsync(Guid ownerId, DateOnly from, DateOnly to, Guid? ruleId, CancellationToken ct);
    Task<AvoidanceOccurrence> CheckInOccurrenceAsync(Guid ownerId, Guid occurrenceId, CheckInAvoidanceRequest request, CancellationToken ct);

    Task<IReadOnlyList<DisruptionIncident>> ListIncidentsAsync(Guid ownerId, DateOnly? from, DateOnly? to, string? classification, string? category, Guid? ruleId, int limit, CancellationToken ct);
    Task<IncidentDetailDto> GetIncidentDetailAsync(Guid ownerId, Guid incidentId, CancellationToken ct);
    Task<IncidentDetailDto> CreateIncidentAsync(Guid ownerId, CreateDisruptionIncidentRequest request, CancellationToken ct);
    Task<IncidentDetailDto> UpdateIncidentAsync(Guid ownerId, Guid incidentId, UpdateDisruptionIncidentRequest request, CancellationToken ct);
    Task VoidIncidentAsync(Guid ownerId, Guid incidentId, int? expectedVersion, string? reason, CancellationToken ct);
    Task<IReadOnlyList<ImpactLink>> AddImpactLinksAsync(Guid ownerId, Guid incidentId, IReadOnlyList<ImpactLinkInput> links, CancellationToken ct);

    Task<EvaluateIncidentDto> EvaluateIncidentAsync(Guid ownerId, Guid incidentId, CancellationToken ct);
    Task<ConfirmAssessmentResultDto> ConfirmAssessmentAsync(Guid ownerId, Guid assessmentId, ConfirmBreachAssessmentRequest request, CancellationToken ct);
    Task<BreachAssessment> DismissAssessmentAsync(Guid ownerId, Guid assessmentId, DismissBreachAssessmentRequest request, CancellationToken ct);

    Task<ImpactAnalyticsDto> GetImpactAnalyticsAsync(Guid ownerId, string period, DateOnly? from, DateOnly? to, string? lifeArea, Guid? ruleId, CancellationToken ct);
}
