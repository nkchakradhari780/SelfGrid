using Backend.Modules.Habits.Domain;

namespace Backend.Modules.Habits.Application;

public interface IHabitService
{
    Task<IReadOnlyList<Habit>> ListAsync(Guid ownerId, CancellationToken ct);
    Task<Habit> CreateAsync(Guid ownerId, CreateHabitRequest request, CancellationToken ct);
    Task<HabitLog> LogAsync(Guid ownerId, Guid habitId, LogHabitRequest request, CancellationToken ct);
}
