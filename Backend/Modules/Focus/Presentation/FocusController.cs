using Backend.BuildingBlocks.Security;
using Backend.Modules.Focus.Application;
using Backend.Modules.Focus.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Focus.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/focus/sessions")]
public sealed class FocusController(IFocusService focusService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FocusSession>>> List(CancellationToken ct) =>
        Ok(await focusService.ListAsync(currentUser.GetRequiredUserId(), ct));

    [HttpPost]
    public async Task<ActionResult<FocusSession>> Start([FromBody] StartFocusRequest request, CancellationToken ct) =>
        Ok(await focusService.StartAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("{sessionId:guid}/pause")]
    public async Task<ActionResult<FocusSession>> Pause(Guid sessionId, CancellationToken ct) =>
        Ok(await focusService.PauseAsync(currentUser.GetRequiredUserId(), sessionId, ct));

    [HttpPost("{sessionId:guid}/resume")]
    public async Task<ActionResult<FocusSession>> Resume(Guid sessionId, CancellationToken ct) =>
        Ok(await focusService.ResumeAsync(currentUser.GetRequiredUserId(), sessionId, ct));

    [HttpPost("{sessionId:guid}/complete")]
    public async Task<ActionResult<FocusSession>> Complete(Guid sessionId, CancellationToken ct) =>
        Ok(await focusService.CompleteAsync(currentUser.GetRequiredUserId(), sessionId, ct));
}
