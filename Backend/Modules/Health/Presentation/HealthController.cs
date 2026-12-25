using Backend.BuildingBlocks.Security;
using Backend.Modules.Health.Application;
using Backend.Modules.Health.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Health.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/health")]
public sealed class HealthController(IHealthService healthService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("summary")]
    public async Task<ActionResult<HealthSummaryDto>> GetSummary(
        [FromQuery] DateOnly? date = null,
        CancellationToken ct = default) =>
        Ok(await healthService.GetSummaryAsync(
            currentUser.GetRequiredUserId(),
            date ?? DateOnly.FromDateTime(DateTime.UtcNow),
            ct));

    [HttpPost("workouts")]
    public async Task<ActionResult<WorkoutLog>> LogWorkout([FromBody] LogWorkoutRequest request, CancellationToken ct) =>
        Ok(await healthService.LogWorkoutAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("sleep")]
    public async Task<ActionResult<SleepLog>> LogSleep([FromBody] LogSleepRequest request, CancellationToken ct) =>
        Ok(await healthService.LogSleepAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("meals")]
    public async Task<ActionResult<MealLog>> LogMeal([FromBody] LogMealRequest request, CancellationToken ct) =>
        Ok(await healthService.LogMealAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("water")]
    public async Task<ActionResult<WaterLog>> LogWater([FromBody] LogWaterRequest request, CancellationToken ct) =>
        Ok(await healthService.LogWaterAsync(currentUser.GetRequiredUserId(), request, ct));
}
