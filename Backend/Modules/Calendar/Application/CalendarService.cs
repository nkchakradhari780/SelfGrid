using System.ComponentModel.DataAnnotations;
using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Backend.Modules.Calendar.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Calendar.Application;

public sealed record CreateCalendarEventRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(64)] string LifeArea,
    DateTimeOffset StartsAtUtc,
    DateTimeOffset EndsAtUtc,
    bool IsAllDay = false,
    string? LinkedModule = null,
    Guid? LinkedEntityId = null);

public sealed class CalendarService(AppDbContext db) : ICalendarService
{
    public async Task<IReadOnlyList<CalendarEvent>> ListAsync(Guid ownerId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken ct) =>
        await db.CalendarEvents
            .Where(e => e.OwnerId == ownerId && e.EndsAtUtc >= fromUtc && e.StartsAtUtc <= toUtc)
            .OrderBy(e => e.StartsAtUtc)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<CalendarFeedItemDto>> GetFeedAsync(
        Guid ownerId, DateOnly from, DateOnly to, CancellationToken ct)
    {
        var fromUtc = new DateTimeOffset(from.ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        var toUtc = new DateTimeOffset(to.ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero);

        var events = await db.CalendarEvents
            .Where(e => e.OwnerId == ownerId && e.EndsAtUtc >= fromUtc && e.StartsAtUtc <= toUtc)
            .ToListAsync(ct);

        var blocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Date >= from && b.Date <= to)
            .ToListAsync(ct);

        var tasks = await db.Tasks
            .Where(t => t.OwnerId == ownerId && t.Status != "archived" && t.DueDate >= from && t.DueDate <= to)
            .ToListAsync(ct);

        var feed = new List<CalendarFeedItemDto>();
        feed.AddRange(events.Select(e => new CalendarFeedItemDto(
            e.Id, "event", e.Title, e.LifeArea,
            DateOnly.FromDateTime(e.StartsAtUtc.UtcDateTime),
            e.IsAllDay ? null : TimeOnly.FromDateTime(e.StartsAtUtc.UtcDateTime),
            e.IsAllDay ? null : TimeOnly.FromDateTime(e.EndsAtUtc.UtcDateTime),
            e.IsAllDay, "scheduled")));

        feed.AddRange(blocks.Select(b => new CalendarFeedItemDto(
            b.Id, "schedule_block", b.Title, b.LifeArea,
            b.Date, b.StartTime, b.EndTime, false, b.Status.ToLowerInvariant())));

        feed.AddRange(tasks.Select(t => new CalendarFeedItemDto(
            t.Id, "task_due", t.Title, t.LifeArea,
            t.DueDate!.Value, null, null, true, t.Status)));

        return feed.OrderBy(i => i.Date).ThenBy(i => i.StartTime ?? TimeOnly.MinValue).ToList();
    }

    public async Task<CalendarEvent> CreateAsync(Guid ownerId, CreateCalendarEventRequest request, CancellationToken ct)
    {
        if (request.EndsAtUtc <= request.StartsAtUtc)
            throw new DomainException("EndsAtUtc must be after StartsAtUtc.");

        var ev = new CalendarEvent
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            LifeArea = string.IsNullOrWhiteSpace(request.LifeArea) ? "productivity" : request.LifeArea.Trim(),
            StartsAtUtc = request.StartsAtUtc,
            EndsAtUtc = request.EndsAtUtc,
            IsAllDay = request.IsAllDay,
            LinkedModule = request.LinkedModule,
            LinkedEntityId = request.LinkedEntityId
        };
        db.CalendarEvents.Add(ev);
        await db.SaveChangesAsync(ct);
        return ev;
    }
}
