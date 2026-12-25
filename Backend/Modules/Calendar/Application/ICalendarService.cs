using Backend.Modules.Calendar.Domain;

namespace Backend.Modules.Calendar.Application;

public interface ICalendarService
{
    Task<IReadOnlyList<CalendarEvent>> ListAsync(Guid ownerId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken ct);
    Task<CalendarEvent> CreateAsync(Guid ownerId, CreateCalendarEventRequest request, CancellationToken ct);
}
