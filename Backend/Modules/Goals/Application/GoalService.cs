using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Goals.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Goals.Application;

public sealed record CreateGoalRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(2000)] string? Description,
    [MaxLength(64)] string LifeArea = "productivity",
    [MaxLength(32)] string Horizon = "annual",
    DateOnly? TargetDate = null);

public sealed record CreateMilestoneRequest(
    [Required, MaxLength(160)] string Title,
    DateOnly? DueDate = null);

public sealed record GoalDto(
    Guid Id, string Title, string? Description, string LifeArea, string Horizon,
    string Status, DateOnly? TargetDate, decimal ProgressPercent, int Version);

public sealed record MilestoneDto(
    Guid Id, Guid GoalId, string Title, DateOnly? DueDate, bool IsCompleted, DateTimeOffset? CompletedAtUtc);

public interface IGoalService
{
    Task<IReadOnlyList<GoalDto>> ListAsync(Guid ownerId, string? status, CancellationToken ct);
    Task<GoalDto> CreateAsync(Guid ownerId, CreateGoalRequest request, CancellationToken ct);
    Task<MilestoneDto> AddMilestoneAsync(Guid ownerId, Guid goalId, CreateMilestoneRequest request, CancellationToken ct);
    Task<GoalDto> CompleteMilestoneAsync(Guid ownerId, Guid goalId, Guid milestoneId, CancellationToken ct);
}

public sealed class GoalService(AppDbContext db) : IGoalService
{
    public async Task<IReadOnlyList<GoalDto>> ListAsync(Guid ownerId, string? status, CancellationToken ct)
    {
        var query = db.Goals.Where(g => g.OwnerId == ownerId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(g => g.Status == status);

        return await query
            .OrderByDescending(g => g.CreatedAtUtc)
            .Select(g => new GoalDto(g.Id, g.Title, g.Description, g.LifeArea, g.Horizon, g.Status, g.TargetDate, g.ProgressPercent, g.Version))
            .ToListAsync(ct);
    }

    public async Task<GoalDto> CreateAsync(Guid ownerId, CreateGoalRequest request, CancellationToken ct)
    {
        var goal = new Goal
        {
            OwnerId = ownerId,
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

        return new GoalDto(goal.Id, goal.Title, goal.Description, goal.LifeArea, goal.Horizon, goal.Status, goal.TargetDate, goal.ProgressPercent, goal.Version);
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
            DueDate = request.DueDate
        };
        db.GoalMilestones.Add(milestone);
        await db.SaveChangesAsync(ct);

        return new MilestoneDto(milestone.Id, milestone.GoalId, milestone.Title, milestone.DueDate, milestone.IsCompleted, milestone.CompletedAtUtc);
    }

    public async Task<GoalDto> CompleteMilestoneAsync(Guid ownerId, Guid goalId, Guid milestoneId, CancellationToken ct)
    {
        var goal = await db.Goals.FirstOrDefaultAsync(g => g.Id == goalId && g.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Goal not found.");

        var milestone = await db.GoalMilestones.FirstOrDefaultAsync(m => m.Id == milestoneId && m.GoalId == goalId && m.OwnerId == ownerId, ct)
                        ?? throw new KeyNotFoundException("Milestone not found.");

        if (!milestone.IsCompleted)
        {
            milestone.IsCompleted = true;
            milestone.CompletedAtUtc = DateTimeOffset.UtcNow;
            milestone.UpdatedAtUtc = DateTimeOffset.UtcNow;
            milestone.Version++;

            var total = await db.GoalMilestones.CountAsync(m => m.GoalId == goalId && m.OwnerId == ownerId, ct);
            var completed = await db.GoalMilestones.CountAsync(m => m.GoalId == goalId && m.OwnerId == ownerId && m.IsCompleted, ct);
            goal.ProgressPercent = total > 0 ? Math.Round((decimal)completed / total * 100m, 2) : 100m;
            goal.UpdatedAtUtc = DateTimeOffset.UtcNow;
            goal.Version++;

            db.OutboxMessages.Add(new OutboxMessage
            {
                EventType = "Goals.MilestoneCompleted",
                Payload = JsonSerializer.Serialize(new { goal.Id, MilestoneId = milestone.Id, goal.ProgressPercent })
            });
            await db.SaveChangesAsync(ct);
        }

        return new GoalDto(goal.Id, goal.Title, goal.Description, goal.LifeArea, goal.Horizon, goal.Status, goal.TargetDate, goal.ProgressPercent, goal.Version);
    }
}
