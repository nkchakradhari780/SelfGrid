using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Gamification.Application;
using Backend.Modules.ProfessionalDevelopment.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.ProfessionalDevelopment.Application;

public sealed class ProDevService(
    AppDbContext db,
    IActivityService activityService,
    IGamificationService gamificationService) : IProDevService
{
    public async Task<IReadOnlyList<PracticeSession>> ListAsync(
        Guid ownerId, string? practiceType, CancellationToken ct)
    {
        var query = db.PracticeSessions.Where(p => p.OwnerId == ownerId);
        if (!string.IsNullOrWhiteSpace(practiceType))
        {
            var pt = practiceType.Trim().ToLowerInvariant();
            query = query.Where(p => p.PracticeType == pt);
        }
        return await query.OrderByDescending(p => p.OccurredAtUtc).ToListAsync(ct);
    }

    public async Task<ProDevSummaryDto> GetSummaryAsync(Guid ownerId, DateOnly date, CancellationToken ct)
    {
        var tzId = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        var fromUtc = new DateTimeOffset(date.AddDays(-8).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        var recent = await db.PracticeSessions
            .Where(p => p.OwnerId == ownerId && p.OccurredAtUtc >= fromUtc)
            .ToListAsync(ct);

        var weekStart = date.AddDays(-6);
        var todayMinutes = 0;
        var weeklyMinutes = 0;
        foreach (var s in recent)
        {
            var local = ToLocalDate(s.OccurredAtUtc, tzId);
            if (local == date) todayMinutes += s.DurationMinutes;
            if (local >= weekStart && local <= date) weeklyMinutes += s.DurationMinutes;
        }

        var totalSessions = await db.PracticeSessions.CountAsync(p => p.OwnerId == ownerId, ct);
        var rated = await db.PracticeSessions
            .Where(p => p.OwnerId == ownerId && p.SelfRating.HasValue)
            .Select(p => (double)p.SelfRating!.Value)
            .ToListAsync(ct);
        double? avgRating = rated.Count > 0 ? Math.Round(rated.Average(), 2) : null;

        var targetVal = await db.TargetVersions
            .Where(t => t.OwnerId == ownerId && t.LifeArea == "communication" && t.EffectiveFrom <= date)
            .OrderByDescending(t => t.EffectiveFrom)
            .ThenByDescending(t => t.CreatedAtUtc)
            .Select(t => (int?)t.TargetValue)
            .FirstOrDefaultAsync(ct);

        return new ProDevSummaryDto(date, todayMinutes, weeklyMinutes, targetVal, avgRating, totalSessions);
    }

    private static DateOnly ToLocalDate(DateTimeOffset utc, string timezoneId)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, tz).DateTime);
        }
        catch (TimeZoneNotFoundException)
        {
            return DateOnly.FromDateTime(utc.UtcDateTime);
        }
    }

    public async Task<PracticeSession> LogAsync(Guid ownerId, LogPracticeRequest request, CancellationToken ct)
    {
        var occurredAt = request.OccurredAtUtc ?? DateTimeOffset.UtcNow;
        var session = new PracticeSession
        {
            OwnerId = ownerId,
            PracticeType = request.PracticeType.Trim().ToLowerInvariant(),
            Topic = request.Topic.Trim(),
            DurationMinutes = request.DurationMinutes,
            SelfRating = request.SelfRating,
            Notes = request.Notes?.Trim(),
            OccurredAtUtc = occurredAt
        };
        db.PracticeSessions.Add(session);

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        await activityService.UpsertAsync(new UpsertActivityCommand(
            OwnerId: ownerId,
            SourceModule: "professional_development",
            SourceType: "practice_session",
            SourceId: session.Id,
            OccurrenceId: null,
            SourceVersion: session.Version,
            ActivityKind: "practice_logged",
            LifeArea: "communication",
            Title: $"{session.PracticeType}: {session.Topic}",
            OccurredAtUtc: occurredAt,
            TimezoneId: tz,
            DurationSeconds: request.DurationMinutes * 60,
            Status: "completed"), ct);

        await gamificationService.AwardXpAsync(
            ownerId, "professional_development", session.Id, $"prodev:{session.Id}", 20, $"Practice: {session.Topic}", ct);

        await db.SaveChangesAsync(ct);
        return session;
    }
}
