using Backend.BuildingBlocks.Security;
using Backend.Modules.ProfessionalDevelopment.Application;
using Backend.Modules.ProfessionalDevelopment.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.ProfessionalDevelopment.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/professional-development/sessions")]
public sealed class ProDevController(IProDevService proDevService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<PracticeSession>>> List(CancellationToken ct) =>
        Ok(await proDevService.ListAsync(currentUser.GetRequiredUserId(), ct));

    [HttpPost]
    public async Task<ActionResult<PracticeSession>> Log([FromBody] LogPracticeRequest request, CancellationToken ct) =>
        Ok(await proDevService.LogAsync(currentUser.GetRequiredUserId(), request, ct));
}
