using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Focus.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Focus.Application;

public sealed class FocusService(AppDbContext db, IActivityService activityService) : IFocusService
{
    public async Task<IReadOnlyList<FocusSession>> ListAsync(Guid ownerId, CancellationToken ct) =>
        await db.FocusSessions
            .Where(f => f.OwnerId == ownerId && f.Status != "discarded")
            .OrderByDescending(f => f.StartedAtUtc)
            .Take(100)
            .ToListAsync(ct);

    public async Task<FocusSessionDetailDto?> GetActiveAsync(Guid ownerId, CancellationToken ct)
    {
        var active = await db.FocusSessions
            .Where(f => f.OwnerId == ownerId && (f.Status == "running" || f.Status == "paused"))
            .OrderByDescending(f => f.StartedAtUtc)
            .FirstOrDefaultAsync(ct);

        if (active is null) return null;

        var segments = await db.FocusSegments
            .Where(s => s.OwnerId == ownerId && s.FocusSessionId == active.Id)
            .OrderBy(s => s.StartUtc)
            .ToListAsync(ct);

        return new FocusSessionDetailDto(active, segments);
    }

    public async Task<FocusSession> StartAsync(Guid ownerId, StartFocusRequest request, CancellationToken ct)
    {
        var existingActive = await db.FocusSessions.AnyAsync(
            f => f.OwnerId == ownerId && (f.Status == "running" || f.Status == "paused"), ct);
        if (existingActive)
        {
            throw new DomainException(
                "An active focus session is already in progress. Pause, complete, or discard it before starting another.",
                StatusCodes.Status409Conflict);
        }

        var now = DateTimeOffset.UtcNow;
        var mode = string.IsNullOrWhiteSpace(request.Mode) ? "pomodoro" : request.Mode.Trim().ToLowerInvariant();
        if (mode is not ("pomodoro" or "countdown" or "stopwatch" or "deep_work" or "time_block"))
            throw new DomainException("Mode must be pomodoro, countdown, stopwatch, deep_work, or time_block.");

        var lifeArea = request.LifeArea.Trim();
        if (request.PrimaryCategoryId.HasValue)
        {
            var cat = await db.TimeCategories.FirstOrDefaultAsync(
                          c => c.Id == request.PrimaryCategoryId.Value && c.OwnerId == ownerId, ct)
                      ?? throw new KeyNotFoundException("Time category not found.");
            lifeArea = cat.LifeArea;
        }

        var session = new FocusSession
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            Mode = mode,
            LifeArea = lifeArea,
            PrimaryCategoryId = request.PrimaryCategoryId,
            TaskId = request.TaskId,
            ProjectId = request.ProjectId,
            SkillId = request.SkillId,
            ScheduleBlockId = request.ScheduleBlockId,
            TargetDurationMinutes = request.TargetDurationMinutes,
            Status = "running",
            StartedAtUtc = now,
            LastResumedAtUtc = now
        };
        db.FocusSessions.Add(session);
        db.FocusSegments.Add(new FocusSegment
        {
            OwnerId = ownerId,
            FocusSessionId = session.Id,
            SegmentType = "active",
            StartUtc = now
        });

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

        await CloseOpenSegmentAsync(ownerId, session.Id, now, ct);
        db.FocusSegments.Add(new FocusSegment
        {
            OwnerId = ownerId,
            FocusSessionId = session.Id,
            SegmentType = "paused",
            StartUtc = now
        });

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
        await CloseOpenSegmentAsync(ownerId, session.Id, now, ct);
        db.FocusSegments.Add(new FocusSegment
        {
            OwnerId = ownerId,
            FocusSessionId = session.Id,
            SegmentType = "active",
            StartUtc = now
        });

        session.LastResumedAtUtc = now;
        session.Status = "running";
        session.UpdatedAtUtc = now;
        session.Version++;
        await db.SaveChangesAsync(ct);
        return session;
    }

    public async Task<FocusSession> CompleteAsync(
        Guid ownerId, Guid sessionId, CompleteFocusRequest? request, CancellationToken ct)
    {
        var session = await db.FocusSessions.FirstOrDefaultAsync(f => f.Id == sessionId && f.OwnerId == ownerId, ct)
                      ?? throw new KeyNotFoundException("Focus session not found.");

        if (session.Status == "completed")
            return session;
        if (session.Status == "discarded")
            throw new DomainException("Discarded focus sessions cannot be completed.", StatusCodes.Status409Conflict);

        var now = DateTimeOffset.UtcNow;
        if (session.Status == "running" && session.LastResumedAtUtc.HasValue)
        {
            session.AccumulatedActiveSeconds += Math.Max(0, (int)(now - session.LastResumedAtUtc.Value).TotalSeconds);
        }

        if (request?.AdjustedMinutes is not null)
        {
            session.AccumulatedActiveSeconds = request.AdjustedMinutes.Value * 60;
            session.IsLongSessionConfirmed = true;
        }
        else if (request?.ConfirmLongSession == true)
        {
            session.IsLongSessionConfirmed = true;
        }

        if (!string.IsNullOrWhiteSpace(request?.Notes))
        {
            session.Notes = request.Notes.Trim();
        }

        await CloseOpenSegmentAsync(ownerId, session.Id, now, ct);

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
        if (session.ScheduleBlockId.HasValue) links.Add(("schedule_block", session.ScheduleBlockId.Value));
        if (session.PrimaryCategoryId.HasValue) links.Add(("time_category", session.PrimaryCategoryId.Value));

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

    public async Task<FocusSession> DiscardAsync(Guid ownerId, Guid sessionId, CancellationToken ct)
    {
        var session = await db.FocusSessions.FirstOrDefaultAsync(f => f.Id == sessionId && f.OwnerId == ownerId, ct)
                      ?? throw new KeyNotFoundException("Focus session not found.");

        if (session.Status == "completed")
            throw new DomainException("Completed focus sessions cannot be discarded.", StatusCodes.Status409Conflict);
        if (session.Status == "discarded")
            return session;

        var now = DateTimeOffset.UtcNow;
        await CloseOpenSegmentAsync(ownerId, session.Id, now, ct);

        session.LastResumedAtUtc = null;
        session.Status = "discarded";
        session.UpdatedAtUtc = now;
        session.Version++;
        await db.SaveChangesAsync(ct);
        return session;
    }

    private async Task CloseOpenSegmentAsync(Guid ownerId, Guid sessionId, DateTimeOffset now, CancellationToken ct)
    {
        var openSegments = await db.FocusSegments
            .Where(s => s.OwnerId == ownerId && s.FocusSessionId == sessionId && s.EndUtc == null)
            .ToListAsync(ct);

        foreach (var seg in openSegments)
        {
            seg.EndUtc = now;
        }
    }
}
