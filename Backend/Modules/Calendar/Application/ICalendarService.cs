using Backend.Modules.Calendar.Domain;

namespace Backend.Modules.Calendar.Application;

public sealed record CalendarFeedItemDto(
    Guid Id,
    string SourceType, // event, schedule_block, task_due
    string Title,
    string LifeArea,
    DateOnly Date,
    TimeOnly? StartTime,
    TimeOnly? EndTime,
    bool IsAllDay,
    string Status);

public interface ICalendarService
{
    Task<IReadOnlyList<CalendarEvent>> ListAsync(Guid ownerId, DateTimeOffset fromUtc, DateTimeOffset toUtc, CancellationToken ct);
    Task<IReadOnlyList<CalendarFeedItemDto>> GetFeedAsync(Guid ownerId, DateOnly from, DateOnly to, CancellationToken ct);
    Task<CalendarEvent> CreateAsync(Guid ownerId, CreateCalendarEventRequest request, CancellationToken ct);
}
