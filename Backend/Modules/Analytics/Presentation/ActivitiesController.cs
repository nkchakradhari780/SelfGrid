using Backend.BuildingBlocks.Security;
using Backend.Modules.Analytics.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Analytics.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/activities")]
public sealed class ActivitiesController(IActivityService activityService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<ActivityDto>>> GetActivities(
        [FromQuery] DateOnly? from,
        [FromQuery] DateOnly? to,
        [FromQuery] string? area,
        [FromQuery] string? source,
        [FromQuery] string? status,
        [FromQuery] int limit = 50,
        [FromQuery] int offset = 0,
        CancellationToken ct = default)
    {
        var items = await activityService.GetActivitiesAsync(
            currentUser.GetRequiredUserId(), from, to, area, source, status, limit, offset, ct);
        return Ok(items);
    }
}
