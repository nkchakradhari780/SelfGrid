using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.Profiles.Application;

public sealed record ProfileDto(
    Guid UserId,
    string DisplayName,
    string TimezoneId,
    string CurrencyCode,
    TimeOnly WorkStartTime,
    TimeOnly WorkEndTime,
    int CommuteMinutes,
    int SleepTargetMinutes,
    int DailyStudyMinutes,
    IReadOnlyList<string> LifeAreas,
    bool OnboardingCompleted,
    int Version);

public sealed record UpdateProfileRequest(
    [MaxLength(120)] string? DisplayName,
    [MaxLength(64)] string? TimezoneId,
    [StringLength(3, MinimumLength = 3)] string? CurrencyCode,
    TimeOnly? WorkStartTime,
    TimeOnly? WorkEndTime,
    [Range(0, 480)] int? CommuteMinutes,
    [Range(180, 720)] int? SleepTargetMinutes,
    [Range(0, 720)] int? DailyStudyMinutes,
    IReadOnlyList<string>? LifeAreas,
    bool? OnboardingCompleted,
    int? ExpectedVersion);

public sealed record ScheduleImpactPreviewRequest(
    TimeOnly ProposedWorkStartTime,
    TimeOnly ProposedWorkEndTime,
    [Range(0, 480)] int ProposedCommuteMinutes);

public sealed record ScheduleImpactPreviewResponse(
    TimeOnly CurrentBusyStart,
    TimeOnly CurrentBusyEnd,
    TimeOnly ProposedBusyStart,
    TimeOnly ProposedBusyEnd,
    int AvailableMinutesDelta,
    bool RequiresPlanReview);
