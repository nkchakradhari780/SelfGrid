using Backend.Modules.Habits.Application;
using Backend.Modules.Tasks.Application;

namespace Backend.Modules.Goals.Application;

public sealed record GoalDetailDto(
    GoalDto Goal,
    IReadOnlyList<MilestoneDto> Milestones,
    IReadOnlyList<GoalDto> SubGoals,
    IReadOnlyList<TaskDto> LinkedTasks,
    IReadOnlyList<HabitTodayDto> LinkedHabits);

public interface IGoalService
{
    Task<IReadOnlyList<GoalDto>> ListAsync(Guid ownerId, string? status, CancellationToken ct);
    Task<GoalDetailDto> GetByIdAsync(Guid ownerId, Guid goalId, CancellationToken ct);
    Task<GoalDto> CreateAsync(Guid ownerId, CreateGoalRequest request, CancellationToken ct);
    Task<GoalDto> UpdateStatusAsync(Guid ownerId, Guid goalId, string status, CancellationToken ct);
    Task<MilestoneDto> AddMilestoneAsync(Guid ownerId, Guid goalId, CreateMilestoneRequest request, CancellationToken ct);
    Task<GoalDto> CompleteMilestoneAsync(Guid ownerId, Guid goalId, Guid milestoneId, CancellationToken ct);
    Task<GoalDto> ToggleMilestoneAsync(Guid ownerId, Guid goalId, Guid milestoneId, CancellationToken ct);
}
