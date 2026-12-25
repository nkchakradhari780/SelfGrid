using System.ComponentModel.DataAnnotations;
using Backend.Modules.Habits.Domain;

namespace Backend.Modules.Habits.Application;

public sealed record CreateHabitRequest(
    [Required, MaxLength(120)] string Name,
    [MaxLength(64)] string LifeArea = "habits",
    [MaxLength(32)] string RecurrenceType = "daily",
    [MaxLength(32)] string MetricKind = "boolean",
    decimal TargetValue = 1,
    [MaxLength(32)] string Unit = "count",
    Guid? GoalId = null);

public sealed record LogHabitRequest(
    DateOnly LocalDate,
    decimal Value = 1,
    bool IsRestDay = false,
    [MaxLength(500)] string? Notes = null);

public sealed record HabitTodayDto(
    Guid Id,
    Guid? GoalId,
    string Name,
    string LifeArea,
    string MetricKind,
    decimal TargetValue,
    string Unit,
    int CurrentStreak,
    int LongestStreak,
    decimal LoggedValue,
    bool IsRestDay,
    string Status); // pending, partial, completed, rest

public interface IHabitService
{
    Task<IReadOnlyList<Habit>> ListAsync(Guid ownerId, CancellationToken ct);
    Task<IReadOnlyList<HabitTodayDto>> GetTodayAsync(Guid ownerId, DateOnly date, CancellationToken ct);
    Task<IReadOnlyList<HabitLog>> GetHistoryAsync(Guid ownerId, Guid habitId, CancellationToken ct);
    Task<Habit> CreateAsync(Guid ownerId, CreateHabitRequest request, CancellationToken ct);
    Task<HabitLog> LogAsync(Guid ownerId, Guid habitId, LogHabitRequest request, CancellationToken ct);
    Task UndoLogAsync(Guid ownerId, Guid habitId, DateOnly date, CancellationToken ct);
}
