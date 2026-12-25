using Backend.BuildingBlocks.Security;
using Backend.Modules.Calendar.Application;
using Backend.Modules.Calendar.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Calendar.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/calendar/events")]
public sealed class CalendarController(ICalendarService calendarService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<CalendarEvent>>> List(
        [FromQuery] DateTimeOffset fromUtc,
        [FromQuery] DateTimeOffset toUtc,
        CancellationToken ct) =>
        Ok(await calendarService.ListAsync(currentUser.GetRequiredUserId(), fromUtc, toUtc, ct));

    [HttpPost]
    public async Task<ActionResult<CalendarEvent>> Create([FromBody] CreateCalendarEventRequest request, CancellationToken ct) =>
        Ok(await calendarService.CreateAsync(currentUser.GetRequiredUserId(), request, ct));
}
