using Backend.BuildingBlocks.Security;
using Backend.Modules.Focus.Application;
using Backend.Modules.Focus.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Focus.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/time")]
public sealed class TimeManagementController(ITimeManagementService timeService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("categories")]
    public async Task<ActionResult<IReadOnlyList<TimeCategory>>> ListCategories(
        [FromQuery] bool includeArchived = false, CancellationToken ct = default) =>
        Ok(await timeService.ListCategoriesAsync(currentUser.GetRequiredUserId(), includeArchived, ct));

    [HttpPost("categories")]
    public async Task<ActionResult<TimeCategory>> CreateCategory(
        [FromBody] CreateTimeCategoryRequest request, CancellationToken ct) =>
        Ok(await timeService.CreateCategoryAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPatch("categories/{categoryId:guid}")]
    public async Task<ActionResult<TimeCategory>> UpdateCategory(
        Guid categoryId, [FromBody] UpdateTimeCategoryRequest request, CancellationToken ct) =>
        Ok(await timeService.UpdateCategoryAsync(currentUser.GetRequiredUserId(), categoryId, request, ct));

    [HttpGet("budgets")]
    public async Task<ActionResult<TimeBudgetsResponseDto>> ListBudgets(
        [FromQuery] string periodType = "daily",
        [FromQuery] DateOnly? anchorDate = null,
        CancellationToken ct = default) =>
        Ok(await timeService.ListBudgetsAsync(currentUser.GetRequiredUserId(), periodType, anchorDate, ct));

    [HttpPost("budgets")]
    public async Task<ActionResult<TimeBudgetVersion>> UpsertBudget(
        [FromBody] UpsertTimeBudgetRequest request, CancellationToken ct) =>
        Ok(await timeService.UpsertBudgetAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpGet("logs")]
    public async Task<ActionResult<IReadOnlyList<TimeLog>>> ListLogs(
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery] Guid? categoryId = null,
        [FromQuery] string? precisionMode = null,
        [FromQuery] int limit = 50,
        [FromQuery] int offset = 0,
        CancellationToken ct = default) =>
        Ok(await timeService.ListLogsAsync(
            currentUser.GetRequiredUserId(), from, to, categoryId, precisionMode, limit, offset, ct));

    [HttpPost("logs")]
    public async Task<ActionResult<TimeLogResultDto>> CreateLog(
        [FromBody] CreateTimeLogRequest request, CancellationToken ct) =>
        Ok(await timeService.CreateLogAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPatch("logs/{logId:guid}")]
    public async Task<ActionResult<TimeLogResultDto>> UpdateLog(
        Guid logId, [FromBody] UpdateTimeLogRequest request, CancellationToken ct) =>
        Ok(await timeService.UpdateLogAsync(currentUser.GetRequiredUserId(), logId, request, ct));

    [HttpDelete("logs/{logId:guid}")]
    public async Task<IActionResult> DeleteLog(
        Guid logId, [FromQuery] int? expectedVersion = null, CancellationToken ct = default)
    {
        await timeService.DeleteLogAsync(currentUser.GetRequiredUserId(), logId, expectedVersion, ct);
        return NoContent();
    }

    [HttpPost("logs/{logId:guid}/resolve-overlap")]
    public async Task<ActionResult<TimeLogResultDto>> ResolveOverlap(
        Guid logId, [FromBody] ResolveTimeLogOverlapRequest request, CancellationToken ct) =>
        Ok(await timeService.ResolveOverlapAsync(currentUser.GetRequiredUserId(), logId, request, ct));

    [HttpGet("distractions")]
    public async Task<ActionResult<IReadOnlyList<DistractionLog>>> ListDistractions(
        [FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null, CancellationToken ct = default) =>
        Ok(await timeService.ListDistractionsAsync(currentUser.GetRequiredUserId(), from, to, ct));

    [HttpPost("distractions")]
    public async Task<ActionResult<DistractionLog>> LogDistraction(
        [FromBody] LogDistractionRequest request, CancellationToken ct) =>
        Ok(await timeService.LogDistractionAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpGet("screen-time")]
    public async Task<ActionResult<IReadOnlyList<ScreenTimeLog>>> ListScreenTime(
        [FromQuery] DateOnly? from = null, [FromQuery] DateOnly? to = null, CancellationToken ct = default) =>
        Ok(await timeService.ListScreenTimeAsync(currentUser.GetRequiredUserId(), from, to, ct));

    [HttpPost("screen-time")]
    public async Task<ActionResult<ScreenTimeLog>> LogScreenTime(
        [FromBody] LogScreenTimeRequest request, CancellationToken ct) =>
        Ok(await timeService.LogScreenTimeAsync(currentUser.GetRequiredUserId(), request, ct));
}
