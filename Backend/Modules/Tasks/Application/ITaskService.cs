namespace Backend.Modules.Tasks.Application;

public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> ListAsync(Guid ownerId, string? status, DateOnly? dueDate, CancellationToken ct);
    Task<TaskDto> CreateAsync(Guid ownerId, CreateTaskRequest request, CancellationToken ct);
    Task<TaskDto> CompleteAsync(Guid ownerId, Guid taskId, int? expectedVersion, CancellationToken ct);
}
