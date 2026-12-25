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

    [HttpGet("{taskId:guid}")]
    public async Task<ActionResult<TaskDetailDto>> GetById(Guid taskId, CancellationToken ct) =>
        Ok(await taskService.GetByIdAsync(currentUser.GetRequiredUserId(), taskId, ct));

    [HttpPost]
    public async Task<ActionResult<TaskDto>> Create([FromBody] CreateTaskRequest request, CancellationToken ct)
    {
        var created = await taskService.CreateAsync(currentUser.GetRequiredUserId(), request, ct);
        return CreatedAtAction(nameof(GetById), new { taskId = created.Id }, created);
    }

    [HttpPatch("{taskId:guid}")]
    public async Task<ActionResult<TaskDto>> Update(
        Guid taskId, [FromBody] UpdateTaskRequest request, CancellationToken ct) =>
        Ok(await taskService.UpdateAsync(currentUser.GetRequiredUserId(), taskId, request, ct));

    [HttpPost("{taskId:guid}/complete")]
    public async Task<ActionResult<TaskDto>> Complete(Guid taskId, [FromQuery] int? expectedVersion, CancellationToken ct) =>
        Ok(await taskService.CompleteAsync(currentUser.GetRequiredUserId(), taskId, expectedVersion, ct));

    [HttpPost("{taskId:guid}/reopen")]
    public async Task<ActionResult<TaskDto>> Reopen(Guid taskId, [FromQuery] int? expectedVersion, CancellationToken ct) =>
        Ok(await taskService.ReopenAsync(currentUser.GetRequiredUserId(), taskId, expectedVersion, ct));

    [HttpPatch("{taskId:guid}/status")]
    public async Task<ActionResult<TaskDto>> UpdateStatus(
        Guid taskId, [FromQuery] string status, [FromQuery] int? expectedVersion, CancellationToken ct) =>
        Ok(await taskService.UpdateStatusAsync(currentUser.GetRequiredUserId(), taskId, status, expectedVersion, ct));

    [HttpPost("{taskId:guid}/checklist")]
    public async Task<ActionResult<ChecklistItemDto>> AddChecklistItem(
        Guid taskId, [FromBody] AddChecklistItemRequest request, CancellationToken ct) =>
        Ok(await taskService.AddChecklistItemAsync(currentUser.GetRequiredUserId(), taskId, request, ct));

    [HttpPatch("{taskId:guid}/checklist/{itemId:guid}/toggle")]
    public async Task<ActionResult<ChecklistItemDto>> ToggleChecklistItem(
        Guid taskId, Guid itemId, CancellationToken ct) =>
        Ok(await taskService.ToggleChecklistItemAsync(currentUser.GetRequiredUserId(), taskId, itemId, ct));
}
