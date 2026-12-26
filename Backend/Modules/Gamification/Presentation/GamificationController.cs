using Backend.BuildingBlocks.Security;
using Backend.Modules.Gamification.Application;
using Backend.Modules.Gamification.Domain;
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

    [HttpGet("impact-policy")]
    public async Task<ActionResult<ImpactPolicyViewDto>> GetImpactPolicy(CancellationToken ct) =>
        Ok(await gamificationService.GetImpactPolicyAsync(currentUser.GetRequiredUserId(), ct));

    [HttpPost("impact-policy")]
    public async Task<ActionResult<XpImpactPolicyVersion>> UpdateImpactPolicy(
        [FromBody] UpdateImpactPolicyRequest request, CancellationToken ct) =>
        Ok(await gamificationService.UpdateImpactPolicyAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpGet("ledger")]
    public async Task<ActionResult<XpLedgerPageDto>> GetLedger(
        [FromQuery] string? entryType = null,
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery] int limit = 50,
        CancellationToken ct = default) =>
        Ok(await gamificationService.GetLedgerAsync(currentUser.GetRequiredUserId(), entryType, from, to, limit, ct));
}
