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

public interface ICalendarService
{
    Task<IReadOnlyList<CalendarEvent>> ListAsync(Guid ownerId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken ct);
    Task<CalendarEvent> CreateAsync(Guid ownerId, CreateCalendarEventRequest request, CancellationToken ct);
}

public sealed class CalendarService(AppDbContext db) : ICalendarService
{
    public async Task<IReadOnlyList<CalendarEvent>> ListAsync(Guid ownerId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken ct) =>
        await db.CalendarEvents
            .Where(e => e.OwnerId == ownerId && e.EndsAtUtc >= fromUtc && e.StartsAtUtc <= toUtc)
            .OrderBy(e => e.StartsAtUtc)
            .ToListAsync(ct);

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
