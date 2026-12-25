using Backend.BuildingBlocks.Security;
using Backend.Modules.Habits.Application;
using Backend.Modules.Habits.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Habits.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/habits")]
public sealed class HabitsController(IHabitService habitService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Habit>>> List(CancellationToken ct) =>
        Ok(await habitService.ListAsync(currentUser.GetRequiredUserId(), ct));

    [HttpGet("today")]
    public async Task<ActionResult<IReadOnlyList<HabitTodayDto>>> GetToday(
        [FromQuery] DateOnly? date, CancellationToken ct) =>
        Ok(await habitService.GetTodayAsync(
            currentUser.GetRequiredUserId(),
            date ?? DateOnly.FromDateTime(DateTime.UtcNow),
            ct));

    [HttpGet("{habitId:guid}/history")]
    public async Task<ActionResult<IReadOnlyList<HabitLog>>> GetHistory(Guid habitId, CancellationToken ct) =>
        Ok(await habitService.GetHistoryAsync(currentUser.GetRequiredUserId(), habitId, ct));

    [HttpPost]
    public async Task<ActionResult<Habit>> Create([FromBody] CreateHabitRequest request, CancellationToken ct) =>
        Ok(await habitService.CreateAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("{habitId:guid}/logs")]
    public async Task<ActionResult<HabitLog>> Log(Guid habitId, [FromBody] LogHabitRequest request, CancellationToken ct) =>
        Ok(await habitService.LogAsync(currentUser.GetRequiredUserId(), habitId, request, ct));

    [HttpDelete("{habitId:guid}/logs")]
    public async Task<IActionResult> UndoLog(Guid habitId, [FromQuery] DateOnly date, CancellationToken ct)
    {
        await habitService.UndoLogAsync(currentUser.GetRequiredUserId(), habitId, date, ct);
        return NoContent();
    }
}
