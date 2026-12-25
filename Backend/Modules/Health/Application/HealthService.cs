using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Health.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Health.Application;

public sealed class HealthService(AppDbContext db, IActivityService activityService) : IHealthService
{
    public async Task<WorkoutLog> LogWorkoutAsync(Guid ownerId, LogWorkoutRequest request, CancellationToken ct)
    {
        var occurredAt = request.OccurredAtUtc ?? DateTimeOffset.UtcNow;
        var log = new WorkoutLog
        {
            OwnerId = ownerId,
            WorkoutType = request.WorkoutType.Trim(),
            DurationMinutes = request.DurationMinutes,
            Notes = request.Notes?.Trim(),
            OccurredAtUtc = occurredAt
        };
        db.WorkoutLogs.Add(log);

        var tz = await GetTimezoneAsync(ownerId, ct);
        await activityService.UpsertAsync(new UpsertActivityCommand(
            ownerId, "health", "workout", log.Id, null, log.Version,
            "workout_logged", "health", $"Workout: {log.WorkoutType}",
            occurredAt, tz, log.DurationMinutes * 60, "completed"), ct);

        await db.SaveChangesAsync(ct);
        return log;
    }

    public async Task<SleepLog> LogSleepAsync(Guid ownerId, LogSleepRequest request, CancellationToken ct)
    {
        if (request.SleepEndUtc <= request.SleepStartUtc)
            throw new DomainException("SleepEndUtc must be after SleepStartUtc.");

        var durationMinutes = (int)(request.SleepEndUtc - request.SleepStartUtc).TotalMinutes;
        var log = new SleepLog
        {
            OwnerId = ownerId,
            SleepStartUtc = request.SleepStartUtc,
            SleepEndUtc = request.SleepEndUtc,
            DurationMinutes = durationMinutes,
            QualityRating = request.QualityRating
        };
        db.SleepLogs.Add(log);

        var tz = await GetTimezoneAsync(ownerId, ct);
        await activityService.UpsertAsync(new UpsertActivityCommand(
            ownerId, "health", "sleep", log.Id, null, log.Version,
            "sleep_logged", "health", $"Sleep: {durationMinutes / 60}h {durationMinutes % 60}m",
            request.SleepEndUtc, tz, durationMinutes * 60, "completed"), ct);

        await db.SaveChangesAsync(ct);
        return log;
    }

    public async Task<MealLog> LogMealAsync(Guid ownerId, LogMealRequest request, CancellationToken ct)
    {
        var occurredAt = request.OccurredAtUtc ?? DateTimeOffset.UtcNow;
        var log = new MealLog
        {
            OwnerId = ownerId,
            MealType = request.MealType.Trim().ToLowerInvariant(),
            Description = request.Description.Trim(),
            Calories = request.Calories,
            OccurredAtUtc = occurredAt
        };
        db.MealLogs.Add(log);
        await db.SaveChangesAsync(ct);
        return log;
    }

    public async Task<WaterLog> LogWaterAsync(Guid ownerId, LogWaterRequest request, CancellationToken ct)
    {
        var log = new WaterLog
        {
            OwnerId = ownerId,
            Milliliters = request.Milliliters,
            LocalDate = request.LocalDate
        };
        db.WaterLogs.Add(log);
        await db.SaveChangesAsync(ct);
        return log;
    }

    private async Task<string> GetTimezoneAsync(Guid ownerId, CancellationToken ct) =>
        await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

    public async Task<HealthSummaryDto> GetSummaryAsync(Guid ownerId, DateOnly date, CancellationToken ct)
    {
        var tzId = await GetTimezoneAsync(ownerId, ct);
        var fromUtc = new DateTimeOffset(date.AddDays(-2).ToDateTime(TimeOnly.MinValue), TimeSpan.Zero);
        var toUtc = new DateTimeOffset(date.AddDays(2).ToDateTime(TimeOnly.MaxValue), TimeSpan.Zero);

        var workoutCandidates = await db.WorkoutLogs
            .Where(w => w.OwnerId == ownerId && w.OccurredAtUtc >= fromUtc && w.OccurredAtUtc <= toUtc)
            .OrderByDescending(w => w.OccurredAtUtc)
            .ToListAsync(ct);
        var workouts = workoutCandidates.Where(w => ToLocalDate(w.OccurredAtUtc, tzId) == date).ToList();

        var sleepCandidates = await db.SleepLogs
            .Where(s => s.OwnerId == ownerId && s.SleepEndUtc >= fromUtc && s.SleepEndUtc <= toUtc)
            .OrderByDescending(s => s.SleepEndUtc)
            .ToListAsync(ct);
        var sleepLogs = sleepCandidates.Where(s => ToLocalDate(s.SleepEndUtc, tzId) == date).ToList();

        var mealCandidates = await db.MealLogs
            .Where(m => m.OwnerId == ownerId && m.OccurredAtUtc >= fromUtc && m.OccurredAtUtc <= toUtc)
            .OrderByDescending(m => m.OccurredAtUtc)
            .ToListAsync(ct);
        var meals = mealCandidates.Where(m => ToLocalDate(m.OccurredAtUtc, tzId) == date).ToList();

        var waterLogs = await db.WaterLogs
            .Where(w => w.OwnerId == ownerId && w.LocalDate == date)
            .OrderByDescending(w => w.CreatedAtUtc)
            .ToListAsync(ct);

        return new HealthSummaryDto(
            date,
            waterLogs.Sum(w => w.Milliliters),
            workouts.Sum(w => w.DurationMinutes),
            sleepLogs.Sum(s => s.DurationMinutes),
            workouts,
            sleepLogs,
            meals,
            waterLogs);
    }

    private static DateOnly ToLocalDate(DateTimeOffset utc, string timezoneId)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, tz).DateTime);
        }
        catch (TimeZoneNotFoundException)
        {
            return DateOnly.FromDateTime(utc.UtcDateTime);
        }
    }
}
