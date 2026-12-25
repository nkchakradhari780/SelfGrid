using Backend.BuildingBlocks.Security;
using Backend.Modules.Gamification.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Gamification.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/gamification")]
public sealed class GamificationController(IGamificationService gamificationService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("experience")]
    public async Task<ActionResult<XpSummaryDto>> GetExperience(CancellationToken ct) =>
        Ok(await gamificationService.GetSummaryAsync(currentUser.GetRequiredUserId(), ct));
}
