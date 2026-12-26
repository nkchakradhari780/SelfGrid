using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Backend.Modules.Focus.Application;
using Backend.Modules.Focus.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Analytics.Application;

public sealed class TimeAnalyticsService(
    AppDbContext db,
    ITimeManagementService timeManagementService,
    IFocusService focusService) : ITimeAnalyticsService
{
    private sealed record IntervalSlice(
        Guid SourceId,
        string SourceType,
        string Title,
        Guid? CategoryId,
        string CategorySlug,
        string CategoryName,
        string CategoryColor,
        DateTimeOffset StartUtc,
        DateTimeOffset EndUtc,
        int Priority, // higher wins in disjoint primary allocation: 4=time_log, 3=focus, 2=workout, 1=sleep
        Guid? TaskId,
        Guid? ProjectId,
        Guid? SkillId,
        Guid? ScheduleBlockId,
        int Version);

    private sealed record CategoryMeta(Guid Id, string Slug, string Name, string Color);

    public async Task<TimeOverviewResponseDto> GetOverviewAsync(
        Guid ownerId, DateOnly date, string? zone, CancellationToken ct)
    {
        var audit = await GetDayAuditAsync(ownerId, date, zone, ct);
        return audit.Overview;
    }

    public async Task<DayAuditResponseDto> GetDayAuditAsync(
        Guid ownerId, DateOnly date, string? zone, CancellationToken ct)
    {
        var categoriesList = await timeManagementService.ListCategoriesAsync(ownerId, includeArchived: true, ct);
        var categories = categoriesList.ToDictionary(
            c => c.Id,
            c => new CategoryMeta(c.Id, c.Slug, c.Name, c.DisplayColor));
        var categoriesBySlug = categoriesList
            .GroupBy(c => c.Slug)
            .ToDictionary(g => g.Key, g => g.First());

        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == ownerId, ct);
        var tzId = !string.IsNullOrWhiteSpace(zone) ? zone.Trim() : (profile?.TimezoneId ?? "Asia/Kolkata");
        var tz = ResolveTimeZone(tzId);

        var (dayStartUtc, dayEndUtc) = GetLocalDayBoundsUtc(date, tz);
        var nowUtc = DateTimeOffset.UtcNow;
        var dayLengthMinutes = Math.Max(1, (int)Math.Round((dayEndUtc - dayStartUtc).TotalMinutes));

        var elapsedEndUtc = nowUtc <= dayStartUtc ? dayStartUtc : (nowUtc >= dayEndUtc ? dayEndUtc : nowUtc);
        var elapsedMinutes = Math.Clamp((int)Math.Round((elapsedEndUtc - dayStartUtc).TotalMinutes), 0, dayLengthMinutes);
        var futureMinutes = Math.Max(0, dayLengthMinutes - elapsedMinutes);

        var rawIntervals = await LoadDayIntervalsAsync(
            ownerId, dayStartUtc, dayEndUtc, categories, categoriesBySlug, ct);

        // Elapsed accounting uses union of intervals clipped to [dayStartUtc, elapsedEndUtc)
        var elapsedClipped = rawIntervals
            .Where(i => i.StartUtc < elapsedEndUtc && i.EndUtc > dayStartUtc)
            .Select(i => i with
            {
                StartUtc = i.StartUtc < dayStartUtc ? dayStartUtc : i.StartUtc,
                EndUtc = i.EndUtc > elapsedEndUtc ? elapsedEndUtc : i.EndUtc
            })
            .Where(i => i.EndUtc > i.StartUtc)
            .ToList();

        var mergedElapsed = MergeIntervals(elapsedClipped);
        var unionSeconds = mergedElapsed.Sum(m => (m.End - m.Start).TotalSeconds);
        var accountedElapsed = Math.Clamp((int)Math.Round(unionSeconds / 60.0), 0, elapsedMinutes);
        var unknownElapsed = Math.Max(0, elapsedMinutes - accountedElapsed);
        double? coverage = elapsedMinutes > 0 ? Math.Round((double)accountedElapsed / elapsedMinutes, 4) : null;

        var primaryAllocation = ComputePrimaryAllocation(elapsedClipped, accountedElapsed);

        // Detect overlaps across full-day actual intervals
        var overlaps = DetectOverlaps(rawIntervals);
        var overlappingSourceIds = overlaps.SelectMany(o => o.SourceIds).ToHashSet();

        var actualDtos = rawIntervals
            .OrderBy(i => i.StartUtc)
            .Select(i => new DayActualIntervalDto(
                i.SourceId,
                i.SourceType,
                i.Title,
                i.CategoryId,
                i.CategoryName,
                i.CategoryColor,
                i.StartUtc,
                i.EndUtc,
                ToLocalTimeOnly(i.StartUtc, tz),
                ToLocalTimeOnly(i.EndUtc, tz),
                Math.Max(1, (int)Math.Round((i.EndUtc - i.StartUtc).TotalMinutes)),
                i.TaskId,
                i.ProjectId,
                i.SkillId,
                i.ScheduleBlockId,
                overlappingSourceIds.Contains(i.SourceId),
                i.Version))
            .ToList();

        var gaps = ComputeGaps(dayStartUtc, elapsedEndUtc, mergedElapsed, tz);
        var untimedReports = await LoadUntimedReportsAsync(ownerId, date, tz, categories, ct);
        var untimedMinutes = untimedReports.Sum(u => u.DurationMinutes);

        var plannedBlocks = await LoadPlannedBlocksAsync(ownerId, date, tz, profile, rawIntervals, ct);
        var plannedMinutes = plannedBlocks.Sum(b => b.DurationMinutes);

        var activeSession = await focusService.GetActiveAsync(ownerId, ct);
        var isProvisional = activeSession is not null;
        var provisionalActiveMinutes = 0;
        if (activeSession is not null)
        {
            var activeSeconds = activeSession.Session.AccumulatedActiveSeconds;
            if (activeSession.Session.Status == "running" && activeSession.Session.LastResumedAtUtc.HasValue)
            {
                activeSeconds += Math.Max(0, (int)(nowUtc - activeSession.Session.LastResumedAtUtc.Value).TotalSeconds);
            }
            provisionalActiveMinutes = activeSeconds / 60;
        }

        // Budgets & targets for date
        var budgetsDto = await timeManagementService.ListBudgetsAsync(ownerId, "daily", date, ct);
        var byCategoryActual = primaryAllocation
            .Where(a => a.CategoryId.HasValue)
            .ToDictionary(a => a.CategoryId!.Value, a => a.Minutes);
        var untimedByCategory = untimedReports
            .Where(u => u.CategoryId.HasValue)
            .GroupBy(u => u.CategoryId!.Value)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.DurationMinutes));

        var targets = budgetsDto.Budgets.Select(b =>
        {
            byCategoryActual.TryGetValue(b.CategoryId, out var intervalMins);
            untimedByCategory.TryGetValue(b.CategoryId, out var untimedMins);
            var hasObservation = byCategoryActual.ContainsKey(b.CategoryId)
                                 || (b.CountsDurationOnly && untimedByCategory.ContainsKey(b.CategoryId));
            int? actualMins = hasObservation ? intervalMins + (b.CountsDurationOnly ? untimedMins : 0) : null;

            string status;
            if (!actualMins.HasValue)
            {
                status = "missing";
            }
            else if (b.Kind == "limit")
            {
                status = actualMins.Value <= b.Minutes ? "under" : "over";
            }
            else
            {
                status = actualMins.Value >= b.Minutes ? "met" : "under";
            }

            return new BudgetTargetStatusDto(
                b.Id,
                b.CategoryId,
                b.CategoryName,
                b.CategoryColor,
                b.Kind,
                b.Minutes,
                actualMins,
                status,
                b.CountsDurationOnly);
        }).ToList();

        var overview = new TimeOverviewResponseDto(
            date,
            tz.Id,
            "minutes",
            dayLengthMinutes,
            elapsedMinutes,
            accountedElapsed,
            unknownElapsed,
            futureMinutes,
            untimedMinutes,
            coverage,
            plannedMinutes,
            budgetsDto.Capacity.NetFlexibleMinutes,
            primaryAllocation,
            targets,
            isProvisional,
            provisionalActiveMinutes,
            nowUtc);

        return new DayAuditResponseDto(
            overview,
            plannedBlocks,
            actualDtos,
            gaps,
            overlaps,
            untimedReports,
            activeSession);
    }

    public async Task<TimeAnalyticsResponseDto> GetAnalyticsAsync(
        Guid ownerId, string period, DateOnly? from, DateOnly? to, Guid? categoryId, string? zone, CancellationToken ct)
    {
        var normalizedPeriod = string.IsNullOrWhiteSpace(period) ? "weekly" : period.Trim().ToLowerInvariant();
        if (normalizedPeriod is not ("daily" or "weekly" or "monthly" or "quarterly" or "yearly" or "custom"))
            throw new DomainException("Invalid period. Use daily, weekly, monthly, quarterly, yearly, or custom.");

        var categoriesList = await timeManagementService.ListCategoriesAsync(ownerId, includeArchived: true, ct);
        var categories = categoriesList.ToDictionary(
            c => c.Id,
            c => new CategoryMeta(c.Id, c.Slug, c.Name, c.DisplayColor));
        var categoriesBySlug = categoriesList
            .GroupBy(c => c.Slug)
            .ToDictionary(g => g.Key, g => g.First());

        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == ownerId, ct);
        var tzId = !string.IsNullOrWhiteSpace(zone) ? zone.Trim() : (profile?.TimezoneId ?? "Asia/Kolkata");
        var tz = ResolveTimeZone(tzId);
        var today = ToLocalDate(DateTimeOffset.UtcNow, tz);

        var (rangeStart, rangeEnd) = ResolvePeriodRange(normalizedPeriod, from, to, today);
        if (rangeEnd < rangeStart)
            throw new DomainException("'to' date must be on or after 'from' date.");
        if (rangeEnd.DayNumber - rangeStart.DayNumber > 366)
            throw new DomainException("Analytics date range cannot exceed 366 days.");

        var dayCount = rangeEnd.DayNumber - rangeStart.DayNumber + 1;
        var prevEnd = rangeStart.AddDays(-1);
        var prevStart = prevEnd.AddDays(-(dayCount - 1));

        var (totalElapsed, totalAccounted, totalUnknown, totalUntimed, focusMinutes, plannedMinutes, matchedActual, dailySeries, catMinutes) =
            await ComputeRangeMetricsAsync(ownerId, rangeStart, rangeEnd, categoryId, tz, profile, categories, categoriesBySlug, ct);

        int? prevAccounted = null;
        int? delta = null;
        if (dayCount <= 92)
        {
            var prev = await ComputeRangeMetricsAsync(
                ownerId, prevStart, prevEnd, categoryId, tz, profile, categories, categoriesBySlug, ct);
            prevAccounted = prev.Accounted;
            delta = totalAccounted - prev.Accounted;
        }

        double? coverage = totalElapsed > 0 ? Math.Round((double)totalAccounted / totalElapsed, 4) : null;
        var unscheduledActual = Math.Max(0, totalAccounted - matchedActual);

        var breakdown = catMinutes
            .OrderByDescending(kv => kv.Value)
            .Select(kv =>
            {
                categories.TryGetValue(kv.Key, out var meta);
                var share = totalAccounted > 0 ? Math.Round((kv.Value * 100.0) / totalAccounted, 1) : 0.0;
                return new PeriodCategoryBreakdownDto(
                    meta?.Id,
                    meta?.Name ?? "Other",
                    meta?.Color ?? "#6b7280",
                    kv.Value,
                    share,
                    null,
                    null);
            })
            .ToList();

        // Task estimated vs actual minutes for completed tasks due or completed inside range
        var (rangeStartUtc, _) = GetLocalDayBoundsUtc(rangeStart, tz);
        var (_, rangeEndUtc) = GetLocalDayBoundsUtc(rangeEnd, tz);
        var completedTasks = await db.Tasks
            .Where(t => t.OwnerId == ownerId
                        && t.Status == "completed"
                        && t.EstimatedMinutes.HasValue
                        && ((t.CompletedAtUtc.HasValue && t.CompletedAtUtc.Value >= rangeStartUtc && t.CompletedAtUtc.Value < rangeEndUtc)
                            || (t.DueDate.HasValue && t.DueDate.Value >= rangeStart && t.DueDate.Value <= rangeEnd)))
            .OrderByDescending(t => t.CompletedAtUtc ?? t.UpdatedAtUtc)
            .Take(20)
            .ToListAsync(ct);

        var taskIds = completedTasks.Select(t => t.Id).ToHashSet();
        var focusByTask = taskIds.Count == 0
            ? new Dictionary<Guid, int>()
            : (await db.FocusSessions
                .Where(f => f.OwnerId == ownerId && f.Status == "completed" && f.TaskId.HasValue && taskIds.Contains(f.TaskId.Value))
                .Select(f => new { TaskId = f.TaskId!.Value, f.AccumulatedActiveSeconds })
                .ToListAsync(ct))
                .GroupBy(x => x.TaskId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.AccumulatedActiveSeconds) / 60);

        var logByTask = taskIds.Count == 0
            ? new Dictionary<Guid, int>()
            : (await db.TimeLogs
                .Where(l => l.OwnerId == ownerId && !l.IsDeleted && l.TaskId.HasValue && taskIds.Contains(l.TaskId.Value))
                .Select(l => new { TaskId = l.TaskId!.Value, l.DurationSeconds })
                .ToListAsync(ct))
                .GroupBy(x => x.TaskId)
                .ToDictionary(g => g.Key, g => g.Sum(x => x.DurationSeconds) / 60);

        var estimates = completedTasks
            .Where(t => focusByTask.ContainsKey(t.Id) || logByTask.ContainsKey(t.Id))
            .Select(t =>
            {
                var est = t.EstimatedMinutes!.Value;
                var actual = focusByTask.GetValueOrDefault(t.Id) + logByTask.GetValueOrDefault(t.Id);
                return new TaskEstimateComparisonDto(t.Id, t.Title, est, actual, actual - est);
            })
            .ToList();

        var distractions = await db.DistractionLogs
            .Where(d => d.OwnerId == ownerId && d.LocalDate >= rangeStart && d.LocalDate <= rangeEnd)
            .ToListAsync(ct);
        var screenLogs = await db.ScreenTimeLogs
            .Where(s => s.OwnerId == ownerId && s.LocalDate >= rangeStart && s.LocalDate <= rangeEnd)
            .ToListAsync(ct);

        var distractionSummary = new TimeDistractionSummaryDto(
            distractions.Count,
            distractions.Sum(d => d.DurationMinutes ?? 0),
            screenLogs.Sum(s => s.Minutes),
            screenLogs.Where(s => s.IsIntentional).Sum(s => s.Minutes),
            screenLogs.Where(s => !s.IsIntentional).Sum(s => s.Minutes));

        return new TimeAnalyticsResponseDto(
            normalizedPeriod,
            rangeStart,
            rangeEnd,
            tz.Id,
            totalElapsed,
            totalAccounted,
            totalUnknown,
            coverage,
            totalUntimed,
            focusMinutes,
            plannedMinutes,
            matchedActual,
            unscheduledActual,
            prevAccounted,
            delta,
            breakdown,
            dailySeries,
            estimates,
            distractionSummary);
    }

    private async Task<(
        int Elapsed,
        int Accounted,
        int Unknown,
        int Untimed,
        int FocusMinutes,
        int PlannedMinutes,
        int MatchedActual,
        List<PeriodDailyPointDto> DailySeries,
        Dictionary<Guid, int> CategoryMinutes)> ComputeRangeMetricsAsync(
        Guid ownerId,
        DateOnly start,
        DateOnly end,
        Guid? filterCategoryId,
        TimeZoneInfo tz,
        Modules.Profiles.Domain.UserProfile? profile,
        Dictionary<Guid, CategoryMeta> categories,
        Dictionary<string, TimeCategory> categoriesBySlug,
        CancellationToken ct)
    {
        var (rangeStartUtc, _) = GetLocalDayBoundsUtc(start, tz);
        var (_, rangeEndUtc) = GetLocalDayBoundsUtc(end, tz);
        var nowUtc = DateTimeOffset.UtcNow;

        var allIntervals = await LoadDayIntervalsAsync(
            ownerId, rangeStartUtc, rangeEndUtc, categories, categoriesBySlug, ct);
        if (filterCategoryId.HasValue)
        {
            allIntervals = allIntervals.Where(i => i.CategoryId == filterCategoryId.Value).ToList();
        }

        var blocksByDate = (await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Date >= start && b.Date <= end)
            .ToListAsync(ct))
            .GroupBy(b => b.Date)
            .ToDictionary(g => g.Key, g => g.ToList());

        var untimedLogsByDate = (await db.TimeLogs
            .Where(l => l.OwnerId == ownerId
                        && !l.IsDeleted
                        && l.PrecisionMode == "DurationOnly"
                        && l.LocalDate >= start
                        && l.LocalDate <= end
                        && (!filterCategoryId.HasValue || l.PrimaryCategoryId == filterCategoryId.Value))
            .ToListAsync(ct))
            .GroupBy(l => l.LocalDate)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.DurationSeconds / 60));

        var screenByDate = (await db.ScreenTimeLogs
            .Where(s => s.OwnerId == ownerId && s.LocalDate >= start && s.LocalDate <= end)
            .ToListAsync(ct))
            .GroupBy(s => s.LocalDate)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.Minutes));

        int totalElapsed = 0, totalAccounted = 0, totalUnknown = 0, totalUntimed = 0;
        int totalFocus = 0, totalPlanned = 0, totalMatched = 0;
        var dailySeries = new List<PeriodDailyPointDto>();
        var catMinutes = new Dictionary<Guid, int>();

        for (var d = start; d <= end; d = d.AddDays(1))
        {
            var (dStart, dEnd) = GetLocalDayBoundsUtc(d, tz);
            var dLength = Math.Max(1, (int)Math.Round((dEnd - dStart).TotalMinutes));
            var elEnd = nowUtc <= dStart ? dStart : (nowUtc >= dEnd ? dEnd : nowUtc);
            var dElapsed = Math.Clamp((int)Math.Round((elEnd - dStart).TotalMinutes), 0, dLength);

            var dayElapsedSlices = allIntervals
                .Where(i => i.StartUtc < elEnd && i.EndUtc > dStart)
                .Select(i => i with
                {
                    StartUtc = i.StartUtc < dStart ? dStart : i.StartUtc,
                    EndUtc = i.EndUtc > elEnd ? elEnd : i.EndUtc
                })
                .Where(i => i.EndUtc > i.StartUtc)
                .ToList();

            var merged = MergeIntervals(dayElapsedSlices);
            var dAccounted = Math.Clamp((int)Math.Round(merged.Sum(m => (m.End - m.Start).TotalSeconds) / 60.0), 0, dElapsed);
            var dUnknown = Math.Max(0, dElapsed - dAccounted);
            var dUntimed = untimedLogsByDate.GetValueOrDefault(d, 0);

            var dFocusSlices = dayElapsedSlices.Where(i => i.SourceType == "focus_segment").ToList();
            var dFocus = (int)Math.Round(MergeIntervals(dFocusSlices).Sum(m => (m.End - m.Start).TotalSeconds) / 60.0);

            var dayBlocks = blocksByDate.GetValueOrDefault(d, []);
            var dPlanned = dayBlocks.Sum(b => Math.Max(0, (int)(b.EndTime.ToTimeSpan() - b.StartTime.ToTimeSpan()).TotalMinutes));
            var dMatched = dayElapsedSlices
                .Where(s => s.ScheduleBlockId.HasValue || (s.TaskId.HasValue && dayBlocks.Count > 0))
                .Sum(s => (int)Math.Round((s.EndUtc - s.StartUtc).TotalMinutes));

            var allocation = ComputePrimaryAllocation(dayElapsedSlices, dAccounted);
            foreach (var alloc in allocation)
            {
                if (!alloc.CategoryId.HasValue) continue;
                catMinutes[alloc.CategoryId.Value] = catMinutes.GetValueOrDefault(alloc.CategoryId.Value) + alloc.Minutes;
            }

            totalElapsed += dElapsed;
            totalAccounted += dAccounted;
            totalUnknown += dUnknown;
            totalUntimed += dUntimed;
            totalFocus += dFocus;
            totalPlanned += dPlanned;
            totalMatched += Math.Min(dPlanned, dMatched);

            dailySeries.Add(new PeriodDailyPointDto(
                d, dAccounted, dUnknown, dUntimed, dPlanned, dFocus, screenByDate.GetValueOrDefault(d, 0)));
        }

        return (totalElapsed, totalAccounted, totalUnknown, totalUntimed, totalFocus, totalPlanned, totalMatched, dailySeries, catMinutes);
    }

    private async Task<List<IntervalSlice>> LoadDayIntervalsAsync(
        Guid ownerId,
        DateTimeOffset windowStartUtc,
        DateTimeOffset windowEndUtc,
        Dictionary<Guid, CategoryMeta> categories,
        Dictionary<string, TimeCategory> categoriesBySlug,
        CancellationToken ct)
    {
        var result = new List<IntervalSlice>();

        var fallbackCat = categoriesBySlug.GetValueOrDefault("other");
        var focusCat = categoriesBySlug.GetValueOrDefault("personal_projects") ?? fallbackCat;
        var sleepCat = categoriesBySlug.GetValueOrDefault("sleep_recovery") ?? fallbackCat;
        var fitnessCat = categoriesBySlug.GetValueOrDefault("fitness_wellness") ?? fallbackCat;

        // 1. Manual Interval TimeLogs (highest priority = 4)
        var logs = await db.TimeLogs
            .Where(l => l.OwnerId == ownerId
                        && !l.IsDeleted
                        && l.PrecisionMode == "Interval"
                        && l.StartUtc != null
                        && l.EndUtc != null
                        && l.StartUtc < windowEndUtc
                        && l.EndUtc > windowStartUtc)
            .ToListAsync(ct);

        foreach (var l in logs)
        {
            var meta = l.PrimaryCategoryId.HasValue && categories.TryGetValue(l.PrimaryCategoryId.Value, out var m)
                ? m
                : (fallbackCat is null ? new CategoryMeta(Guid.Empty, "other", "Other", "#6b7280") : new CategoryMeta(fallbackCat.Id, fallbackCat.Slug, fallbackCat.Name, fallbackCat.DisplayColor));

            var start = l.StartUtc!.Value < windowStartUtc ? windowStartUtc : l.StartUtc.Value;
            var end = l.EndUtc!.Value > windowEndUtc ? windowEndUtc : l.EndUtc.Value;
            if (end <= start) continue;

            result.Add(new IntervalSlice(
                l.Id, "time_log", l.Title,
                meta.Id == Guid.Empty ? null : meta.Id, meta.Slug, meta.Name, meta.Color,
                start, end, 4, l.TaskId, l.ProjectId, l.SkillId, l.ScheduleBlockId, l.Version));
        }

        // 2. Completed FocusSession active segments (priority = 3)
        var completedSessions = await db.FocusSessions
            .Where(f => f.OwnerId == ownerId
                        && f.Status == "completed"
                        && f.StartedAtUtc < windowEndUtc
                        && (f.CompletedAtUtc ?? f.StartedAtUtc.AddSeconds(f.AccumulatedActiveSeconds)) > windowStartUtc)
            .ToListAsync(ct);

        var sessionIds = completedSessions.Select(s => s.Id).ToHashSet();
        var segmentsBySession = sessionIds.Count == 0
            ? new Dictionary<Guid, List<FocusSegment>>()
            : (await db.FocusSegments
                .Where(s => s.OwnerId == ownerId && sessionIds.Contains(s.FocusSessionId) && s.SegmentType == "active" && s.EndUtc != null)
                .ToListAsync(ct))
                .GroupBy(s => s.FocusSessionId)
                .ToDictionary(g => g.Key, g => g.ToList());

        foreach (var fs in completedSessions)
        {
            var meta = fs.PrimaryCategoryId.HasValue && categories.TryGetValue(fs.PrimaryCategoryId.Value, out var m)
                ? m
                : (focusCat is null ? new CategoryMeta(Guid.Empty, "focus", "Focus", "#4f46e5") : new CategoryMeta(focusCat.Id, focusCat.Slug, focusCat.Name, focusCat.DisplayColor));

            if (segmentsBySession.TryGetValue(fs.Id, out var segs) && segs.Count > 0)
            {
                foreach (var seg in segs)
                {
                    var s = seg.StartUtc < windowStartUtc ? windowStartUtc : seg.StartUtc;
                    var e = seg.EndUtc!.Value > windowEndUtc ? windowEndUtc : seg.EndUtc.Value;
                    if (e <= s) continue;
                    result.Add(new IntervalSlice(
                        fs.Id, "focus_segment", fs.Title,
                        meta.Id == Guid.Empty ? null : meta.Id, meta.Slug, meta.Name, meta.Color,
                        s, e, 3, fs.TaskId, fs.ProjectId, fs.SkillId, fs.ScheduleBlockId, fs.Version));
                }
            }
            else
            {
                var rawEnd = fs.CompletedAtUtc ?? fs.StartedAtUtc.AddSeconds(fs.AccumulatedActiveSeconds);
                var s = fs.StartedAtUtc < windowStartUtc ? windowStartUtc : fs.StartedAtUtc;
                var e = rawEnd > windowEndUtc ? windowEndUtc : rawEnd;
                if (e > s)
                {
                    result.Add(new IntervalSlice(
                        fs.Id, "focus_segment", fs.Title,
                        meta.Id == Guid.Empty ? null : meta.Id, meta.Slug, meta.Name, meta.Color,
                        s, e, 3, fs.TaskId, fs.ProjectId, fs.SkillId, fs.ScheduleBlockId, fs.Version));
                }
            }
        }

        // 3. Health Workouts (priority = 2)
        var workouts = await db.WorkoutLogs
            .Where(w => w.OwnerId == ownerId
                        && w.OccurredAtUtc < windowEndUtc
                        && w.OccurredAtUtc.AddMinutes(w.DurationMinutes) > windowStartUtc)
            .ToListAsync(ct);

        foreach (var w in workouts)
        {
            var s = w.OccurredAtUtc < windowStartUtc ? windowStartUtc : w.OccurredAtUtc;
            var rawEnd = w.OccurredAtUtc.AddMinutes(w.DurationMinutes);
            var e = rawEnd > windowEndUtc ? windowEndUtc : rawEnd;
            if (e <= s) continue;

            result.Add(new IntervalSlice(
                w.Id, "workout", $"Workout: {w.WorkoutType}",
                fitnessCat?.Id, fitnessCat?.Slug ?? "fitness_wellness", fitnessCat?.Name ?? "Fitness & wellness", fitnessCat?.DisplayColor ?? "#16a34a",
                s, e, 2, null, null, null, null, w.Version));
        }

        // 4. Health SleepLogs clipped to local day boundaries (priority = 1)
        var sleepLogs = await db.SleepLogs
            .Where(sl => sl.OwnerId == ownerId && sl.SleepStartUtc < windowEndUtc && sl.SleepEndUtc > windowStartUtc)
            .ToListAsync(ct);

        foreach (var sl in sleepLogs)
        {
            var s = sl.SleepStartUtc < windowStartUtc ? windowStartUtc : sl.SleepStartUtc;
            var e = sl.SleepEndUtc > windowEndUtc ? windowEndUtc : sl.SleepEndUtc;
            if (e <= s) continue;

            result.Add(new IntervalSlice(
                sl.Id, "sleep", "Sleep & recovery",
                sleepCat?.Id, sleepCat?.Slug ?? "sleep_recovery", sleepCat?.Name ?? "Sleep & recovery", sleepCat?.DisplayColor ?? "#0f766e",
                s, e, 1, null, null, null, null, sl.Version));
        }

        return result;
    }

    private async Task<List<UntimedReportDto>> LoadUntimedReportsAsync(
        Guid ownerId,
        DateOnly date,
        TimeZoneInfo tz,
        Dictionary<Guid, CategoryMeta> categories,
        CancellationToken ct)
    {
        var list = new List<UntimedReportDto>();

        var durationLogs = await db.TimeLogs
            .Where(l => l.OwnerId == ownerId && !l.IsDeleted && l.PrecisionMode == "DurationOnly" && l.LocalDate == date)
            .ToListAsync(ct);

        var linkedActivityIds = durationLogs
            .Where(l => l.SourceActivityId.HasValue)
            .Select(l => l.SourceActivityId!.Value)
            .ToHashSet();

        foreach (var l in durationLogs)
        {
            CategoryMeta? meta = l.PrimaryCategoryId.HasValue && categories.TryGetValue(l.PrimaryCategoryId.Value, out var m) ? m : null;
            list.Add(new UntimedReportDto(
                l.Id,
                "time_log",
                l.Title,
                meta?.Id,
                meta?.Name ?? "Other",
                Math.Max(1, l.DurationSeconds / 60),
                l.LifeArea));
        }

        // Also include module duration-only records (learning, projects, pro_dev, reading) that weren't produced via Focus/TimeLog
        var moduleActivities = await db.ActivityProjections
            .Where(a => a.OwnerId == ownerId
                        && a.LocalDate == date
                        && a.Status == "completed"
                        && a.DurationSeconds > 0
                        && a.SourceModule != "focus"
                        && a.SourceModule != "health")
            .ToListAsync(ct);

        foreach (var a in moduleActivities)
        {
            if (linkedActivityIds.Contains(a.Id)) continue;
            list.Add(new UntimedReportDto(
                a.SourceId,
                a.SourceType,
                a.Title,
                null,
                a.LifeArea,
                Math.Max(1, (a.DurationSeconds ?? 0) / 60),
                a.LifeArea));
        }

        return list;
    }

    private async Task<List<DayPlannedBlockDto>> LoadPlannedBlocksAsync(
        Guid ownerId,
        DateOnly date,
        TimeZoneInfo tz,
        Modules.Profiles.Domain.UserProfile? profile,
        List<IntervalSlice> actualIntervals,
        CancellationToken ct)
    {
        var blocks = new List<DayPlannedBlockDto>();

        if (profile is not null)
        {
            var workStartUtc = ToUtc(date, profile.WorkStartTime, tz);
            var workEndUtc = ToUtc(date, profile.WorkEndTime, tz);
            if (workEndUtc > workStartUtc)
            {
                blocks.Add(new DayPlannedBlockDto(
                    null, "Protected Work Window", "work",
                    workStartUtc, workEndUtc, profile.WorkStartTime, profile.WorkEndTime,
                    (int)(workEndUtc - workStartUtc).TotalMinutes, 0, true, "protected"));
            }

            if (profile.CommuteMinutes > 0)
            {
                var c1Start = workStartUtc.AddMinutes(-profile.CommuteMinutes);
                blocks.Add(new DayPlannedBlockDto(
                    null, "Morning Commute", "commute",
                    c1Start, workStartUtc, ToLocalTimeOnly(c1Start, tz), profile.WorkStartTime,
                    profile.CommuteMinutes, 0, true, "protected"));
                var c2End = workEndUtc.AddMinutes(profile.CommuteMinutes);
                blocks.Add(new DayPlannedBlockDto(
                    null, "Evening Commute", "commute",
                    workEndUtc, c2End, profile.WorkEndTime, ToLocalTimeOnly(c2End, tz),
                    profile.CommuteMinutes, 0, true, "protected"));
            }
        }

        var scheduleBlocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Date == date)
            .OrderBy(b => b.StartTime)
            .ToListAsync(ct);

        foreach (var sb in scheduleBlocks)
        {
            var sUtc = ToUtc(date, sb.StartTime, tz);
            var eUtc = ToUtc(date, sb.EndTime, tz);
            if (eUtc <= sUtc) continue;

            var matched = actualIntervals
                .Where(a => a.ScheduleBlockId == sb.Id || (a.StartUtc < eUtc && a.EndUtc > sUtc && string.Equals(a.Title, sb.Title, StringComparison.OrdinalIgnoreCase)))
                .Sum(a => (int)Math.Round(((a.EndUtc < eUtc ? a.EndUtc : eUtc) - (a.StartUtc > sUtc ? a.StartUtc : sUtc)).TotalMinutes));

            var blockDuration = Math.Max(0, (int)(eUtc - sUtc).TotalMinutes);
            var matchedMins = Math.Max(0, matched);
            var blockStatus = matchedMins >= blockDuration && blockDuration > 0
                ? "completed"
                : matchedMins > 0
                    ? "partial"
                    : "planned";

            blocks.Add(new DayPlannedBlockDto(
                sb.Id,
                sb.Title,
                sb.LifeArea,
                sUtc,
                eUtc,
                sb.StartTime,
                sb.EndTime,
                blockDuration,
                matchedMins,
                false,
                blockStatus));
        }

        return blocks.OrderBy(b => b.StartUtc).ToList();
    }

    private static List<(DateTimeOffset Start, DateTimeOffset End)> MergeIntervals(List<IntervalSlice> intervals)
    {
        if (intervals.Count == 0) return [];
        var sorted = intervals.OrderBy(i => i.StartUtc).ThenBy(i => i.EndUtc).ToList();
        var merged = new List<(DateTimeOffset Start, DateTimeOffset End)> { (sorted[0].StartUtc, sorted[0].EndUtc) };

        for (int i = 1; i < sorted.Count; i++)
        {
            var cur = sorted[i];
            var last = merged[^1];
            if (cur.StartUtc <= last.End)
            {
                merged[^1] = (last.Start, cur.EndUtc > last.End ? cur.EndUtc : last.End);
            }
            else
            {
                merged.Add((cur.StartUtc, cur.EndUtc));
            }
        }
        return merged;
    }

    private static List<CategoryAllocationDto> ComputePrimaryAllocation(
        List<IntervalSlice> intervals, int targetTotalMinutes)
    {
        if (intervals.Count == 0 || targetTotalMinutes <= 0) return [];

        var boundaries = intervals
            .SelectMany(i => new[] { i.StartUtc, i.EndUtc })
            .Distinct()
            .OrderBy(t => t)
            .ToList();

        var secondsByCat = new Dictionary<Guid, (string Slug, string Name, string Color, double Seconds)>();

        for (int idx = 0; idx < boundaries.Count - 1; idx++)
        {
            var t0 = boundaries[idx];
            var t1 = boundaries[idx + 1];
            if (t1 <= t0) continue;

            var winner = intervals
                .Where(i => i.StartUtc <= t0 && i.EndUtc >= t1)
                .OrderByDescending(i => i.Priority)
                .ThenByDescending(i => i.StartUtc)
                .FirstOrDefault();

            if (winner is null) continue;
            var key = winner.CategoryId ?? Guid.Empty;
            if (!secondsByCat.TryGetValue(key, out var cur))
            {
                cur = (winner.CategorySlug, winner.CategoryName, winner.CategoryColor, 0.0);
            }
            secondsByCat[key] = (cur.Slug, cur.Name, cur.Color, cur.Seconds + (t1 - t0).TotalSeconds);
        }

        var entries = secondsByCat
            .Select(kv => new
            {
                CatId = kv.Key == Guid.Empty ? (Guid?)null : kv.Key,
                kv.Value.Slug,
                kv.Value.Name,
                kv.Value.Color,
                Minutes = (int)Math.Round(kv.Value.Seconds / 60.0)
            })
            .Where(x => x.Minutes > 0)
            .OrderByDescending(x => x.Minutes)
            .ToList();

        // Reconcile rounding difference so Sum(PrimaryAllocation) == targetTotalMinutes
        var sum = entries.Sum(e => e.Minutes);
        if (entries.Count > 0 && sum != targetTotalMinutes)
        {
            var diff = targetTotalMinutes - sum;
            var first = entries[0];
            entries[0] = first with { Minutes = Math.Max(0, first.Minutes + diff) };
        }

        return entries.Select(e => new CategoryAllocationDto(
            e.CatId,
            e.Slug,
            e.Name,
            e.Color,
            e.Minutes,
            targetTotalMinutes > 0 ? Math.Round((e.Minutes * 100.0) / targetTotalMinutes, 1) : 0.0)).ToList();
    }

    private static List<UnknownGapDto> ComputeGaps(
        DateTimeOffset dayStartUtc,
        DateTimeOffset elapsedEndUtc,
        List<(DateTimeOffset Start, DateTimeOffset End)> mergedElapsed,
        TimeZoneInfo tz)
    {
        var gaps = new List<UnknownGapDto>();
        if (elapsedEndUtc <= dayStartUtc) return gaps;

        var cursor = dayStartUtc;
        foreach (var (mStart, mEnd) in mergedElapsed)
        {
            if (mStart > cursor)
            {
                var mins = (int)Math.Floor((mStart - cursor).TotalMinutes);
                if (mins >= 1)
                {
                    gaps.Add(new UnknownGapDto(cursor, mStart, ToLocalTimeOnly(cursor, tz), ToLocalTimeOnly(mStart, tz), mins));
                }
            }
            if (mEnd > cursor) cursor = mEnd;
        }

        if (elapsedEndUtc > cursor)
        {
            var mins = (int)Math.Floor((elapsedEndUtc - cursor).TotalMinutes);
            if (mins >= 1)
            {
                gaps.Add(new UnknownGapDto(cursor, elapsedEndUtc, ToLocalTimeOnly(cursor, tz), ToLocalTimeOnly(elapsedEndUtc, tz), mins));
            }
        }

        return gaps;
    }

    private static List<TimeOverlapDto> DetectOverlaps(List<IntervalSlice> intervals)
    {
        var overlaps = new List<TimeOverlapDto>();
        var sorted = intervals.OrderBy(i => i.StartUtc).ToList();

        for (int i = 0; i < sorted.Count; i++)
        {
            for (int j = i + 1; j < sorted.Count; j++)
            {
                if (sorted[j].StartUtc >= sorted[i].EndUtc) break;
                if (sorted[i].SourceId == sorted[j].SourceId) continue;

                var oStart = sorted[j].StartUtc;
                var oEnd = sorted[i].EndUtc < sorted[j].EndUtc ? sorted[i].EndUtc : sorted[j].EndUtc;
                var mins = (int)Math.Round((oEnd - oStart).TotalMinutes);
                if (mins >= 1)
                {
                    overlaps.Add(new TimeOverlapDto(oStart, oEnd, mins, [sorted[i].SourceId, sorted[j].SourceId]));
                }
            }
        }

        return overlaps;
    }

    private static (DateOnly Start, DateOnly End) ResolvePeriodRange(
        string period, DateOnly? from, DateOnly? to, DateOnly today)
    {
        if (from.HasValue && to.HasValue) return (from.Value, to.Value);

        return period switch
        {
            "daily" => (from ?? today, to ?? today),
            "weekly" => (from ?? today.AddDays(-6), to ?? today),
            "monthly" => (from ?? new DateOnly(today.Year, today.Month, 1), to ?? today),
            "quarterly" => (from ?? today.AddDays(-89), to ?? today),
            "yearly" => (from ?? new DateOnly(today.Year, 1, 1), to ?? today),
            _ => (from ?? today.AddDays(-6), to ?? today)
        };
    }

    private static TimeZoneInfo ResolveTimeZone(string timezoneId)
    {
        try
        {
            return TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
        }
        catch (TimeZoneNotFoundException)
        {
            return TimeZoneInfo.Utc;
        }
    }

    private static (DateTimeOffset StartUtc, DateTimeOffset EndUtc) GetLocalDayBoundsUtc(DateOnly date, TimeZoneInfo tz)
    {
        var localStart = date.ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        while (tz.IsInvalidTime(localStart)) localStart = localStart.AddMinutes(1);

        var localNext = date.AddDays(1).ToDateTime(TimeOnly.MinValue, DateTimeKind.Unspecified);
        while (tz.IsInvalidTime(localNext)) localNext = localNext.AddMinutes(1);

        return (
            new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localStart, tz), TimeSpan.Zero),
            new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(localNext, tz), TimeSpan.Zero));
    }

    private static DateTimeOffset ToUtc(DateOnly date, TimeOnly time, TimeZoneInfo tz)
    {
        var local = date.ToDateTime(time, DateTimeKind.Unspecified);
        while (tz.IsInvalidTime(local)) local = local.AddMinutes(1);
        return new DateTimeOffset(TimeZoneInfo.ConvertTimeToUtc(local, tz), TimeSpan.Zero);
    }

    private static TimeOnly ToLocalTimeOnly(DateTimeOffset utc, TimeZoneInfo tz) =>
        TimeOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, tz).DateTime);

    private static DateOnly ToLocalDate(DateTimeOffset utc, TimeZoneInfo tz) =>
        DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, tz).DateTime);
}
