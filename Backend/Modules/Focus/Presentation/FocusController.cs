using Backend.BuildingBlocks.Security;
using Backend.Modules.Focus.Application;
using Backend.Modules.Focus.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;
using Microsoft.AspNetCore.Mvc.ModelBinding;

namespace Backend.Modules.Focus.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/focus/sessions")]
public sealed class FocusController(IFocusService focusService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<FocusSession>>> List(CancellationToken ct) =>
        Ok(await focusService.ListAsync(currentUser.GetRequiredUserId(), ct));

    [HttpGet("active")]
    public async Task<ActionResult<FocusSessionDetailDto>> GetActive(CancellationToken ct)
    {
        var active = await focusService.GetActiveAsync(currentUser.GetRequiredUserId(), ct);
        return active is null ? NoContent() : Ok(active);
    }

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
    public async Task<ActionResult<FocusSession>> Complete(
        Guid sessionId,
        [FromBody(EmptyBodyBehavior = EmptyBodyBehavior.Allow)] CompleteFocusRequest? request = null,
        CancellationToken ct = default) =>
        Ok(await focusService.CompleteAsync(currentUser.GetRequiredUserId(), sessionId, request, ct));

    [HttpPost("{sessionId:guid}/discard")]
    public async Task<ActionResult<FocusSession>> Discard(Guid sessionId, CancellationToken ct) =>
        Ok(await focusService.DiscardAsync(currentUser.GetRequiredUserId(), sessionId, ct));
}
