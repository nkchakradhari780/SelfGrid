using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Tasks.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Tasks.Application;

public sealed record CreateTaskRequest(
    [Required, MaxLength(200)] string Title,
    [MaxLength(2000)] string? Description,
    Guid? GoalId,
    Guid? ProjectId,
    [MaxLength(64)] string LifeArea = "productivity",
    [MaxLength(16)] string Priority = "medium",
    DateOnly? DueDate = null,
    [Range(1, 1440)] int? EstimatedMinutes = null);

public sealed record TaskDto(
    Guid Id, Guid? GoalId, Guid? ProjectId, string Title, string? Description,
    string LifeArea, string Priority, string Status, DateOnly? DueDate,
    int? EstimatedMinutes, DateTimeOffset? CompletedAtUtc, int Version);

public interface ITaskService
{
    Task<IReadOnlyList<TaskDto>> ListAsync(Guid ownerId, string? status, DateOnly? dueDate, CancellationToken ct);
    Task<TaskDto> CreateAsync(Guid ownerId, CreateTaskRequest request, CancellationToken ct);
    Task<TaskDto> CompleteAsync(Guid ownerId, Guid taskId, int? expectedVersion, CancellationToken ct);
}

public sealed class TaskService(AppDbContext db, IActivityService activityService) : ITaskService
{
    public async Task<IReadOnlyList<TaskDto>> ListAsync(Guid ownerId, string? status, DateOnly? dueDate, CancellationToken ct)
    {
        var query = db.Tasks.Where(t => t.OwnerId == ownerId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(t => t.Status == status);
        if (dueDate.HasValue) query = query.Where(t => t.DueDate == dueDate.Value);

        return await query
            .OrderByDescending(t => t.CreatedAtUtc)
            .Select(t => new TaskDto(
                t.Id, t.GoalId, t.ProjectId, t.Title, t.Description, t.LifeArea,
                t.Priority, t.Status, t.DueDate, t.EstimatedMinutes, t.CompletedAtUtc, t.Version))
            .ToListAsync(ct);
    }

    public async Task<TaskDto> CreateAsync(Guid ownerId, CreateTaskRequest request, CancellationToken ct)
    {
        var task = new TaskItem
        {
            OwnerId = ownerId,
            GoalId = request.GoalId,
            ProjectId = request.ProjectId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            LifeArea = request.LifeArea.Trim(),
            Priority = request.Priority.Trim(),
            DueDate = request.DueDate,
            EstimatedMinutes = request.EstimatedMinutes
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);

        return Map(task);
    }

    public async Task<TaskDto> CompleteAsync(Guid ownerId, Guid taskId, int? expectedVersion, CancellationToken ct)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Task not found.");

        if (expectedVersion.HasValue && expectedVersion.Value != task.Version)
            throw new ConcurrencyException("Task version mismatch.");

        // Idempotent: completing an already completed task does not emit duplicate events/activities.
        if (task.Status == "completed")
            return Map(task);

        var now = DateTimeOffset.UtcNow;
        task.Status = "completed";
        task.CompletedAtUtc = now;
        task.UpdatedAtUtc = now;
        task.Version++;

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        var links = new List<(string, Guid)>();
        if (task.GoalId.HasValue) links.Add(("goal", task.GoalId.Value));
        if (task.ProjectId.HasValue) links.Add(("project", task.ProjectId.Value));

        await activityService.UpsertAsync(new UpsertActivityCommand(
            OwnerId: ownerId,
            SourceModule: "tasks",
            SourceType: "task_completion",
            SourceId: task.Id,
            OccurrenceId: null,
            SourceVersion: task.Version,
            ActivityKind: "task_completed",
            LifeArea: task.LifeArea,
            Title: task.Title,
            OccurredAtUtc: now,
            TimezoneId: tz,
            DurationSeconds: null, // Task completion does not double-count session duration (INT-11)
            Status: "completed",
            Links: links), ct);

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Tasks.TaskCompleted",
            Payload = JsonSerializer.Serialize(new { task.Id, task.OwnerId, task.CompletedAtUtc })
        });

        await db.SaveChangesAsync(ct);
        return Map(task);
    }

    private static TaskDto Map(TaskItem t) => new(
        t.Id, t.GoalId, t.ProjectId, t.Title, t.Description, t.LifeArea,
        t.Priority, t.Status, t.DueDate, t.EstimatedMinutes, t.CompletedAtUtc, t.Version);
}
