using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Goals.Domain;
using Backend.Modules.Habits.Application;
using Backend.Modules.Tasks.Application;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Goals.Application;

public sealed record CreateGoalRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(2000)] string? Description,
    [MaxLength(64)] string LifeArea = "productivity",
    [MaxLength(32)] string Horizon = "annual",
    DateOnly? TargetDate = null,
    Guid? ParentGoalId = null);

public sealed record CreateMilestoneRequest(
    [Required, MaxLength(160)] string Title,
    DateOnly? DueDate = null);

public sealed record GoalDto(
    Guid Id, Guid? ParentGoalId, string Title, string? Description, string LifeArea, string Horizon,
    string Status, DateOnly? TargetDate, decimal ProgressPercent, int Version);

public sealed record MilestoneDto(
    Guid Id, Guid GoalId, string Title, DateOnly? DueDate, bool IsCompleted, DateTimeOffset? CompletedAtUtc);

public sealed class GoalService(AppDbContext db) : IGoalService
{
    public async Task<IReadOnlyList<GoalDto>> ListAsync(Guid ownerId, string? status, CancellationToken ct)
    {
        var query = db.Goals.Where(g => g.OwnerId == ownerId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(g => g.Status == status);

        return await query
            .OrderByDescending(g => g.CreatedAtUtc)
            .Select(g => new GoalDto(g.Id, g.ParentGoalId, g.Title, g.Description, g.LifeArea, g.Horizon, g.Status, g.TargetDate, g.ProgressPercent, g.Version))
            .ToListAsync(ct);
    }

    public async Task<GoalDetailDto> GetByIdAsync(Guid ownerId, Guid goalId, CancellationToken ct)
    {
        var g = await db.Goals.FirstOrDefaultAsync(x => x.Id == goalId && x.OwnerId == ownerId, ct)
                ?? throw new KeyNotFoundException("Goal not found.");

        var milestones = await db.GoalMilestones
            .Where(m => m.OwnerId == ownerId && m.GoalId == goalId)
            .OrderBy(m => m.CreatedAtUtc)
            .Select(m => new MilestoneDto(m.Id, m.GoalId, m.Title, m.DueDate, m.IsCompleted, m.CompletedAtUtc))
            .ToListAsync(ct);

        var subGoals = await db.Goals
            .Where(x => x.OwnerId == ownerId && x.ParentGoalId == goalId)
            .OrderByDescending(x => x.CreatedAtUtc)
            .Select(x => new GoalDto(x.Id, x.ParentGoalId, x.Title, x.Description, x.LifeArea, x.Horizon, x.Status, x.TargetDate, x.ProgressPercent, x.Version))
            .ToListAsync(ct);

        var linkedTasks = await db.Tasks
            .Where(t => t.OwnerId == ownerId && t.GoalId == goalId && t.Status != "archived")
            .OrderBy(t => t.Status == "completed")
            .ThenBy(t => t.DueDate)
            .Select(t => new TaskDto(
                t.Id, t.GoalId, t.ProjectId, t.Title, t.Description, t.LifeArea,
                t.Priority, t.Status, t.DueDate, t.EstimatedMinutes, t.IsRecurring, t.RecurrenceRule, t.CompletedAtUtc, t.Version))
            .ToListAsync(ct);

        var today = DateOnly.FromDateTime(DateTime.UtcNow);
        var activeHabits = await db.Habits
            .Where(h => h.OwnerId == ownerId && h.GoalId == goalId && !h.IsPaused)
            .OrderBy(h => h.Name)
            .ToListAsync(ct);

        var habitIds = activeHabits.Select(h => h.Id).ToList();
        var logs = await db.HabitLogs
            .Where(l => l.OwnerId == ownerId && habitIds.Contains(l.HabitId) && l.LocalDate == today)
            .ToDictionaryAsync(l => l.HabitId, ct);

        var linkedHabits = activeHabits.Select(h =>
        {
            logs.TryGetValue(h.Id, out var log);
            var val = log?.Value ?? 0m;
            var isRest = log?.IsRestDay ?? false;
            var status = isRest ? "rest" : log is null || val <= 0 ? "pending" : val >= h.TargetValue ? "completed" : "partial";
            return new HabitTodayDto(h.Id, h.GoalId, h.Name, h.LifeArea, h.MetricKind, h.TargetValue, h.Unit, h.CurrentStreak, h.LongestStreak, val, isRest, status);
        }).ToList();

        return new GoalDetailDto(MapGoal(g), milestones, subGoals, linkedTasks, linkedHabits);
    }

    public async Task<GoalDto> CreateAsync(Guid ownerId, CreateGoalRequest request, CancellationToken ct)
    {
        if (request.ParentGoalId.HasValue)
        {
            var parentExists = await db.Goals.AnyAsync(g => g.Id == request.ParentGoalId.Value && g.OwnerId == ownerId, ct);
            if (!parentExists) throw new KeyNotFoundException("Parent goal not found.");
        }

        var goal = new Goal
        {
            OwnerId = ownerId,
            ParentGoalId = request.ParentGoalId,
            Title = request.Title.Trim(),
            Description = request.Description?.Trim(),
            LifeArea = request.LifeArea.Trim(),
            Horizon = request.Horizon.Trim(),
            TargetDate = request.TargetDate
        };

        db.Goals.Add(goal);
        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Goals.GoalCreated",
            Payload = JsonSerializer.Serialize(new { goal.Id, goal.OwnerId, goal.Title })
        });
        await db.SaveChangesAsync(ct);

        return MapGoal(goal);
    }

    public async Task<GoalDto> UpdateStatusAsync(Guid ownerId, Guid goalId, string status, CancellationToken ct)
    {
        var normalized = status.Trim().ToLowerInvariant();
        if (normalized is not ("active" or "paused" or "completed" or "archived"))
            throw new DomainException("Status must be 'active', 'paused', 'completed', or 'archived'.");

        var goal = await db.Goals.FirstOrDefaultAsync(g => g.Id == goalId && g.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Goal not found.");

        goal.Status = normalized;
        goal.UpdatedAtUtc = DateTimeOffset.UtcNow;
        goal.Version++;
        await db.SaveChangesAsync(ct);

        return MapGoal(goal);
    }

    public async Task<MilestoneDto> AddMilestoneAsync(Guid ownerId, Guid goalId, CreateMilestoneRequest request, CancellationToken ct)
    {
        var goal = await db.Goals.FirstOrDefaultAsync(g => g.Id == goalId && g.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Goal not found.");

        var milestone = new GoalMilestone
        {
            OwnerId = ownerId,
            GoalId = goal.Id,
            Title = request.Title.Trim(),
            DueDate = request.DueDate,
            IsCompleted = false
        };
        db.GoalMilestones.Add(milestone);
        await db.SaveChangesAsync(ct);

        await RecalculateProgressAsync(ownerId, goal, ct);
        return new MilestoneDto(milestone.Id, milestone.GoalId, milestone.Title, milestone.DueDate, milestone.IsCompleted, milestone.CompletedAtUtc);
    }

    public async Task<GoalDto> CompleteMilestoneAsync(Guid ownerId, Guid goalId, Guid milestoneId, CancellationToken ct) =>
        await SetMilestoneStateAsync(ownerId, goalId, milestoneId, complete: true, ct);

    public async Task<GoalDto> ToggleMilestoneAsync(Guid ownerId, Guid goalId, Guid milestoneId, CancellationToken ct)
    {
        var milestone = await db.GoalMilestones.FirstOrDefaultAsync(m => m.Id == milestoneId && m.GoalId == goalId && m.OwnerId == ownerId, ct)
                        ?? throw new KeyNotFoundException("Milestone not found.");
        return await SetMilestoneStateAsync(ownerId, goalId, milestoneId, !milestone.IsCompleted, ct);
    }

    private async Task<GoalDto> SetMilestoneStateAsync(Guid ownerId, Guid goalId, Guid milestoneId, bool complete, CancellationToken ct)
    {
        var goal = await db.Goals.FirstOrDefaultAsync(g => g.Id == goalId && g.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Goal not found.");

        var milestone = await db.GoalMilestones.FirstOrDefaultAsync(m => m.Id == milestoneId && m.GoalId == goalId && m.OwnerId == ownerId, ct)
                        ?? throw new KeyNotFoundException("Milestone not found.");

        if (milestone.IsCompleted != complete)
        {
            var now = DateTimeOffset.UtcNow;
            milestone.IsCompleted = complete;
            milestone.CompletedAtUtc = complete ? now : null;
            milestone.UpdatedAtUtc = now;
            milestone.Version++;

            // Save milestone change BEFORE counting in DB so progress calculation sees the updated state.
            await db.SaveChangesAsync(ct);
            await RecalculateProgressAsync(ownerId, goal, ct);

            if (complete)
            {
                db.OutboxMessages.Add(new OutboxMessage
                {
                    EventType = "Goals.MilestoneCompleted",
                    Payload = JsonSerializer.Serialize(new { goal.Id, MilestoneId = milestone.Id, goal.ProgressPercent })
                });
                await db.SaveChangesAsync(ct);
            }
        }

        return MapGoal(goal);
    }

    private async Task RecalculateProgressAsync(Guid ownerId, Goal goal, CancellationToken ct)
    {
        var total = await db.GoalMilestones.CountAsync(m => m.GoalId == goal.Id && m.OwnerId == ownerId, ct);
        var completed = await db.GoalMilestones.CountAsync(m => m.GoalId == goal.Id && m.OwnerId == ownerId && m.IsCompleted, ct);
        goal.ProgressPercent = total > 0 ? Math.Round((decimal)completed / total * 100m, 2) : 0m;
        goal.UpdatedAtUtc = DateTimeOffset.UtcNow;
        goal.Version++;
        await db.SaveChangesAsync(ct);
    }

    private static GoalDto MapGoal(Goal g) =>
        new(g.Id, g.ParentGoalId, g.Title, g.Description, g.LifeArea, g.Horizon, g.Status, g.TargetDate, g.ProgressPercent, g.Version);
}
