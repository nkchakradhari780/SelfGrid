using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.Discipline.Domain;

public sealed class AvoidanceRule : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string? Purpose { get; set; }
    public string LifeArea { get; set; } = "habits";
    public string RuleType { get; set; } = "ObserveOnly"; // AvoidEntirely, DurationUpperLimit, ProtectedWindow, CountLimit, SpecificAction, ObserveOnly
    public int? TargetMinutes { get; set; }
    public int? TargetCount { get; set; }
    public TimeOnly? WindowStartTime { get; set; }
    public TimeOnly? WindowEndTime { get; set; }
    public string WeekdaysCsv { get; set; } = "1,2,3,4,5,6,7";
    public string TimezoneId { get; set; } = "Asia/Kolkata";
    public DateOnly EffectiveFrom { get; set; }
    public DateOnly? EffectiveTo { get; set; }
    public string EvidenceSourcesCsv { get; set; } = "ManualSelfReport,ManualScreenTime,ManualDistractionLog";
    public bool ConfirmationRequired { get; set; } = true;
    public string? ReplacementAction { get; set; }
    public bool PenaltyEnabled { get; set; }
    public string PenaltyMode { get; set; } = "ObserveOnly"; // ObserveOnly, DurationOverageTier, Fixed5, Fixed10, Fixed20
    public int RuleVersion { get; set; } = 1;
    public string Status { get; set; } = "active"; // draft, active, paused, archived
    public string? ClientId { get; set; }
}

public sealed class AvoidanceOccurrence : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid RuleId { get; set; }
    public int RuleVersion { get; set; } = 1;
    public string OccurrenceKey { get; set; } = string.Empty; // "{ruleId}:{yyyy-MM-dd}"
    public DateOnly LocalDate { get; set; }
    public string Status { get; set; } = "Pending"; // Upcoming, Pending, ConfirmedAdhered, WithinLimit, CandidateBreach, ConfirmedBreach, Excused, Rest, Paused, Unobserved, NotApplicable
    public int? ObservedMinutes { get; set; }
    public int? ObservedCount { get; set; }
    public string? SourceRefsJson { get; set; }
    public string? Notes { get; set; }
    public DateTimeOffset? CheckedInAtUtc { get; set; }
}

public sealed class DisruptionIncident : BaseEntity
{
    public Guid OwnerId { get; set; }
    public DateOnly LocalDate { get; set; }
    public string TimezoneAtOccurrence { get; set; } = "Asia/Kolkata";
    public string PrecisionMode { get; set; } = "Unknown"; // Interval, DurationOnly, Unknown
    public DateTimeOffset? StartUtc { get; set; }
    public DateTimeOffset? EndUtc { get; set; }
    public int? DurationMinutes { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Category { get; set; } = "other"; // social_media, unrelated_browsing, context_switch, unexpected_meeting, outage, family_emergency, health_rest, other
    public string? Description { get; set; }
    public string? TriggerNotes { get; set; }
    public string Classification { get; set; } = "Uncertain"; // Avoidable, Unavoidable, Approved, Uncertain
    public string ReviewStatus { get; set; } = "Reported"; // Reported, PendingConfirmation, Confirmed, Dismissed, Corrected, Voided
    public Guid? RuleId { get; set; }
    public string? SourceType { get; set; } // screen_time_log, distraction_log, time_log, manual
    public Guid? SourceId { get; set; }
    public string EvidenceType { get; set; } = "Unknown"; // Observed, ReportedEstimate, Unknown
    public string? ClientId { get; set; }
}

public sealed class ImpactLink : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid IncidentId { get; set; }
    public string TargetType { get; set; } = "task"; // schedule_block, task, goal, mission, project, habit, learning_topic, time_budget
    public Guid TargetId { get; set; }
    public DateOnly AffectedDate { get; set; }
    public string Outcome { get; set; } = "interrupted"; // delayed, interrupted, displaced, cancelled, missed, partial, blocked, deadline_risk
    public DateTimeOffset? VerifiedStartUtc { get; set; }
    public DateTimeOffset? VerifiedEndUtc { get; set; }
    public int? ConfirmedMinutes { get; set; }
    public int? EstimatedMinutes { get; set; }
    public string EvidenceType { get; set; } = "ReportedEstimate"; // Observed, ReportedEstimate, Unknown
    public string? Notes { get; set; }
}

public sealed class BreachAssessment : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string ChargeGroupKey { get; set; } = string.Empty;
    public Guid? PrimaryIncidentId { get; set; }
    public Guid? PrimaryOccurrenceId { get; set; }
    public Guid RuleId { get; set; }
    public int RuleVersion { get; set; } = 1;
    public DateOnly LocalDate { get; set; }
    public string EvidenceHash { get; set; } = string.Empty;
    public int RawCandidateXp { get; set; }
    public int AppliedXp { get; set; }
    public string Status { get; set; } = "Candidate"; // Candidate, Confirmed, HeldAmbiguous, Dismissed, Corrected, Voided
    public string PenaltyStatus { get; set; } = "PendingConfirmation"; // Disabled, NotEligible, PendingConfirmation, Eligible, PartiallyApplied, Applied, ZeroDueToCap, Reversed
    public int PolicyVersion { get; set; } = 1;
    public int CalculationRevision { get; set; } = 1;
    public DateTimeOffset? ConfirmedAtUtc { get; set; }
    public string? DismissReason { get; set; }
}
