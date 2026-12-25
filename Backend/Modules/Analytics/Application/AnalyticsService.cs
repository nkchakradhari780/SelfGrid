using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Analytics.Application;

public sealed class AnalyticsService(AppDbContext db) : IAnalyticsService
{
    public async Task<ContributionGraphResponse> GetContributionsAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, string dimensionType, string? dimensionId, string metric, CancellationToken ct)
    {
        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        var today = GetLocalToday(tz);
        var endDate = to ?? today;
        var startDate = from ?? endDate.AddDays(-364);

        if (endDate < startDate)
            throw new DomainException("'to' date must be on or after 'from' date.");
        if (endDate.DayNumber - startDate.DayNumber > 366)
            throw new DomainException("Date range cannot exceed 366 days per request.");

        var normalizedMetric = metric.Trim().ToLowerInvariant();
        if (normalizedMetric is not ("count" or "duration" or "xp"))
            throw new DomainException("Metric must be 'count', 'duration', or 'xp'.");

        var query = db.ActivityProjections
            .Where(a => a.OwnerId == ownerId
                        && a.Status == "completed"
                        && a.Visibility != "hidden"
                        && a.LocalDate >= startDate
                        && a.LocalDate <= endDate);

        if (!string.Equals(dimensionType, "overall", StringComparison.OrdinalIgnoreCase))
        {
            var dim = dimensionType.Trim().ToLowerInvariant();
            if (dim == "area" && !string.IsNullOrWhiteSpace(dimensionId))
            {
                query = query.Where(a => a.LifeArea == dimensionId);
            }
            else if (dim == "module" && !string.IsNullOrWhiteSpace(dimensionId))
            {
                query = query.Where(a => a.SourceModule == dimensionId);
            }
        }

        var activities = await query
            .Select(a => new { a.Id, a.LocalDate, a.DurationSeconds })
            .ToListAsync(ct);

        var grouped = activities
            .GroupBy(a => a.LocalDate)
            .ToDictionary(
                g => g.Key,
                g => new
                {
                    Count = g.Select(x => x.Id).Distinct().Count(),
                    Minutes = g.Sum(x => (x.DurationSeconds ?? 0) / 60m)
                });

        var days = new List<ContributionDayDto>();
        int totals = 0;
        int activeDays = 0;
        int currentStreak = 0;
        int longestStreak = 0;
        int runningStreak = 0;

        for (var d = startDate; d <= endDate; d = d.AddDays(1))
        {
            if (d > today)
            {
                days.Add(new ContributionDayDto(d, 0, 0, 0, "future"));
                continue;
            }

            grouped.TryGetValue(d, out var bucket);
            var count = bucket?.Count ?? 0;
            var value = normalizedMetric == "duration" ? (bucket?.Minutes ?? 0m) : count;

            if (count > 0)
            {
                activeDays++;
                totals += count;
                runningStreak++;
                if (runningStreak > longestStreak) longestStreak = runningStreak;
            }
            else
            {
                runningStreak = 0;
            }

            var level = count switch
            {
                0 => 0,
                <= 2 => 1,
                <= 4 => 2,
                <= 7 => 3,
                _ => 4
            };

            days.Add(new ContributionDayDto(d, value, count, level, "observed"));
        }

        // Current streak ending at today (or yesterday if today has no activity yet)
        for (var i = days.Count - 1; i >= 0; i--)
        {
            if (days[i].State == "future") continue;
            if (days[i].Count > 0) currentStreak++;
            else if (days[i].Date < today) break;
        }

        var unit = normalizedMetric == "duration" ? "minutes" : "contributions";
        return new ContributionGraphResponse(
            Timezone: tz,
            Metric: normalizedMetric,
            Unit: unit,
            RuleVersion: "v1",
            GeneratedAt: DateTimeOffset.UtcNow,
            Totals: totals,
            ActiveDays: activeDays,
            CurrentStreak: currentStreak,
            LongestStreak: longestStreak,
            Days: days);
    }

    public async Task<IReadOnlyList<ActivityDto>> GetContributionDayActivitiesAsync(
        Guid ownerId, DateOnly date, string dimensionType, string? dimensionId, CancellationToken ct)
    {
        var query = db.ActivityProjections
            .Where(a => a.OwnerId == ownerId
                        && a.Status == "completed"
                        && a.Visibility != "hidden"
                        && a.LocalDate == date);

        if (!string.Equals(dimensionType, "overall", StringComparison.OrdinalIgnoreCase))
        {
            var dim = dimensionType.Trim().ToLowerInvariant();
            if (dim == "area" && !string.IsNullOrWhiteSpace(dimensionId))
                query = query.Where(a => a.LifeArea == dimensionId);
            else if (dim == "module" && !string.IsNullOrWhiteSpace(dimensionId))
                query = query.Where(a => a.SourceModule == dimensionId);
        }

        return await query
            .OrderByDescending(a => a.OccurredAtUtc)
            .Select(a => new ActivityDto(
                a.Id, a.SourceModule, a.SourceType, a.SourceId, a.ActivityKind,
                a.LifeArea, a.Title, a.OccurredAtUtc, a.LocalDate, a.DurationSeconds, a.Status, a.SourceVersion))
            .ToListAsync(ct);
    }

    public async Task<DashboardSummaryDto> GetDashboardAsync(Guid ownerId, DateOnly? date, CancellationToken ct)
    {
        var profile = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => new
            {
                p.TimezoneId,
                p.WorkStartTime,
                p.WorkEndTime,
                p.CommuteMinutes,
                p.DailyStudyMinutes
            })
            .FirstOrDefaultAsync(ct);

        var tz = profile?.TimezoneId ?? "Asia/Kolkata";
        var selectedDate = date ?? GetLocalToday(tz);

        var totalXp = Math.Max(0, await db.XpEntries.Where(x => x.OwnerId == ownerId).SumAsync(x => x.Amount, ct));
        var level = (totalXp / 500) + 1;
        var openTasksCount = await db.Tasks.CountAsync(t => t.OwnerId == ownerId && t.Status != "completed" && t.Status != "archived", ct);
        var completedToday = await db.ActivityProjections.CountAsync(
            a => a.OwnerId == ownerId && a.LocalDate == selectedDate && a.SourceModule == "tasks" && a.Status == "completed", ct);
        var activeGoals = await db.Goals.CountAsync(g => g.OwnerId == ownerId && g.Status == "active", ct);
        var activeProjects = await db.Projects.CountAsync(p => p.OwnerId == ownerId && p.Status == "active", ct);
        var todayActivities = await db.ActivityProjections.CountAsync(
            a => a.OwnerId == ownerId && a.LocalDate == selectedDate && a.Visibility != "hidden", ct);

        var studySeconds = await db.ActivityProjections
            .Where(a => a.OwnerId == ownerId
                        && a.LocalDate == selectedDate
                        && a.Status == "completed"
                        && (a.SourceModule == "learning" || a.SourceModule == "focus" || a.SourceModule == "projects"))
            .SumAsync(a => a.DurationSeconds ?? 0, ct);

        var scheduleBlocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && b.Date == selectedDate)
            .OrderBy(b => b.StartTime)
            .Select(b => new DashboardScheduleBlockDto(b.Id, b.Title, b.LifeArea, b.StartTime, b.EndTime))
            .ToListAsync(ct);

        var tasks = await db.Tasks
            .Where(t => t.OwnerId == ownerId && t.Status != "archived"
                        && (t.DueDate == null || t.DueDate <= selectedDate || t.Status == "completed"))
            .OrderBy(t => t.Status == "completed")
            .ThenBy(t => t.DueDate)
            .ThenByDescending(t => t.CreatedAtUtc)
            .Take(15)
            .Select(t => new DashboardTaskDto(t.Id, t.Title, t.Priority, t.Status, t.DueDate, t.EstimatedMinutes, t.Version))
            .ToListAsync(ct);

        var activeHabits = await db.Habits
            .Where(h => h.OwnerId == ownerId && !h.IsPaused)
            .OrderBy(h => h.Name)
            .ToListAsync(ct);

        var habitLogs = await db.HabitLogs
            .Where(l => l.OwnerId == ownerId && l.LocalDate == selectedDate)
            .ToDictionaryAsync(l => l.HabitId, ct);

        var habits = activeHabits.Select(h =>
        {
            habitLogs.TryGetValue(h.Id, out var log);
            var loggedVal = log?.Value ?? 0m;
            var isRest = log?.IsRestDay ?? false;
            var completed = !isRest && log is not null && loggedVal >= h.TargetValue;
            return new DashboardHabitDto(h.Id, h.Name, h.TargetValue, h.Unit, h.CurrentStreak, loggedVal, isRest, completed);
        }).ToList();

        var recent = await db.ActivityProjections
            .Where(a => a.OwnerId == ownerId && a.LocalDate == selectedDate && a.Visibility != "hidden")
            .OrderByDescending(a => a.OccurredAtUtc)
            .Take(15)
            .Select(a => new ActivityDto(
                a.Id, a.SourceModule, a.SourceType, a.SourceId, a.ActivityKind,
                a.LifeArea, a.Title, a.OccurredAtUtc, a.LocalDate, a.DurationSeconds, a.Status, a.SourceVersion))
            .ToListAsync(ct);

        return new DashboardSummaryDto(
            TodayLocalDate: selectedDate,
            TimezoneId: tz,
            AsOfUtc: DateTimeOffset.UtcNow,
            WorkStartTime: profile?.WorkStartTime ?? new TimeOnly(9, 30),
            WorkEndTime: profile?.WorkEndTime ?? new TimeOnly(18, 30),
            CommuteMinutes: profile?.CommuteMinutes ?? 30,
            DailyStudyMinutesTarget: profile?.DailyStudyMinutes ?? 180,
            StudyMinutesActual: studySeconds / 60,
            TotalXp: totalXp,
            Level: level,
            OpenTasksCount: openTasksCount,
            CompletedTasksToday: completedToday,
            ActiveGoalsCount: activeGoals,
            ActiveProjectsCount: activeProjects,
            TodayActivityCount: todayActivities,
            ScheduleBlocks: scheduleBlocks,
            Tasks: tasks,
            Habits: habits,
            RecentActivities: recent);
    }

    private static DateOnly GetLocalToday(string timezoneId)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(DateTimeOffset.UtcNow, tz).DateTime);
        }
        catch (TimeZoneNotFoundException)
        {
            return DateOnly.FromDateTime(DateTime.UtcNow);
        }
    }
}
