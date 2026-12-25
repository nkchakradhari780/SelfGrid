using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Gamification.Application;
using Backend.Modules.Tasks.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Tasks.Application;

public sealed class TaskService(
    AppDbContext db,
    IActivityService activityService,
    IGamificationService gamificationService) : ITaskService
{
    public async Task<IReadOnlyList<TaskDto>> ListAsync(Guid ownerId, string? status, DateOnly? dueDate, CancellationToken ct)
    {
        var query = db.Tasks.Where(t => t.OwnerId == ownerId && t.Status != "archived");
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(t => t.Status == status);
        if (dueDate.HasValue) query = query.Where(t => t.DueDate == dueDate.Value);

        return await query
            .OrderBy(t => t.Status == "completed")
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAtUtc)
            .Select(t => new TaskDto(
                t.Id, t.GoalId, t.ProjectId, t.Title, t.Description, t.LifeArea,
                t.Priority, t.Status, t.DueDate, t.EstimatedMinutes, t.IsRecurring, t.RecurrenceRule, t.CompletedAtUtc, t.Version))
            .ToListAsync(ct);
    }

    public async Task<TaskDetailDto> GetByIdAsync(Guid ownerId, Guid taskId, CancellationToken ct)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Task not found.");

        var checklist = await db.TaskChecklistItems
            .Where(c => c.OwnerId == ownerId && c.TaskId == taskId)
            .OrderBy(c => c.OrderIndex)
            .Select(c => new ChecklistItemDto(c.Id, c.Text, c.IsDone, c.OrderIndex))
            .ToListAsync(ct);

        return new TaskDetailDto(Map(task), checklist);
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
            Priority = request.Priority.Trim().ToLowerInvariant(),
            DueDate = request.DueDate,
            EstimatedMinutes = request.EstimatedMinutes,
            IsRecurring = request.IsRecurring && !string.IsNullOrWhiteSpace(request.RecurrenceRule),
            RecurrenceRule = request.IsRecurring ? request.RecurrenceRule?.Trim().ToLowerInvariant() : null
        };
        db.Tasks.Add(task);
        await db.SaveChangesAsync(ct);

        return Map(task);
    }

    public async Task<TaskDto> UpdateAsync(Guid ownerId, Guid taskId, UpdateTaskRequest request, CancellationToken ct)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Task not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != task.Version)
            throw new ConcurrencyException("Task version mismatch.");

        if (request.Title is not null) task.Title = request.Title.Trim();
        if (request.Description is not null) task.Description = request.Description.Trim();
        if (request.LifeArea is not null) task.LifeArea = request.LifeArea.Trim();
        if (request.Priority is not null) task.Priority = request.Priority.Trim().ToLowerInvariant();
        if (request.ClearDueDate) task.DueDate = null;
        else if (request.DueDate.HasValue) task.DueDate = request.DueDate;
        if (request.EstimatedMinutes.HasValue) task.EstimatedMinutes = request.EstimatedMinutes;
        if (request.GoalId.HasValue) task.GoalId = request.GoalId;
        if (request.ProjectId.HasValue) task.ProjectId = request.ProjectId;

        task.UpdatedAtUtc = DateTimeOffset.UtcNow;
        task.Version++;
        await db.SaveChangesAsync(ct);
        return Map(task);
    }

    public async Task<TaskDto> CompleteAsync(Guid ownerId, Guid taskId, int? expectedVersion, CancellationToken ct)
    {
        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Task not found.");

        if (expectedVersion.HasValue && expectedVersion.Value != task.Version)
            throw new ConcurrencyException("Task version mismatch.");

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
            DurationSeconds: null,
            Status: "completed",
            Links: links), ct);

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Tasks.TaskCompleted",
            Payload = JsonSerializer.Serialize(new { task.Id, task.OwnerId, task.CompletedAtUtc })
        });

        await gamificationService.AwardXpAsync(
            ownerId, "tasks", task.Id, $"task:{task.Id}", 25, $"Completed task: {task.Title}", ct);

        if (task.IsRecurring && !string.IsNullOrWhiteSpace(task.RecurrenceRule))
        {
            var baseDate = task.DueDate ?? DateOnly.FromDateTime(now.UtcDateTime);
            var nextDue = NextOccurrenceDate(baseDate, task.RecurrenceRule);
            var alreadyExists = await db.Tasks.AnyAsync(
                t => t.OwnerId == ownerId && t.Title == task.Title && t.DueDate == nextDue && t.Status != "archived", ct);
            if (!alreadyExists)
            {
                db.Tasks.Add(new TaskItem
                {
                    OwnerId = ownerId,
                    GoalId = task.GoalId,
                    ProjectId = task.ProjectId,
                    Title = task.Title,
                    Description = task.Description,
                    LifeArea = task.LifeArea,
                    Priority = task.Priority,
                    DueDate = nextDue,
                    EstimatedMinutes = task.EstimatedMinutes,
                    IsRecurring = true,
                    RecurrenceRule = task.RecurrenceRule
                });
            }
        }

        await db.SaveChangesAsync(ct);
        return Map(task);
    }

    public async Task<TaskDto> ReopenAsync(Guid ownerId, Guid taskId, int? expectedVersion, CancellationToken ct) =>
        await UpdateStatusAsync(ownerId, taskId, "todo", expectedVersion, ct);

    public async Task<TaskDto> UpdateStatusAsync(
        Guid ownerId, Guid taskId, string status, int? expectedVersion, CancellationToken ct)
    {
        var normalized = status.Trim().ToLowerInvariant();
        if (normalized is not ("todo" or "in_progress" or "completed"))
            throw new DomainException("Status must be 'todo', 'in_progress', or 'completed'.");

        if (normalized == "completed")
            return await CompleteAsync(ownerId, taskId, expectedVersion, ct);

        var task = await db.Tasks.FirstOrDefaultAsync(t => t.Id == taskId && t.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Task not found.");

        if (expectedVersion.HasValue && expectedVersion.Value != task.Version)
            throw new ConcurrencyException("Task version mismatch.");

        var wasCompleted = task.Status == "completed";
        var now = DateTimeOffset.UtcNow;
        task.Status = normalized;
        task.CompletedAtUtc = null;
        task.UpdatedAtUtc = now;
        task.Version++;

        if (wasCompleted)
        {
            await gamificationService.ReverseXpAsync(
                ownerId, "tasks", task.Id, $"task:{task.Id}", $"Reopened task: {task.Title}", ct);

            var tz = await db.UserProfiles
                .Where(p => p.UserId == ownerId)
                .Select(p => p.TimezoneId)
                .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

            await activityService.UpsertAsync(new UpsertActivityCommand(
                OwnerId: ownerId,
                SourceModule: "tasks",
                SourceType: "task_completion",
                SourceId: task.Id,
                OccurrenceId: null,
                SourceVersion: task.Version,
                ActivityKind: "task_reopened",
                LifeArea: task.LifeArea,
                Title: task.Title,
                OccurredAtUtc: now,
                TimezoneId: tz,
                DurationSeconds: null,
                Status: normalized), ct);
        }

        await db.SaveChangesAsync(ct);
        return Map(task);
    }

    public async Task<ChecklistItemDto> AddChecklistItemAsync(
        Guid ownerId, Guid taskId, AddChecklistItemRequest request, CancellationToken ct)
    {
        var owns = await db.Tasks.AnyAsync(t => t.Id == taskId && t.OwnerId == ownerId, ct);
        if (!owns) throw new KeyNotFoundException("Task not found.");

        var maxOrder = await db.TaskChecklistItems
            .Where(c => c.OwnerId == ownerId && c.TaskId == taskId)
            .Select(c => (int?)c.OrderIndex)
            .MaxAsync(ct) ?? 0;

        var item = new TaskChecklistItem
        {
            OwnerId = ownerId,
            TaskId = taskId,
            Text = request.Text.Trim(),
            OrderIndex = maxOrder + 1
        };
        db.TaskChecklistItems.Add(item);
        await db.SaveChangesAsync(ct);
        return new ChecklistItemDto(item.Id, item.Text, item.IsDone, item.OrderIndex);
    }

    public async Task<ChecklistItemDto> ToggleChecklistItemAsync(
        Guid ownerId, Guid taskId, Guid itemId, CancellationToken ct)
    {
        var item = await db.TaskChecklistItems.FirstOrDefaultAsync(
            c => c.Id == itemId && c.TaskId == taskId && c.OwnerId == ownerId, ct)
            ?? throw new KeyNotFoundException("Checklist item not found.");

        item.IsDone = !item.IsDone;
        await db.SaveChangesAsync(ct);
        return new ChecklistItemDto(item.Id, item.Text, item.IsDone, item.OrderIndex);
    }

    private static DateOnly NextOccurrenceDate(DateOnly current, string rule) => rule switch
    {
        "weekly" => current.AddDays(7),
        "weekdays" => current.DayOfWeek switch
        {
            DayOfWeek.Friday => current.AddDays(3),
            DayOfWeek.Saturday => current.AddDays(2),
            _ => current.AddDays(1)
        },
        _ => current.AddDays(1)
    };

    private static TaskDto Map(TaskItem t) => new(
        t.Id, t.GoalId, t.ProjectId, t.Title, t.Description, t.LifeArea,
        t.Priority, t.Status, t.DueDate, t.EstimatedMinutes, t.IsRecurring, t.RecurrenceRule, t.CompletedAtUtc, t.Version);
}
