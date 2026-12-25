namespace Backend.Modules.Goals.Application;

public interface IGoalService
{
    Task<IReadOnlyList<GoalDto>> ListAsync(Guid ownerId, string? status, CancellationToken ct);
    Task<GoalDto> CreateAsync(Guid ownerId, CreateGoalRequest request, CancellationToken ct);
    Task<MilestoneDto> AddMilestoneAsync(Guid ownerId, Guid goalId, CreateMilestoneRequest request, CancellationToken ct);
    Task<GoalDto> CompleteMilestoneAsync(Guid ownerId, Guid goalId, Guid milestoneId, CancellationToken ct);
}
