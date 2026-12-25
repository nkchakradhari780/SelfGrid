using System.ComponentModel.DataAnnotations;
using Backend.Modules.Health.Domain;

namespace Backend.Modules.Health.Application;

public sealed record LogWorkoutRequest(
    [Required, MaxLength(80)] string WorkoutType,
    [Range(1, 600)] int DurationMinutes,
    [MaxLength(500)] string? Notes = null,
    DateTimeOffset? OccurredAtUtc = null);

public sealed record LogSleepRequest(
    DateTimeOffset SleepStartUtc,
    DateTimeOffset SleepEndUtc,
    [Range(1, 5)] int? QualityRating = null);

public sealed record LogMealRequest(
    [Required, MaxLength(32)] string MealType,
    [Required, MaxLength(300)] string Description,
    [Range(0, 5000)] int? Calories = null,
    DateTimeOffset? OccurredAtUtc = null);

public sealed record LogWaterRequest(
    [Range(50, 5000)] int Milliliters,
    DateOnly LocalDate);

public sealed record HealthSummaryDto(
    DateOnly Date,
    int TotalWaterMl,
    int TotalWorkoutMinutes,
    int TotalSleepMinutes,
    IReadOnlyList<WorkoutLog> Workouts,
    IReadOnlyList<SleepLog> SleepLogs,
    IReadOnlyList<MealLog> Meals,
    IReadOnlyList<WaterLog> WaterLogs);

public interface IHealthService
{
    Task<HealthSummaryDto> GetSummaryAsync(Guid ownerId, DateOnly date, CancellationToken ct);
    Task<WorkoutLog> LogWorkoutAsync(Guid ownerId, LogWorkoutRequest request, CancellationToken ct);
    Task<SleepLog> LogSleepAsync(Guid ownerId, LogSleepRequest request, CancellationToken ct);
    Task<MealLog> LogMealAsync(Guid ownerId, LogMealRequest request, CancellationToken ct);
    Task<WaterLog> LogWaterAsync(Guid ownerId, LogWaterRequest request, CancellationToken ct);
}
