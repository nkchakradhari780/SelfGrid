using Backend.BuildingBlocks.Security;
using Backend.Modules.ProfessionalDevelopment.Application;
using Backend.Modules.ProfessionalDevelopment.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.ProfessionalDevelopment.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/professional-development")]
public sealed class ProDevController(IProDevService proDevService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("sessions")]
    public async Task<ActionResult<IReadOnlyList<PracticeSession>>> List(
        [FromQuery] string? practiceType = null,
        CancellationToken ct = default) =>
        Ok(await proDevService.ListAsync(currentUser.GetRequiredUserId(), practiceType, ct));

    [HttpGet("summary")]
    public async Task<ActionResult<ProDevSummaryDto>> GetSummary(
        [FromQuery] DateOnly? date = null,
        CancellationToken ct = default) =>
        Ok(await proDevService.GetSummaryAsync(
            currentUser.GetRequiredUserId(),
            date ?? DateOnly.FromDateTime(DateTime.UtcNow),
            ct));

    [HttpPost("sessions")]
    public async Task<ActionResult<PracticeSession>> Log([FromBody] LogPracticeRequest request, CancellationToken ct) =>
        Ok(await proDevService.LogAsync(currentUser.GetRequiredUserId(), request, ct));
}
