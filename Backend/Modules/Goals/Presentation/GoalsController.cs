using Backend.BuildingBlocks.Security;
using Backend.Modules.Goals.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Goals.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/goals")]
public sealed class GoalsController(IGoalService goalService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<GoalDto>>> List([FromQuery] string? status, CancellationToken ct) =>
        Ok(await goalService.ListAsync(currentUser.GetRequiredUserId(), status, ct));

    [HttpGet("{goalId:guid}")]
    public async Task<ActionResult<GoalDetailDto>> GetById(Guid goalId, CancellationToken ct) =>
        Ok(await goalService.GetByIdAsync(currentUser.GetRequiredUserId(), goalId, ct));

    [HttpPost]
    public async Task<ActionResult<GoalDto>> Create([FromBody] CreateGoalRequest request, CancellationToken ct)
    {
        var created = await goalService.CreateAsync(currentUser.GetRequiredUserId(), request, ct);
        return CreatedAtAction(nameof(List), new { id = created.Id }, created);
    }

    [HttpPatch("{goalId:guid}/status")]
    public async Task<ActionResult<GoalDto>> UpdateStatus(
        Guid goalId, [FromQuery] string status, CancellationToken ct) =>
        Ok(await goalService.UpdateStatusAsync(currentUser.GetRequiredUserId(), goalId, status, ct));

    [HttpPost("{goalId:guid}/milestones")]
    public async Task<ActionResult<MilestoneDto>> AddMilestone(Guid goalId, [FromBody] CreateMilestoneRequest request, CancellationToken ct)
    {
        var created = await goalService.AddMilestoneAsync(currentUser.GetRequiredUserId(), goalId, request, ct);
        return Ok(created);
    }

    [HttpPost("{goalId:guid}/milestones/{milestoneId:guid}/complete")]
    public async Task<ActionResult<GoalDto>> CompleteMilestone(Guid goalId, Guid milestoneId, CancellationToken ct) =>
        Ok(await goalService.CompleteMilestoneAsync(currentUser.GetRequiredUserId(), goalId, milestoneId, ct));

    [HttpPost("{goalId:guid}/milestones/{milestoneId:guid}/toggle")]
    public async Task<ActionResult<GoalDto>> ToggleMilestone(Guid goalId, Guid milestoneId, CancellationToken ct) =>
        Ok(await goalService.ToggleMilestoneAsync(currentUser.GetRequiredUserId(), goalId, milestoneId, ct));
}
