using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Analytics.Application;

public sealed class AnalyticsService(AppDbContext db) : IAnalyticsService
{
    public async Task<ContributionGraphResponse> GetContributionsAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, int? year, string dimensionType, string? dimensionId, string metric, CancellationToken ct)
    {
        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        var accountCreatedUtc = await db.Users
            .Where(u => u.Id == ownerId)
            .Select(u => (DateTimeOffset?)u.CreatedAtUtc)
            .FirstOrDefaultAsync(ct) ?? DateTimeOffset.UtcNow;

        var today = GetLocalToday(tz);
        var accountCreatedLocal = GetLocalDate(accountCreatedUtc, tz);
        var minYear = Math.Min(accountCreatedLocal.Year, today.Year);
        var maxYear = today.Year;
        var availableYears = Enumerable.Range(minYear, maxYear - minYear + 1).ToList();

        var selectedYear = year.HasValue ? Math.Clamp(year.Value, minYear, maxYear) : maxYear;
        var endDate = to ?? new DateOnly(selectedYear, 12, 31);
        var startDate = from ?? new DateOnly(selectedYear, 1, 1);

        if (endDate < startDate)
            throw new DomainException("'to' date must be on or after 'from' date.");
        if (endDate.DayNumber - startDate.DayNumber > 366)
            throw new DomainException("Date range cannot exceed 366 days per request.");

        var normalizedMetric = metric.Trim().ToLowerInvariant();
        if (normalizedMetric is not ("count" or "duration" or "xp" or "net_xp" or "impact" or "focus_minutes" or "audits" or "screen_limit"))
            throw new DomainException("Metric must be 'count', 'duration', 'xp', 'net_xp', 'impact', 'focus_minutes', 'audits', or 'screen_limit'.");

        if (normalizedMetric == "audits")
        {
            var reviewDates = await db.PeriodReviews
                .Where(r => r.OwnerId == ownerId
                            && (r.Status == "final" || r.Status == "revised")
                            && r.PeriodStart >= startDate
                            && r.PeriodStart <= endDate)
                .Select(r => new { r.Id, r.PeriodStart, r.PeriodType })
                .ToListAsync(ct);

            var reviewMap = reviewDates
                .GroupBy(r => r.PeriodStart)
                .ToDictionary(g => g.Key, g => g.ToList());

            var auditDays = new List<ContributionDayDto>();
            int auditTotals = 0, auditActive = 0, auditCurrStreak = 0, auditLongest = 0, auditRun = 0;

            for (var d = startDate; d <= endDate; d = d.AddDays(1))
            {
                if (d > today)
                {
                    auditDays.Add(new ContributionDayDto(d, 0, 0, 0, "future", 0, null));
                    continue;
                }
                reviewMap.TryGetValue(d, out var list);
                var count = list?.Count ?? 0;
                if (count > 0)
                {
                    auditActive++;
                    auditTotals += count;
                    auditRun++;
                    if (auditRun > auditLongest) auditLongest = auditRun;
                }
                else auditRun = 0;

                var lvl = count switch { 0 => 0, 1 => 2, _ => 4 };
                var sum = list is { Count: > 0 } ? string.Join(", ", list.Select(x => $"{x.PeriodType} review")) : null;
                auditDays.Add(new ContributionDayDto(d, count, count, lvl, "observed", 0, sum));
            }
            for (var i = auditDays.Count - 1; i >= 0; i--)
            {
                if (auditDays[i].State == "future") continue;
                if (auditDays[i].Count > 0) auditCurrStreak++;
                else if (auditDays[i].Date < today) break;
            }
            return new ContributionGraphResponse(
                tz, normalizedMetric, "audits", "v1", DateTimeOffset.UtcNow,
                selectedYear, minYear, availableYears, auditTotals, auditActive, auditCurrStreak, auditLongest, auditDays);
        }

        if (normalizedMetric == "screen_limit")
        {
            var digitalCatId = await db.TimeCategories
                .Where(c => c.OwnerId == ownerId && c.Slug == "digital_activity")
                .Select(c => (Guid?)c.Id)
                .FirstOrDefaultAsync(ct);

            var limitMinutes = digitalCatId.HasValue
                ? await db.TimeBudgetVersions
                    .Where(b => b.OwnerId == ownerId && b.CategoryId == digitalCatId.Value && b.PeriodType == "daily" && b.Kind == "limit" && !b.IsArchived)
                    .OrderByDescending(b => b.EffectiveFrom)
                    .Select(b => (int?)b.Minutes)
                    .FirstOrDefaultAsync(ct) ?? 60
                : 60;

            var screenLogs = await db.ScreenTimeLogs
                .Where(s => s.OwnerId == ownerId && s.LocalDate >= startDate && s.LocalDate <= endDate)
                .GroupBy(s => s.LocalDate)
                .Select(g => new { Date = g.Key, Minutes = g.Sum(x => x.Minutes), Count = g.Count() })
                .ToDictionaryAsync(x => x.Date, ct);

            var scrDays = new List<ContributionDayDto>();
            int scrTotals = 0, scrActive = 0, scrCurr = 0, scrLongest = 0, scrRun = 0;

            for (var d = startDate; d <= endDate; d = d.AddDays(1))
            {
                if (d > today)
                {
                    scrDays.Add(new ContributionDayDto(d, 0, 0, 0, "future", 0, null));
                    continue;
                }
                if (!screenLogs.TryGetValue(d, out var entry))
                {
                    scrDays.Add(new ContributionDayDto(d, 0, 0, 0, "missing", 0, null));
                    scrRun = 0;
                    continue;
                }

                scrActive++;
                scrTotals += entry.Minutes;
                var withinLimit = entry.Minutes <= limitMinutes;
                if (withinLimit)
                {
                    scrRun++;
                    if (scrRun > scrLongest) scrLongest = scrRun;
                }
                else scrRun = 0;

                var lvl = withinLimit ? (entry.Minutes <= limitMinutes / 2 ? 4 : 3) : 1;
                var sum = $"{entry.Minutes}m / {limitMinutes}m limit ({(withinLimit ? "within limit" : "over limit")})";
                scrDays.Add(new ContributionDayDto(d, entry.Minutes, entry.Count, lvl, "observed", entry.Minutes, sum));
            }
            for (var i = scrDays.Count - 1; i >= 0; i--)
            {
                if (scrDays[i].State != "observed") continue;
                if (scrDays[i].Value <= limitMinutes) scrCurr++;
                else if (scrDays[i].Date < today) break;
            }
            return new ContributionGraphResponse(
                tz, normalizedMetric, "minutes", "v1", DateTimeOffset.UtcNow,
                selectedYear, minYear, availableYears, scrTotals, scrActive, scrCurr, scrLongest, scrDays);
        }

        if (normalizedMetric == "impact")
        {
            var incidents = await db.DisruptionIncidents
                .Where(i => i.OwnerId == ownerId && i.LocalDate >= startDate && i.LocalDate <= endDate && i.ReviewStatus != "Voided" && i.ReviewStatus != "Dismissed")
                .GroupBy(i => i.LocalDate)
                .Select(g => new
                {
                    Date = g.Key,
                    Count = g.Count(),
                    Avoidable = g.Count(x => x.Classification == "Avoidable"),
                    Minutes = g.Sum(x => x.DurationMinutes ?? 0)
                })
                .ToDictionaryAsync(x => x.Date, ct);

            var impDays = new List<ContributionDayDto>();
            int impTotal = 0, impActive = 0;
            for (var d = startDate; d <= endDate; d = d.AddDays(1))
            {
                if (d > today)
                {
                    impDays.Add(new ContributionDayDto(d, 0, 0, 0, "future", 0, null));
                    continue;
                }
                if (!incidents.TryGetValue(d, out var bucket))
                {
                    impDays.Add(new ContributionDayDto(d, 0, 0, 0, "observed", 0, null));
                    continue;
                }
                impActive++;
                impTotal += bucket.Count;
                var lvl = bucket.Count switch { 0 => 0, 1 => 2, 2 => 3, _ => 4 };
                var sum = $"{bucket.Count} disruptions ({bucket.Avoidable} avoidable, {bucket.Minutes}m)";
                impDays.Add(new ContributionDayDto(d, bucket.Count, bucket.Count, lvl, "observed", bucket.Minutes, sum));
            }
            return new ContributionGraphResponse(
                tz, normalizedMetric, "incidents", "v1", DateTimeOffset.UtcNow,
                selectedYear, minYear, availableYears, impTotal, impActive, 0, 0, impDays);
        }

        if (normalizedMetric == "net_xp")
        {
            var netEntries = await db.XpEntries
                .Where(x => x.OwnerId == ownerId && x.AttributedLocalDate >= startDate && x.AttributedLocalDate <= endDate)
                .GroupBy(x => x.AttributedLocalDate)
                .Select(g => new
                {
                    Date = g.Key,
                    Gross = g.Where(x => x.EntryType == "Earned" || x.EntryType == "EarnedReversal").Sum(x => x.Amount),
                    ImpactSigned = g.Where(x => x.EntryType == "ImpactDeduction" || x.EntryType == "ImpactAdjustment").Sum(x => x.Amount),
                    Count = g.Count()
                })
                .ToDictionaryAsync(x => x.Date, ct);

            var netDays = new List<ContributionDayDto>();
            int netTotal = 0, netActive = 0, netCurr = 0, netLongest = 0, netRun = 0;
            for (var d = startDate; d <= endDate; d = d.AddDays(1))
            {
                if (d > today)
                {
                    netDays.Add(new ContributionDayDto(d, 0, 0, 0, "future", 0, null));
                    continue;
                }
                netEntries.TryGetValue(d, out var b);
                var gross = Math.Max(0, b?.Gross ?? 0);
                var applied = Math.Max(0, -(b?.ImpactSigned ?? 0));
                var net = Math.Max(0, gross - applied);
                var cnt = b?.Count ?? 0;
                if (net > 0)
                {
                    netActive++;
                    netTotal += net;
                    netRun++;
                    if (netRun > netLongest) netLongest = netRun;
                }
                else netRun = 0;

                var lvl = net switch { 0 => 0, <= 30 => 1, <= 80 => 2, <= 150 => 3, _ => 4 };
                var sum = cnt > 0 ? $"Gross {gross} XP, Impact -{applied} XP, Net {net} XP" : null;
                netDays.Add(new ContributionDayDto(d, net, cnt, lvl, "observed", 0, sum));
            }
            for (var i = netDays.Count - 1; i >= 0; i--)
            {
                if (netDays[i].State == "future") continue;
                if (netDays[i].Value > 0) netCurr++;
                else if (netDays[i].Date < today) break;
            }
            return new ContributionGraphResponse(
                tz, normalizedMetric, "XP", "v1", DateTimeOffset.UtcNow,
                selectedYear, minYear, availableYears, netTotal, netActive, netCurr, netLongest, netDays);
        }

        if (normalizedMetric == "xp")
        {
            var xpEntries = await db.XpEntries
                .Where(x => x.OwnerId == ownerId && x.Amount > 0)
                .Select(x => new { x.Amount, x.OccurredAtUtc })
                .ToListAsync(ct);

            var xpByDate = xpEntries
                .GroupBy(x => GetLocalDate(x.OccurredAtUtc, tz))
                .Where(g => g.Key >= startDate && g.Key <= endDate)
                .ToDictionary(g => g.Key, g => new { Xp = g.Sum(x => x.Amount), Count = g.Count() });

            var xpDays = new List<ContributionDayDto>();
            int xpTotals = 0, xpActive = 0, xpCurr = 0, xpLongest = 0, xpRun = 0;
            for (var d = startDate; d <= endDate; d = d.AddDays(1))
            {
                if (d > today)
                {
                    xpDays.Add(new ContributionDayDto(d, 0, 0, 0, "future", 0, null));
                    continue;
                }
                xpByDate.TryGetValue(d, out var bucket);
                var xp = bucket?.Xp ?? 0;
                var cnt = bucket?.Count ?? 0;
                if (xp > 0)
                {
                    xpActive++;
                    xpTotals += xp;
                    xpRun++;
                    if (xpRun > xpLongest) xpLongest = xpRun;
                }
                else xpRun = 0;

                var lvl = xp switch { 0 => 0, <= 30 => 1, <= 80 => 2, <= 150 => 3, _ => 4 };
                var sum = xp > 0 ? $"{xp} XP across {cnt} rewards" : null;
                xpDays.Add(new ContributionDayDto(d, xp, cnt, lvl, "observed", 0, sum));
            }
            for (var i = xpDays.Count - 1; i >= 0; i--)
            {
                if (xpDays[i].State == "future") continue;
                if (xpDays[i].Value > 0) xpCurr++;
                else if (xpDays[i].Date < today) break;
            }
            return new ContributionGraphResponse(
                tz, normalizedMetric, "XP", "v1", DateTimeOffset.UtcNow,
                selectedYear, minYear, availableYears, xpTotals, xpActive, xpCurr, xpLongest, xpDays);
        }

        var query = db.ActivityProjections
            .Where(a => a.OwnerId == ownerId
                        && a.Status == "completed"
                        && a.Visibility != "hidden"
                        && a.LocalDate >= startDate
                        && a.LocalDate <= endDate);

        if (normalizedMetric == "focus_minutes")
        {
            query = query.Where(a => a.SourceModule == "focus");
        }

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
            else if (dim == "category" && Guid.TryParse(dimensionId, out var catGuid))
            {
                var linkedActivityIds = db.ActivityLinks
                    .Where(al => al.OwnerId == ownerId && al.TargetType == "time_category" && al.TargetId == catGuid)
                    .Select(al => al.ActivityId);
                query = query.Where(a => linkedActivityIds.Contains(a.Id));
            }
        }

        var activities = await query
            .Select(a => new { a.Id, a.LocalDate, a.DurationSeconds, a.SourceModule })
            .ToListAsync(ct);

        var grouped = activities
            .GroupBy(a => a.LocalDate)
            .ToDictionary(
                g => g.Key,
                g =>
                {
                    var distinct = g.DistinctBy(x => x.Id).ToList();
                    var count = distinct.Count;
                    var minutes = (int)Math.Round(distinct.Sum(x => (x.DurationSeconds ?? 0) / 60m));
                    var summary = string.Join(", ", distinct
                        .GroupBy(x => x.SourceModule)
                        .OrderByDescending(m => m.Count())
                        .Take(4)
                        .Select(m => $"{m.Key.Replace('_', ' ')}: {m.Count()}"));
                    return new { Count = count, Minutes = minutes, Summary = summary };
                });

        var isDurationMetric = normalizedMetric is "duration" or "focus_minutes";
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
                days.Add(new ContributionDayDto(d, 0, 0, 0, "future", 0, null));
                continue;
            }

            grouped.TryGetValue(d, out var bucket);
            var count = bucket?.Count ?? 0;
            var minutes = bucket?.Minutes ?? 0;
            var value = isDurationMetric ? minutes : count;

            if (count > 0 && (!isDurationMetric || minutes > 0))
            {
                activeDays++;
                totals += isDurationMetric ? minutes : count;
                runningStreak++;
                if (runningStreak > longestStreak) longestStreak = runningStreak;
            }
            else
            {
                runningStreak = 0;
            }

            var level = isDurationMetric
                ? minutes switch { 0 => 0, <= 30 => 1, <= 90 => 2, <= 180 => 3, _ => 4 }
                : count switch { 0 => 0, <= 2 => 1, <= 4 => 2, <= 7 => 3, _ => 4 };

            days.Add(new ContributionDayDto(d, value, count, level, "observed", minutes, bucket?.Summary));
        }

        // Current streak ending at today (or yesterday if today has no activity yet)
        for (var i = days.Count - 1; i >= 0; i--)
        {
            if (days[i].State == "future") continue;
            if (days[i].Value > 0) currentStreak++;
            else if (days[i].Date < today) break;
        }

        var unit = isDurationMetric ? "minutes" : "contributions";
        return new ContributionGraphResponse(
            Timezone: tz,
            Metric: normalizedMetric,
            Unit: unit,
            RuleVersion: "v1",
            GeneratedAt: DateTimeOffset.UtcNow,
            SelectedYear: selectedYear,
            AccountCreatedYear: minYear,
            AvailableYears: availableYears,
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
            else if (dim == "category" && Guid.TryParse(dimensionId, out var catGuid))
            {
                var linkedIds = db.ActivityLinks
                    .Where(al => al.OwnerId == ownerId && al.TargetType == "time_category" && al.TargetId == catGuid)
                    .Select(al => al.ActivityId);
                query = query.Where(a => linkedIds.Contains(a.Id));
            }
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
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Date == selectedDate)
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

    private static DateOnly GetLocalToday(string timezoneId) =>
        GetLocalDate(DateTimeOffset.UtcNow, timezoneId);

    private static DateOnly GetLocalDate(DateTimeOffset utc, string timezoneId)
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
