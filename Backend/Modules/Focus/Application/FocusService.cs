using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Focus.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Focus.Application;

public sealed class FocusService(AppDbContext db, IActivityService activityService) : IFocusService
{
    public async Task<IReadOnlyList<FocusSession>> ListAsync(Guid ownerId, CancellationToken ct) =>
        await db.FocusSessions.Where(f => f.OwnerId == ownerId).OrderByDescending(f => f.StartedAtUtc).ToListAsync(ct);

    public async Task<FocusSession> StartAsync(Guid ownerId, StartFocusRequest request, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var session = new FocusSession
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            Mode = request.Mode.Trim(),
            LifeArea = request.LifeArea.Trim(),
            TaskId = request.TaskId,
            ProjectId = request.ProjectId,
            SkillId = request.SkillId,
            Status = "running",
            StartedAtUtc = now,
            LastResumedAtUtc = now
        };
        db.FocusSessions.Add(session);
        await db.SaveChangesAsync(ct);
        return session;
    }

    public async Task<FocusSession> PauseAsync(Guid ownerId, Guid sessionId, CancellationToken ct)
    {
        var session = await db.FocusSessions.FirstOrDefaultAsync(f => f.Id == sessionId && f.OwnerId == ownerId, ct)
                      ?? throw new KeyNotFoundException("Focus session not found.");

        if (session.Status != "running")
            throw new DomainException("Only running focus sessions can be paused.", StatusCodes.Status409Conflict);

        var now = DateTimeOffset.UtcNow;
        if (session.LastResumedAtUtc.HasValue)
        {
            session.AccumulatedActiveSeconds += Math.Max(0, (int)(now - session.LastResumedAtUtc.Value).TotalSeconds);
        }
        session.LastResumedAtUtc = null;
        session.Status = "paused";
        session.UpdatedAtUtc = now;
        session.Version++;
        await db.SaveChangesAsync(ct);
        return session;
    }

    public async Task<FocusSession> ResumeAsync(Guid ownerId, Guid sessionId, CancellationToken ct)
    {
        var session = await db.FocusSessions.FirstOrDefaultAsync(f => f.Id == sessionId && f.OwnerId == ownerId, ct)
                      ?? throw new KeyNotFoundException("Focus session not found.");

        if (session.Status != "paused")
            throw new DomainException("Only paused focus sessions can be resumed.", StatusCodes.Status409Conflict);

        var now = DateTimeOffset.UtcNow;
        session.LastResumedAtUtc = now;
        session.Status = "running";
        session.UpdatedAtUtc = now;
        session.Version++;
        await db.SaveChangesAsync(ct);
        return session;
    }

    public async Task<FocusSession> CompleteAsync(Guid ownerId, Guid sessionId, CancellationToken ct)
    {
        var session = await db.FocusSessions.FirstOrDefaultAsync(f => f.Id == sessionId && f.OwnerId == ownerId, ct)
                      ?? throw new KeyNotFoundException("Focus session not found.");

        if (session.Status == "completed")
            return session;

        var now = DateTimeOffset.UtcNow;
        if (session.Status == "running" && session.LastResumedAtUtc.HasValue)
        {
            session.AccumulatedActiveSeconds += Math.Max(0, (int)(now - session.LastResumedAtUtc.Value).TotalSeconds);
        }

        session.LastResumedAtUtc = null;
        session.Status = "completed";
        session.CompletedAtUtc = now;
        session.UpdatedAtUtc = now;
        session.Version++;

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        var links = new List<(string, Guid)>();
        if (session.TaskId.HasValue) links.Add(("task", session.TaskId.Value));
        if (session.ProjectId.HasValue) links.Add(("project", session.ProjectId.Value));
        if (session.SkillId.HasValue) links.Add(("skill", session.SkillId.Value));

        await activityService.UpsertAsync(new UpsertActivityCommand(
            OwnerId: ownerId,
            SourceModule: "focus",
            SourceType: "focus_session",
            SourceId: session.Id,
            OccurrenceId: null,
            SourceVersion: session.Version,
            ActivityKind: "focus_completed",
            LifeArea: session.LifeArea,
            Title: session.Title,
            OccurredAtUtc: now,
            TimezoneId: tz,
            DurationSeconds: session.AccumulatedActiveSeconds,
            Status: "completed",
            Links: links), ct);

        await db.SaveChangesAsync(ct);
        return session;
    }
}
