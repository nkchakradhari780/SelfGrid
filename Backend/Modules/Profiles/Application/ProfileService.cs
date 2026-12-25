using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Profiles.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Profiles.Application;

public sealed class ProfileService(AppDbContext db) : IProfileService
{
    public async Task<ProfileDto> GetMyProfileAsync(Guid userId, CancellationToken ct)
    {
        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId, ct)
                      ?? throw new KeyNotFoundException("Profile not found.");

        return MapToDto(profile);
    }

    public async Task<ProfileDto> UpdateMyProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct)
    {
        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId, ct)
                      ?? throw new KeyNotFoundException("Profile not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != profile.Version)
        {
            throw new ConcurrencyException("Profile version mismatch.");
        }

        if (request.TimezoneId is not null)
        {
            try
            {
                _ = TimeZoneInfo.FindSystemTimeZoneById(request.TimezoneId);
            }
            catch (TimeZoneNotFoundException)
            {
                throw new DomainException($"Invalid timezone '{request.TimezoneId}'.", StatusCodes.Status400BadRequest);
            }

            profile.TimezoneId = request.TimezoneId;
        }

        if (request.DisplayName is not null) profile.DisplayName = request.DisplayName.Trim();
        if (request.CurrencyCode is not null) profile.CurrencyCode = request.CurrencyCode.Trim().ToUpperInvariant();
        if (request.WorkStartTime.HasValue) profile.WorkStartTime = request.WorkStartTime.Value;
        if (request.WorkEndTime.HasValue) profile.WorkEndTime = request.WorkEndTime.Value;
        if (request.CommuteMinutes.HasValue) profile.CommuteMinutes = request.CommuteMinutes.Value;
        if (request.SleepTargetMinutes.HasValue) profile.SleepTargetMinutes = request.SleepTargetMinutes.Value;
        if (request.DailyStudyMinutes.HasValue) profile.DailyStudyMinutes = request.DailyStudyMinutes.Value;
        if (request.LifeAreas is not null) profile.LifeAreasJson = JsonSerializer.Serialize(request.LifeAreas);
        if (request.OnboardingCompleted.HasValue) profile.OnboardingCompleted = request.OnboardingCompleted.Value;

        if (profile.WorkEndTime <= profile.WorkStartTime)
        {
            throw new DomainException("WorkEndTime must be after WorkStartTime.", StatusCodes.Status400BadRequest);
        }

        profile.UpdatedAtUtc = DateTimeOffset.UtcNow;
        profile.Version++;

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Profiles.ProfileUpdated",
            Payload = JsonSerializer.Serialize(new { profile.UserId, profile.Version, OccurredAtUtc = profile.UpdatedAtUtc })
        });

        await db.SaveChangesAsync(ct);
        return MapToDto(profile);
    }

    public async Task<ScheduleImpactPreviewResponse> PreviewScheduleImpactAsync(
        Guid userId,
        ScheduleImpactPreviewRequest request,
        CancellationToken ct)
    {
        if (request.ProposedWorkEndTime <= request.ProposedWorkStartTime)
        {
            throw new DomainException("ProposedWorkEndTime must be after ProposedWorkStartTime.", StatusCodes.Status400BadRequest);
        }

        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == userId, ct)
                      ?? throw new KeyNotFoundException("Profile not found.");

        var currentBusyStart = profile.WorkStartTime.AddMinutes(-profile.CommuteMinutes);
        var currentBusyEnd = profile.WorkEndTime.AddMinutes(profile.CommuteMinutes);
        var proposedBusyStart = request.ProposedWorkStartTime.AddMinutes(-request.ProposedCommuteMinutes);
        var proposedBusyEnd = request.ProposedWorkEndTime.AddMinutes(request.ProposedCommuteMinutes);

        var currentBusyMinutes = (int)(currentBusyEnd.ToTimeSpan() - currentBusyStart.ToTimeSpan()).TotalMinutes;
        var proposedBusyMinutes = (int)(proposedBusyEnd.ToTimeSpan() - proposedBusyStart.ToTimeSpan()).TotalMinutes;
        var availableDelta = currentBusyMinutes - proposedBusyMinutes;

        return new ScheduleImpactPreviewResponse(
            currentBusyStart,
            currentBusyEnd,
            proposedBusyStart,
            proposedBusyEnd,
            availableDelta,
            RequiresPlanReview: availableDelta != 0 || currentBusyStart != proposedBusyStart || currentBusyEnd != proposedBusyEnd);
    }

    private static ProfileDto MapToDto(UserProfile profile)
    {
        var areas = JsonSerializer.Deserialize<List<string>>(profile.LifeAreasJson) ?? [];
        return new ProfileDto(
            profile.UserId,
            profile.DisplayName,
            profile.TimezoneId,
            profile.CurrencyCode,
            profile.WorkStartTime,
            profile.WorkEndTime,
            profile.CommuteMinutes,
            profile.SleepTargetMinutes,
            profile.DailyStudyMinutes,
            areas,
            profile.OnboardingCompleted,
            profile.Version);
    }
}
