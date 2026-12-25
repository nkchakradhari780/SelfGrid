using System.ComponentModel.DataAnnotations;

namespace Backend.Modules.Tasks.Application;

public sealed record CreateTaskRequest(
    [Required, MaxLength(200)] string Title,
    [MaxLength(2000)] string? Description,
    Guid? GoalId,
    Guid? ProjectId,
    [MaxLength(64)] string LifeArea = "productivity",
    [MaxLength(16)] string Priority = "medium",
    DateOnly? DueDate = null,
    [Range(1, 1440)] int? EstimatedMinutes = null,
    bool IsRecurring = false,
    [MaxLength(16)] string? RecurrenceRule = null);

public sealed record UpdateTaskRequest(
    [MaxLength(200)] string? Title,
    [MaxLength(2000)] string? Description,
    Guid? GoalId,
    Guid? ProjectId,
    [MaxLength(64)] string? LifeArea,
    [MaxLength(16)] string? Priority,
    DateOnly? DueDate,
    [Range(1, 1440)] int? EstimatedMinutes,
    bool ClearDueDate = false,
    int? ExpectedVersion = null);

public sealed record AddChecklistItemRequest([Required, MaxLength(200)] string Text);

public sealed record ChecklistItemDto(Guid Id, string Text, bool IsDone, int OrderIndex);

public sealed record TaskDto(
    Guid Id, Guid? GoalId, Guid? ProjectId, string Title, string? Description,
    string LifeArea, string Priority, string Status, DateOnly? DueDate,
    int? EstimatedMinutes, bool IsRecurring, string? RecurrenceRule, DateTimeOffset? CompletedAtUtc, int Version);

public sealed record TaskDetailDto(
    TaskDto Task,
    IReadOnlyList<ChecklistItemDto> Checklist);

public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> ListAsync(Guid ownerId, string? status, DateOnly? dueDate, CancellationToken ct);
    Task<TaskDetailDto> GetByIdAsync(Guid ownerId, Guid taskId, CancellationToken ct);
    Task<TaskDto> CreateAsync(Guid ownerId, CreateTaskRequest request, CancellationToken ct);
    Task<TaskDto> UpdateAsync(Guid ownerId, Guid taskId, UpdateTaskRequest request, CancellationToken ct);
    Task<TaskDto> CompleteAsync(Guid ownerId, Guid taskId, int? expectedVersion, CancellationToken ct);
    Task<TaskDto> ReopenAsync(Guid ownerId, Guid taskId, int? expectedVersion, CancellationToken ct);
    Task<TaskDto> UpdateStatusAsync(Guid ownerId, Guid taskId, string status, int? expectedVersion, CancellationToken ct);
    Task<ChecklistItemDto> AddChecklistItemAsync(Guid ownerId, Guid taskId, AddChecklistItemRequest request, CancellationToken ct);
    Task<ChecklistItemDto> ToggleChecklistItemAsync(Guid ownerId, Guid taskId, Guid itemId, CancellationToken ct);
}
