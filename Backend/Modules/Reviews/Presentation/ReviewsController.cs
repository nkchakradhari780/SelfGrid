using Backend.BuildingBlocks.Security;
using Backend.Modules.Reviews.Application;
using Backend.Modules.Reviews.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Reviews.Presentation;

[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class ReviewsController(IReviewService reviewService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("reviews")]
    public async Task<ActionResult<IReadOnlyList<PeriodReview>>> List(
        [FromQuery] string? periodType, [FromQuery] string? status, CancellationToken ct) =>
        Ok(await reviewService.ListAsync(currentUser.GetRequiredUserId(), periodType, status, ct));

    [HttpPost("reviews")]
    public async Task<ActionResult<PeriodReview>> CreateDraft([FromBody] CreateReviewRequest request, CancellationToken ct) =>
        Ok(await reviewService.CreateDraftAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPatch("reviews/{reviewId:guid}")]
    public async Task<ActionResult<PeriodReview>> UpdateDraft(
        Guid reviewId, [FromBody] UpdateReviewRequest request, CancellationToken ct) =>
        Ok(await reviewService.UpdateDraftAsync(currentUser.GetRequiredUserId(), reviewId, request, ct));

    [HttpPost("reviews/{reviewId:guid}/finalize")]
    public async Task<ActionResult<PeriodReview>> Finalize(Guid reviewId, CancellationToken ct) =>
        Ok(await reviewService.FinalizeAsync(currentUser.GetRequiredUserId(), reviewId, ct));

    [HttpPost("reviews/{reviewId:guid}/revise")]
    public async Task<ActionResult<PeriodReview>> Revise(Guid reviewId, CancellationToken ct) =>
        Ok(await reviewService.ReviseAsync(currentUser.GetRequiredUserId(), reviewId, ct));

    [HttpGet("improvement-actions")]
    public async Task<ActionResult<IReadOnlyList<ImprovementAction>>> ListActions(
        [FromQuery] Guid? reviewId = null,
        [FromQuery] string? status = null,
        CancellationToken ct = default) =>
        Ok(await reviewService.ListActionsAsync(currentUser.GetRequiredUserId(), reviewId, status, ct));

    [HttpPost("improvement-actions")]
    public async Task<ActionResult<ImprovementAction>> CreateAction(
        [FromBody] CreateImprovementActionRequest request, CancellationToken ct) =>
        Ok(await reviewService.CreateActionAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPatch("improvement-actions/{actionId:guid}")]
    public async Task<ActionResult<ImprovementAction>> UpdateAction(
        Guid actionId, [FromBody] UpdateImprovementActionRequest request, CancellationToken ct) =>
        Ok(await reviewService.UpdateActionAsync(currentUser.GetRequiredUserId(), actionId, request, ct));
}
