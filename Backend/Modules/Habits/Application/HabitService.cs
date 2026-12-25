using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Habits.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Habits.Application;

public sealed record CreateHabitRequest(
    [Required, MaxLength(120)] string Name,
    [MaxLength(64)] string LifeArea = "habits",
    [MaxLength(32)] string RecurrenceType = "daily",
    [MaxLength(32)] string MetricKind = "boolean",
    decimal TargetValue = 1,
    [MaxLength(32)] string Unit = "count");

public sealed record LogHabitRequest(
    DateOnly LocalDate,
    decimal Value = 1,
    bool IsRestDay = false,
    [MaxLength(500)] string? Notes = null);

public interface IHabitService
{
    Task<IReadOnlyList<Habit>> ListAsync(Guid ownerId, CancellationToken ct);
    Task<Habit> CreateAsync(Guid ownerId, CreateHabitRequest request, CancellationToken ct);
    Task<HabitLog> LogAsync(Guid ownerId, Guid habitId, LogHabitRequest request, CancellationToken ct);
}

public sealed class HabitService(AppDbContext db, IActivityService activityService) : IHabitService
{
    public async Task<IReadOnlyList<Habit>> ListAsync(Guid ownerId, CancellationToken ct) =>
        await db.Habits.Where(h => h.OwnerId == ownerId).OrderBy(h => h.Name).ToListAsync(ct);

    public async Task<Habit> CreateAsync(Guid ownerId, CreateHabitRequest request, CancellationToken ct)
    {
        var habit = new Habit
        {
            OwnerId = ownerId,
            Name = request.Name.Trim(),
            LifeArea = request.LifeArea.Trim(),
            RecurrenceType = request.RecurrenceType.Trim(),
            MetricKind = request.MetricKind.Trim(),
            TargetValue = request.TargetValue,
            Unit = request.Unit.Trim()
        };
        db.Habits.Add(habit);
        await db.SaveChangesAsync(ct);
        return habit;
    }

    public async Task<HabitLog> LogAsync(Guid ownerId, Guid habitId, LogHabitRequest request, CancellationToken ct)
    {
        var habit = await db.Habits.FirstOrDefaultAsync(h => h.Id == habitId && h.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Habit not found.");

        var now = DateTimeOffset.UtcNow;
        var existing = await db.HabitLogs.FirstOrDefaultAsync(
            l => l.OwnerId == ownerId && l.HabitId == habitId && l.LocalDate == request.LocalDate, ct);

        if (existing is not null)
        {
            existing.Value = request.Value;
            existing.IsRestDay = request.IsRestDay;
            existing.Notes = request.Notes?.Trim();
            existing.LoggedAtUtc = now;
        }
        else
        {
            existing = new HabitLog
            {
                OwnerId = ownerId,
                HabitId = habitId,
                LocalDate = request.LocalDate,
                Value = request.Value,
                IsRestDay = request.IsRestDay,
                Notes = request.Notes?.Trim(),
                LoggedAtUtc = now
            };
            db.HabitLogs.Add(existing);

            if (!request.IsRestDay && request.Value >= habit.TargetValue)
            {
                habit.CurrentStreak++;
                if (habit.CurrentStreak > habit.LongestStreak)
                    habit.LongestStreak = habit.CurrentStreak;
                habit.UpdatedAtUtc = now;
                habit.Version++;
            }
        }

        if (!request.IsRestDay)
        {
            var tz = await db.UserProfiles
                .Where(p => p.UserId == ownerId)
                .Select(p => p.TimezoneId)
                .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

            await activityService.UpsertAsync(new UpsertActivityCommand(
                OwnerId: ownerId,
                SourceModule: "habits",
                SourceType: "habit_log",
                SourceId: habit.Id,
                OccurrenceId: request.LocalDate.ToString("yyyy-MM-dd"),
                SourceVersion: habit.Version,
                ActivityKind: "habit_completed",
                LifeArea: habit.LifeArea,
                Title: habit.Name,
                OccurredAtUtc: now,
                TimezoneId: tz,
                DurationSeconds: habit.MetricKind == "duration" ? (int)(request.Value * 60) : null,
                Status: "completed"), ct);
        }

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Habits.HabitLogged",
            Payload = JsonSerializer.Serialize(new { habit.Id, request.LocalDate, request.Value, request.IsRestDay })
        });

        await db.SaveChangesAsync(ct);
        return existing;
    }
}
