using Backend.BuildingBlocks.Security;
using Backend.Modules.Planning.Application;
using Backend.Modules.Planning.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Planning.Presentation;

[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class PlanningController(IPlanningService planningService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("missions")]
    public async Task<ActionResult<IReadOnlyList<Mission>>> ListMissions(CancellationToken ct) =>
        Ok(await planningService.ListMissionsAsync(currentUser.GetRequiredUserId(), ct));

    [HttpPost("missions")]
    public async Task<ActionResult<Mission>> CreateMission([FromBody] CreateMissionRequest request, CancellationToken ct) =>
        Ok(await planningService.CreateMissionAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpGet("plans")]
    public async Task<ActionResult<IReadOnlyList<Plan>>> ListPlans(CancellationToken ct) =>
        Ok(await planningService.ListPlansAsync(currentUser.GetRequiredUserId(), ct));

    [HttpGet("plans/blocks")]
    public async Task<ActionResult<IReadOnlyList<ScheduleBlock>>> ListBlocks(
        [FromQuery] DateOnly date, CancellationToken ct) =>
        Ok(await planningService.ListBlocksAsync(currentUser.GetRequiredUserId(), date, ct));

    [HttpGet("plans/capacity")]
    public async Task<ActionResult<DailyCapacityDto>> GetCapacity(
        [FromQuery] DateOnly date, CancellationToken ct) =>
        Ok(await planningService.GetCapacityAsync(currentUser.GetRequiredUserId(), date, ct));

    [HttpPost("plans")]
    public async Task<ActionResult<Plan>> CreatePlan([FromBody] CreatePlanRequest request, CancellationToken ct) =>
        Ok(await planningService.CreatePlanAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("plans/{planId:guid}/blocks")]
    public async Task<ActionResult<ScheduleBlock>> AddBlock(Guid planId, [FromBody] AddScheduleBlockRequest request, CancellationToken ct) =>
        Ok(await planningService.AddScheduleBlockAsync(currentUser.GetRequiredUserId(), planId, request, ct));

    [HttpGet("targets")]
    public async Task<ActionResult<IReadOnlyList<TargetVersion>>> ListTargets(CancellationToken ct) =>
        Ok(await planningService.ListTargetsAsync(currentUser.GetRequiredUserId(), ct));

    [HttpPost("targets")]
    public async Task<ActionResult<TargetVersion>> CreateTarget([FromBody] CreateTargetRequest request, CancellationToken ct) =>
        Ok(await planningService.CreateTargetAsync(currentUser.GetRequiredUserId(), request, ct));
}
