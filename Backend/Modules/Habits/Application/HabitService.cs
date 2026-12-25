using System.Text.Json;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Gamification.Application;
using Backend.Modules.Habits.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Habits.Application;

public sealed class HabitService(
    AppDbContext db,
    IActivityService activityService,
    IGamificationService gamificationService) : IHabitService
{
    public async Task<IReadOnlyList<Habit>> ListAsync(Guid ownerId, CancellationToken ct) =>
        await db.Habits.Where(h => h.OwnerId == ownerId).OrderBy(h => h.Name).ToListAsync(ct);

    public async Task<IReadOnlyList<HabitTodayDto>> GetTodayAsync(Guid ownerId, DateOnly date, CancellationToken ct)
    {
        var habits = await db.Habits
            .Where(h => h.OwnerId == ownerId && !h.IsPaused)
            .OrderBy(h => h.Name)
            .ToListAsync(ct);

        var logs = await db.HabitLogs
            .Where(l => l.OwnerId == ownerId && l.LocalDate == date)
            .ToDictionaryAsync(l => l.HabitId, ct);

        return habits.Select(h =>
        {
            logs.TryGetValue(h.Id, out var log);
            var val = log?.Value ?? 0m;
            var isRest = log?.IsRestDay ?? false;
            var status = isRest ? "rest"
                : log is null || val <= 0 ? "pending"
                : val >= h.TargetValue ? "completed"
                : "partial";

            return new HabitTodayDto(
                h.Id, h.GoalId, h.Name, h.LifeArea, h.MetricKind, h.TargetValue, h.Unit,
                h.CurrentStreak, h.LongestStreak, val, isRest, status);
        }).ToList();
    }

    public async Task<IReadOnlyList<HabitLog>> GetHistoryAsync(Guid ownerId, Guid habitId, CancellationToken ct) =>
        await db.HabitLogs
            .Where(l => l.OwnerId == ownerId && l.HabitId == habitId)
            .OrderByDescending(l => l.LocalDate)
            .Take(60)
            .ToListAsync(ct);

    public async Task<Habit> CreateAsync(Guid ownerId, CreateHabitRequest request, CancellationToken ct)
    {
        var habit = new Habit
        {
            OwnerId = ownerId,
            GoalId = request.GoalId,
            Name = request.Name.Trim(),
            LifeArea = request.LifeArea.Trim(),
            RecurrenceType = request.RecurrenceType.Trim(),
            MetricKind = request.MetricKind.Trim(),
            TargetValue = request.TargetValue <= 0 ? 1 : request.TargetValue,
            Unit = string.IsNullOrWhiteSpace(request.Unit) ? "count" : request.Unit.Trim()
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

        bool wasCompleted = existing is not null && !existing.IsRestDay && existing.Value >= habit.TargetValue;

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
        }

        bool isNowCompleted = !request.IsRestDay && request.Value >= habit.TargetValue;
        if (!wasCompleted && isNowCompleted)
        {
            habit.CurrentStreak++;
            if (habit.CurrentStreak > habit.LongestStreak)
                habit.LongestStreak = habit.CurrentStreak;
            habit.UpdatedAtUtc = now;
            habit.Version++;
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
                ActivityKind: isNowCompleted ? "habit_completed" : "habit_partial",
                LifeArea: habit.LifeArea,
                Title: habit.Name,
                OccurredAtUtc: now,
                TimezoneId: tz,
                DurationSeconds: habit.MetricKind == "duration" ? (int)(request.Value * 60) : null,
                Status: isNowCompleted ? "completed" : "partial"), ct);

            if (isNowCompleted)
            {
                await gamificationService.AwardXpAsync(
                    ownerId, "habits", habit.Id, $"habit:{habit.Id}:{request.LocalDate:yyyy-MM-dd}", 15, $"Habit: {habit.Name}", ct);
            }
        }

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Habits.HabitLogged",
            Payload = JsonSerializer.Serialize(new { habit.Id, request.LocalDate, request.Value, request.IsRestDay })
        });

        await db.SaveChangesAsync(ct);
        return existing;
    }

    public async Task UndoLogAsync(Guid ownerId, Guid habitId, DateOnly date, CancellationToken ct)
    {
        var habit = await db.Habits.FirstOrDefaultAsync(h => h.Id == habitId && h.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Habit not found.");

        var log = await db.HabitLogs.FirstOrDefaultAsync(
            l => l.OwnerId == ownerId && l.HabitId == habitId && l.LocalDate == date, ct);
        if (log is null) return;

        bool wasCompleted = !log.IsRestDay && log.Value >= habit.TargetValue;
        db.HabitLogs.Remove(log);

        if (wasCompleted && habit.CurrentStreak > 0)
        {
            habit.CurrentStreak--;
        }
        habit.UpdatedAtUtc = DateTimeOffset.UtcNow;
        habit.Version++;

        if (wasCompleted)
        {
            await gamificationService.ReverseXpAsync(
                ownerId, "habits", habit.Id, $"habit:{habit.Id}:{date:yyyy-MM-dd}", $"Undid habit: {habit.Name}", ct);
        }

        var occ = date.ToString("yyyy-MM-dd");
        var proj = await db.ActivityProjections.FirstOrDefaultAsync(
            a => a.OwnerId == ownerId && a.SourceModule == "habits" && a.SourceId == habitId && a.OccurrenceId == occ, ct);
        if (proj is not null)
        {
            db.ActivityProjections.Remove(proj);
        }

        await db.SaveChangesAsync(ct);
    }
}
