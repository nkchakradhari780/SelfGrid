using Backend.BuildingBlocks.Security;
using Backend.Modules.Analytics.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Analytics.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/analytics")]
public sealed class AnalyticsController(IAnalyticsService analyticsService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("dashboard")]
    public async Task<ActionResult<DashboardSummaryDto>> GetDashboard(
        [FromQuery] DateOnly? date = null,
        CancellationToken ct = default) =>
        Ok(await analyticsService.GetDashboardAsync(currentUser.GetRequiredUserId(), date, ct));

    [HttpGet("contributions")]
    public async Task<ActionResult<ContributionGraphResponse>> GetContributions(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] int? year = null,
        [FromQuery] string dimensionType = "overall",
        [FromQuery] string? dimensionId = null,
        [FromQuery] string metric = "count",
        CancellationToken ct = default) =>
        Ok(await analyticsService.GetContributionsAsync(
            currentUser.GetRequiredUserId(), from, to, year, dimensionType, dimensionId, metric, ct));

    [HttpGet("contributions/{date}/activities")]
    public async Task<ActionResult<IReadOnlyList<ActivityDto>>> GetContributionDayActivities(
        DateOnly date,
        [FromQuery] string dimensionType = "overall",
        [FromQuery] string? dimensionId = null,
        CancellationToken ct = default) =>
        Ok(await analyticsService.GetContributionDayActivitiesAsync(
            currentUser.GetRequiredUserId(), date, dimensionType, dimensionId, ct));
}
