using Backend.BuildingBlocks.Security;
using Backend.Modules.Analytics.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Analytics.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/time")]
public sealed class TimeAnalyticsController(
    ITimeAnalyticsService timeAnalyticsService,
    ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("overview")]
    public async Task<ActionResult<TimeOverviewResponseDto>> GetOverview(
        [FromQuery] DateOnly? date = null,
        [FromQuery] string? zone = null,
        CancellationToken ct = default)
    {
        var targetDate = date ?? DateOnly.FromDateTime(DateTime.UtcNow);
        return Ok(await timeAnalyticsService.GetOverviewAsync(currentUser.GetRequiredUserId(), targetDate, zone, ct));
    }

    [HttpGet("day/{date}")]
    public async Task<ActionResult<DayAuditResponseDto>> GetDayAudit(
        DateOnly date,
        [FromQuery] string? zone = null,
        CancellationToken ct = default) =>
        Ok(await timeAnalyticsService.GetDayAuditAsync(currentUser.GetRequiredUserId(), date, zone, ct));

    [HttpGet("analytics")]
    public async Task<ActionResult<TimeAnalyticsResponseDto>> GetAnalytics(
        [FromQuery] string period = "weekly",
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? zone = null,
        CancellationToken ct = default) =>
        Ok(await timeAnalyticsService.GetAnalyticsAsync(
            currentUser.GetRequiredUserId(), period, from, to, categoryId, zone, ct));
}
