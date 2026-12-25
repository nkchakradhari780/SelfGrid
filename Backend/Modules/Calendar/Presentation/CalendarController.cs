using Backend.BuildingBlocks.Security;
using Backend.Modules.Calendar.Application;
using Backend.Modules.Calendar.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Calendar.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/calendar")]
public sealed class CalendarController(ICalendarService calendarService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("events")]
    public async Task<ActionResult<IReadOnlyList<CalendarEvent>>> List(
        [FromQuery] DateTimeOffset fromUtc,
        [FromQuery] DateTimeOffset toUtc,
        CancellationToken ct) =>
        Ok(await calendarService.ListAsync(currentUser.GetRequiredUserId(), fromUtc, toUtc, ct));

    [HttpGet("feed")]
    public async Task<ActionResult<IReadOnlyList<CalendarFeedItemDto>>> GetFeed(
        [FromQuery] DateOnly from,
        [FromQuery] DateOnly to,
        CancellationToken ct) =>
        Ok(await calendarService.GetFeedAsync(currentUser.GetRequiredUserId(), from, to, ct));

    [HttpPost("events")]
    public async Task<ActionResult<CalendarEvent>> Create([FromBody] CreateCalendarEventRequest request, CancellationToken ct) =>
        Ok(await calendarService.CreateAsync(currentUser.GetRequiredUserId(), request, ct));
}
