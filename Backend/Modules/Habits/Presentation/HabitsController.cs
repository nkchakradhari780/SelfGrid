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

    [HttpPost]
    public async Task<ActionResult<Habit>> Create([FromBody] CreateHabitRequest request, CancellationToken ct) =>
        Ok(await habitService.CreateAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("{habitId:guid}/logs")]
    public async Task<ActionResult<HabitLog>> Log(Guid habitId, [FromBody] LogHabitRequest request, CancellationToken ct) =>
        Ok(await habitService.LogAsync(currentUser.GetRequiredUserId(), habitId, request, ct));
}
