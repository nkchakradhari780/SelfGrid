using Backend.BuildingBlocks.Security;
using Backend.Modules.Tasks.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Tasks.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/tasks")]
public sealed class TasksController(ITaskService taskService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<TaskDto>>> List(
        [FromQuery] string? status,
        [FromQuery] DateOnly? dueDate,
        CancellationToken ct) =>
        Ok(await taskService.ListAsync(currentUser.GetRequiredUserId(), status, dueDate, ct));

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskRequest request, CancellationToken ct)
    {
        var created = await taskService.CreateAsync(currentUser.GetRequiredUserId(), request, ct);
        return CreatedAtAction(nameof(List), new { id = created.Id }, created);
    }

    [HttpPost("{taskId:guid}/complete")]
    public async Task<ActionResult<TaskDto>> Complete(Guid taskId, [FromQuery] int? expectedVersion, CancellationToken ct) =>
        Ok(await taskService.CompleteAsync(currentUser.GetRequiredUserId(), taskId, expectedVersion, ct));
}
