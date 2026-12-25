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
    public async Task<IReadOnlyList<PracticeSession>> ListAsync(Guid ownerId, CancellationToken ct) =>
        await db.PracticeSessions
            .Where(p => p.OwnerId == ownerId)
            .OrderByDescending(p => p.OccurredAtUtc)
            .ToListAsync(ct);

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
