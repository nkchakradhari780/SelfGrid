using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Focus.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Focus.Application;

public sealed class TimeManagementService(AppDbContext db, IActivityService activityService) : ITimeManagementService
{
    private static readonly (string Slug, string Name, string LifeArea, string Color, int Order)[] DefaultCategories =
    [
        ("essential_commitments", "Essential commitments", "work", "#334155", 1),
        ("commute", "Commute", "work", "#64748b", 2),
        ("technical_learning", "Technical learning", "learning", "#4f46e5", 3),
        ("personal_projects", "Personal projects", "projects", "#7c3aed", 4),
        ("communication_career", "Communication & career", "communication", "#0284c7", 5),
        ("fitness_wellness", "Fitness & wellness", "health", "#16a34a", 6),
        ("sleep_recovery", "Sleep & recovery", "health", "#0f766e", 7),
        ("food_personal_care", "Food & personal care", "health", "#65a30d", 8),
        ("household", "Household responsibilities", "personal", "#d97706", 9),
        ("reading_reflection", "Reading & reflection", "reflection", "#9333ea", 10),
        ("money_management", "Money management", "finance", "#059669", 11),
        ("relationships_leisure", "Relationships & leisure", "personal", "#ec4899", 12),
        ("digital_activity", "Digital activity", "digital", "#dc2626", 13),
        ("other", "Other / unclassified", "general", "#6b7280", 14)
    ];

    private static readonly HashSet<string> FixedCommitmentSlugs =
    [
        "essential_commitments",
        "commute",
        "sleep_recovery"
    ];

    public async Task<IReadOnlyList<TimeCategory>> ListCategoriesAsync(Guid ownerId, bool includeArchived, CancellationToken ct)
    {
        await EnsureDefaultCategoriesAsync(ownerId, ct);
        var query = db.TimeCategories.Where(c => c.OwnerId == ownerId);
        if (!includeArchived) query = query.Where(c => !c.IsArchived);
        return await query.OrderBy(c => c.SortOrder).ThenBy(c => c.Name).ToListAsync(ct);
    }

    public async Task<TimeCategory> CreateCategoryAsync(Guid ownerId, CreateTimeCategoryRequest request, CancellationToken ct)
    {
        await EnsureDefaultCategoriesAsync(ownerId, ct);

        if (request.ParentId.HasValue)
        {
            var parentExists = await db.TimeCategories.AnyAsync(
                c => c.Id == request.ParentId.Value && c.OwnerId == ownerId && !c.IsArchived, ct);
            if (!parentExists) throw new KeyNotFoundException("Parent category not found.");
        }

        var baseSlug = Slugify(request.Name);
        var slug = baseSlug;
        var suffix = 2;
        while (await db.TimeCategories.AnyAsync(c => c.OwnerId == ownerId && c.Slug == slug, ct))
        {
            slug = $"{baseSlug}_{suffix++}";
        }

        var cat = new TimeCategory
        {
            OwnerId = ownerId,
            ParentId = request.ParentId,
            Slug = slug,
            Name = request.Name.Trim(),
            LifeArea = string.IsNullOrWhiteSpace(request.LifeArea) ? "general" : request.LifeArea.Trim().ToLowerInvariant(),
            DisplayColor = string.IsNullOrWhiteSpace(request.DisplayColor) ? "#6366f1" : request.DisplayColor.Trim(),
            IsSystem = false,
            IsPrivate = request.IsPrivate,
            SortOrder = request.SortOrder
        };
        db.TimeCategories.Add(cat);
        await db.SaveChangesAsync(ct);
        return cat;
    }

    public async Task<TimeCategory> UpdateCategoryAsync(
        Guid ownerId, Guid categoryId, UpdateTimeCategoryRequest request, CancellationToken ct)
    {
        var cat = await db.TimeCategories.FirstOrDefaultAsync(c => c.Id == categoryId && c.OwnerId == ownerId, ct)
                  ?? throw new KeyNotFoundException("Time category not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != cat.Version)
            throw new ConcurrencyException("Time category version mismatch.");

        if (request.ClearParent)
        {
            cat.ParentId = null;
        }
        else if (request.ParentId.HasValue)
        {
            if (request.ParentId.Value == cat.Id)
                throw new DomainException("Category cannot be its own parent.");

            var allCats = await db.TimeCategories.Where(c => c.OwnerId == ownerId).ToListAsync(ct);
            var parentMap = allCats.ToDictionary(c => c.Id, c => c.ParentId);
            if (!parentMap.ContainsKey(request.ParentId.Value))
                throw new KeyNotFoundException("Parent category not found.");

            // Walk upward from proposed parent to ensure no cycle
            Guid? cursor = request.ParentId.Value;
            var guard = 0;
            while (cursor.HasValue && guard++ < 50)
            {
                if (cursor.Value == cat.Id)
                    throw new DomainException("Category hierarchy cannot contain cycles.");
                cursor = parentMap.TryGetValue(cursor.Value, out var nextParent) ? nextParent : null;
            }
            cat.ParentId = request.ParentId.Value;
        }

        if (!string.IsNullOrWhiteSpace(request.Name)) cat.Name = request.Name.Trim();
        if (!string.IsNullOrWhiteSpace(request.LifeArea)) cat.LifeArea = request.LifeArea.Trim().ToLowerInvariant();
        if (!string.IsNullOrWhiteSpace(request.DisplayColor)) cat.DisplayColor = request.DisplayColor.Trim();
        if (request.IsPrivate.HasValue) cat.IsPrivate = request.IsPrivate.Value;
        if (request.IsArchived.HasValue) cat.IsArchived = request.IsArchived.Value;

        cat.UpdatedAtUtc = DateTimeOffset.UtcNow;
        cat.Version++;
        await db.SaveChangesAsync(ct);
        return cat;
    }

    public async Task<TimeBudgetsResponseDto> ListBudgetsAsync(
        Guid ownerId, string periodType, DateOnly? anchorDate, CancellationToken ct)
    {
        await EnsureDefaultCategoriesAsync(ownerId, ct);

        var period = string.IsNullOrWhiteSpace(periodType) ? "daily" : periodType.Trim().ToLowerInvariant();
        if (period is not ("daily" or "weekly" or "monthly"))
            throw new DomainException("PeriodType must be daily, weekly, or monthly.");

        var (tz, profile) = await GetProfileInfoAsync(ownerId, ct);
        var anchor = anchorDate ?? GetLocalToday(tz);

        var categories = await db.TimeCategories
            .Where(c => c.OwnerId == ownerId)
            .ToDictionaryAsync(c => c.Id, ct);

        var activeBudgets = await db.TimeBudgetVersions
            .Where(b => b.OwnerId == ownerId
                        && b.PeriodType == period
                        && !b.IsArchived
                        && b.EffectiveFrom <= anchor
                        && (b.EffectiveTo == null || b.EffectiveTo >= anchor))
            .OrderByDescending(b => b.EffectiveFrom)
            .ThenByDescending(b => b.CreatedAtUtc)
            .ToListAsync(ct);

        // Keep latest effective budget per CategoryId + Kind
        var latestBudgets = activeBudgets
            .GroupBy(b => (b.CategoryId, b.Kind))
            .Select(g => g.First())
            .Select(b =>
            {
                categories.TryGetValue(b.CategoryId, out var cat);
                return new TimeBudgetDto(
                    b.Id,
                    b.CategoryId,
                    cat?.Name ?? "Category",
                    cat?.DisplayColor ?? "#6366f1",
                    b.PeriodType,
                    b.Kind,
                    b.Minutes,
                    b.EffectiveFrom,
                    b.EffectiveTo,
                    b.CountsDurationOnly,
                    b.Version);
            })
            .OrderBy(b => b.CategoryName)
            .ToList();

        var daysMultiplier = period switch
        {
            "weekly" => 7,
            "monthly" => DateTime.DaysInMonth(anchor.Year, anchor.Month),
            _ => 1
        };

        var dailyWorkAndCommute = profile is null
            ? 540
            : Math.Max(0, (int)(profile.WorkEndTime.ToTimeSpan() - profile.WorkStartTime.ToTimeSpan()).TotalMinutes)
              + (profile.CommuteMinutes * 2);
        var dailySleep = profile?.SleepTargetMinutes ?? 480;

        var gross = 1440 * daysMultiplier;
        var reservedWork = dailyWorkAndCommute * daysMultiplier;
        var reservedSleep = dailySleep * daysMultiplier;
        var netFlexible = Math.Max(0, gross - reservedWork - reservedSleep);

        var allocatedFlexible = latestBudgets
            .Where(b => b.Kind == "target")
            .Where(b => categories.TryGetValue(b.CategoryId, out var c) && !FixedCommitmentSlugs.Contains(c.Slug))
            .Sum(b => b.Minutes);

        var capacity = new TimeCapacitySummaryDto(
            gross,
            reservedWork,
            reservedSleep,
            netFlexible,
            allocatedFlexible,
            allocatedFlexible > netFlexible);

        return new TimeBudgetsResponseDto(period, anchor, capacity, latestBudgets);
    }

    public async Task<TimeBudgetVersion> UpsertBudgetAsync(
        Guid ownerId, UpsertTimeBudgetRequest request, CancellationToken ct)
    {
        await EnsureDefaultCategoriesAsync(ownerId, ct);

        var catExists = await db.TimeCategories.AnyAsync(c => c.Id == request.CategoryId && c.OwnerId == ownerId, ct);
        if (!catExists) throw new KeyNotFoundException("Time category not found.");

        var period = request.PeriodType.Trim().ToLowerInvariant();
        if (period is not ("daily" or "weekly" or "monthly"))
            throw new DomainException("PeriodType must be daily, weekly, or monthly.");

        var kind = request.Kind.Trim().ToLowerInvariant();
        if (kind is not ("target" or "limit"))
            throw new DomainException("Kind must be target or limit.");

        if (request.EffectiveTo.HasValue && request.EffectiveTo.Value < request.EffectiveFrom)
            throw new DomainException("EffectiveTo must be on or after EffectiveFrom.");

        var (tz, _) = await GetProfileInfoAsync(ownerId, ct);
        var effectiveFrom = request.EffectiveFrom ?? GetLocalToday(tz);

        var existingSameDate = await db.TimeBudgetVersions.FirstOrDefaultAsync(
            b => b.OwnerId == ownerId
                 && b.CategoryId == request.CategoryId
                 && b.PeriodType == period
                 && b.Kind == kind
                 && b.EffectiveFrom == effectiveFrom
                 && !b.IsArchived,
            ct);

        if (existingSameDate is not null)
        {
            if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != existingSameDate.Version)
                throw new ConcurrencyException("Budget version mismatch.");

            existingSameDate.Minutes = request.Minutes;
            existingSameDate.EffectiveTo = request.EffectiveTo;
            existingSameDate.CountsDurationOnly = request.CountsDurationOnly;
            existingSameDate.UpdatedAtUtc = DateTimeOffset.UtcNow;
            existingSameDate.Version++;
            await db.SaveChangesAsync(ct);
            return existingSameDate;
        }

        // Cap prior active open-ended budget versions prospectively
        var priorOpen = await db.TimeBudgetVersions
            .Where(b => b.OwnerId == ownerId
                        && b.CategoryId == request.CategoryId
                        && b.PeriodType == period
                        && b.Kind == kind
                        && !b.IsArchived
                        && b.EffectiveFrom < effectiveFrom
                        && b.EffectiveTo == null)
            .ToListAsync(ct);
        foreach (var prev in priorOpen)
        {
            prev.EffectiveTo = effectiveFrom.AddDays(-1);
            prev.UpdatedAtUtc = DateTimeOffset.UtcNow;
            prev.Version++;
        }

        var budget = new TimeBudgetVersion
        {
            OwnerId = ownerId,
            CategoryId = request.CategoryId,
            PeriodType = period,
            Kind = kind,
            Minutes = request.Minutes,
            EffectiveFrom = effectiveFrom,
            EffectiveTo = request.EffectiveTo,
            CountsDurationOnly = request.CountsDurationOnly
        };
        db.TimeBudgetVersions.Add(budget);
        await db.SaveChangesAsync(ct);
        return budget;
    }

    public async Task<IReadOnlyList<TimeLog>> ListLogsAsync(
        Guid ownerId,
        DateOnly? from,
        DateOnly? to,
        Guid? categoryId,
        string? precisionMode,
        int limit,
        int offset,
        CancellationToken ct)
    {
        var query = db.TimeLogs.Where(l => l.OwnerId == ownerId && !l.IsDeleted);
        if (from.HasValue) query = query.Where(l => l.LocalDate >= from.Value);
        if (to.HasValue) query = query.Where(l => l.LocalDate <= to.Value);
        if (categoryId.HasValue) query = query.Where(l => l.PrimaryCategoryId == categoryId.Value);
        if (!string.IsNullOrWhiteSpace(precisionMode))
            query = query.Where(l => l.PrecisionMode == precisionMode.Trim());

        return await query
            .OrderByDescending(l => l.LocalDate)
            .ThenByDescending(l => l.StartUtc ?? l.CreatedAtUtc)
            .Skip(Math.Max(0, offset))
            .Take(Math.Clamp(limit, 1, 200))
            .ToListAsync(ct);
    }

    public async Task<TimeLogResultDto> CreateLogAsync(Guid ownerId, CreateTimeLogRequest request, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(request.ClientId))
        {
            var existing = await db.TimeLogs.FirstOrDefaultAsync(
                l => l.OwnerId == ownerId && l.ClientId == request.ClientId.Trim() && !l.IsDeleted, ct);
            if (existing is not null)
                return new TimeLogResultDto(existing, false, []);
        }

        await EnsureDefaultCategoriesAsync(ownerId, ct);
        var (tz, _) = await GetProfileInfoAsync(ownerId, ct);
        var today = GetLocalToday(tz);
        var now = DateTimeOffset.UtcNow;

        var category = await ResolveCategoryAsync(ownerId, request.PrimaryCategoryId, ct);
        var mode = NormalizePrecisionMode(request.PrecisionMode);

        DateTimeOffset? startUtc = null;
        DateTimeOffset? endUtc = null;
        DateOnly localDate;
        int durationSeconds;
        var overlappingIds = new List<Guid>();

        if (mode == "Interval")
        {
            if (!request.StartUtc.HasValue || !request.EndUtc.HasValue)
                throw new DomainException("StartUtc and EndUtc are required for Interval logs.");

            startUtc = request.StartUtc.Value;
            endUtc = request.EndUtc.Value;
            ValidateInterval(startUtc.Value, endUtc.Value, now);

            durationSeconds = (int)(endUtc.Value - startUtc.Value).TotalSeconds;
            localDate = ToLocalDate(startUtc.Value, tz);
            overlappingIds = await FindOverlappingLogIdsAsync(ownerId, null, startUtc.Value, endUtc.Value, ct);
        }
        else
        {
            if (!request.DurationMinutes.HasValue || request.DurationMinutes.Value < 1)
                throw new DomainException("DurationMinutes (1..1440) is required for DurationOnly logs.");

            localDate = request.LocalDate ?? today;
            if (localDate > today)
                throw new DomainException("Cannot log actual time for a future date.");

            durationSeconds = request.DurationMinutes.Value * 60;
        }

        var log = new TimeLog
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            PrecisionMode = mode,
            StartUtc = startUtc,
            EndUtc = endUtc,
            LocalDate = localDate,
            TimezoneAtOccurrence = tz,
            DurationSeconds = durationSeconds,
            PrimaryCategoryId = category.Id,
            LifeArea = category.LifeArea,
            Source = string.IsNullOrWhiteSpace(request.Source) ? "manual" : request.Source.Trim().ToLowerInvariant(),
            SourceActivityId = request.SourceActivityId,
            TaskId = request.TaskId,
            ProjectId = request.ProjectId,
            SkillId = request.SkillId,
            ScheduleBlockId = request.ScheduleBlockId,
            ClientId = request.ClientId?.Trim(),
            Notes = request.Notes?.Trim(),
            IsOverlapResolved = overlappingIds.Count == 0
        };
        db.TimeLogs.Add(log);

        await SyncLogToActivityAsync(log, category.IsPrivate, ct);
        await db.SaveChangesAsync(ct);

        return new TimeLogResultDto(log, overlappingIds.Count > 0, overlappingIds);
    }

    public async Task<TimeLogResultDto> UpdateLogAsync(
        Guid ownerId, Guid logId, UpdateTimeLogRequest request, CancellationToken ct)
    {
        var log = await db.TimeLogs.FirstOrDefaultAsync(l => l.Id == logId && l.OwnerId == ownerId && !l.IsDeleted, ct)
                  ?? throw new KeyNotFoundException("Time log not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != log.Version)
            throw new ConcurrencyException("Time log version mismatch.");

        var (tz, _) = await GetProfileInfoAsync(ownerId, ct);
        var today = GetLocalToday(tz);
        var now = DateTimeOffset.UtcNow;

        if (!string.IsNullOrWhiteSpace(request.Title)) log.Title = request.Title.Trim();
        if (request.Notes is not null) log.Notes = request.Notes.Trim();
        if (request.TaskId.HasValue) log.TaskId = request.TaskId;
        if (request.ProjectId.HasValue) log.ProjectId = request.ProjectId;
        if (request.SkillId.HasValue) log.SkillId = request.SkillId;

        bool isPrivate = false;
        if (request.PrimaryCategoryId.HasValue)
        {
            var cat = await ResolveCategoryAsync(ownerId, request.PrimaryCategoryId, ct);
            log.PrimaryCategoryId = cat.Id;
            log.LifeArea = cat.LifeArea;
            isPrivate = cat.IsPrivate;
        }
        else if (log.PrimaryCategoryId.HasValue)
        {
            isPrivate = await db.TimeCategories
                .Where(c => c.Id == log.PrimaryCategoryId.Value && c.OwnerId == ownerId)
                .Select(c => c.IsPrivate)
                .FirstOrDefaultAsync(ct);
        }

        var overlappingIds = new List<Guid>();
        if (log.PrecisionMode == "Interval")
        {
            var start = request.StartUtc ?? log.StartUtc ?? throw new DomainException("Missing StartUtc.");
            var end = request.EndUtc ?? log.EndUtc ?? throw new DomainException("Missing EndUtc.");
            ValidateInterval(start, end, now);
            log.StartUtc = start;
            log.EndUtc = end;
            log.DurationSeconds = (int)(end - start).TotalSeconds;
            log.LocalDate = ToLocalDate(start, log.TimezoneAtOccurrence);
            overlappingIds = await FindOverlappingLogIdsAsync(ownerId, log.Id, start, end, ct);
            log.IsOverlapResolved = overlappingIds.Count == 0;
        }
        else
        {
            if (request.LocalDate.HasValue)
            {
                if (request.LocalDate.Value > today)
                    throw new DomainException("Cannot move actual time to a future date.");
                log.LocalDate = request.LocalDate.Value;
            }
            if (request.DurationMinutes.HasValue)
                log.DurationSeconds = request.DurationMinutes.Value * 60;
        }

        log.UpdatedAtUtc = now;
        log.Version++;

        await SyncLogToActivityAsync(log, isPrivate, ct);
        await db.SaveChangesAsync(ct);

        return new TimeLogResultDto(log, overlappingIds.Count > 0, overlappingIds);
    }

    public async Task DeleteLogAsync(Guid ownerId, Guid logId, int? expectedVersion, CancellationToken ct)
    {
        var log = await db.TimeLogs.FirstOrDefaultAsync(l => l.Id == logId && l.OwnerId == ownerId && !l.IsDeleted, ct)
                  ?? throw new KeyNotFoundException("Time log not found.");

        if (expectedVersion.HasValue && expectedVersion.Value != log.Version)
            throw new ConcurrencyException("Time log version mismatch.");

        log.IsDeleted = true;
        log.UpdatedAtUtc = DateTimeOffset.UtcNow;
        log.Version++;

        if (!log.SourceActivityId.HasValue)
        {
            await activityService.UpsertAsync(new UpsertActivityCommand(
                OwnerId: ownerId,
                SourceModule: "focus",
                SourceType: "time_log",
                SourceId: log.Id,
                OccurrenceId: null,
                SourceVersion: log.Version,
                ActivityKind: "time_log_deleted",
                LifeArea: log.LifeArea,
                Title: log.Title,
                OccurredAtUtc: log.StartUtc ?? log.UpdatedAtUtc,
                TimezoneId: log.TimezoneAtOccurrence,
                DurationSeconds: 0,
                Status: "cancelled",
                Visibility: "hidden"), ct);
        }

        await db.SaveChangesAsync(ct);
    }

    public async Task<TimeLogResultDto> ResolveOverlapAsync(
        Guid ownerId, Guid logId, ResolveTimeLogOverlapRequest request, CancellationToken ct)
    {
        var updated = await UpdateLogAsync(ownerId, logId, new UpdateTimeLogRequest(
            StartUtc: request.StartUtc,
            EndUtc: request.EndUtc,
            ExpectedVersion: request.ExpectedVersion), ct);
        return updated;
    }

    public async Task<IReadOnlyList<DistractionLog>> ListDistractionsAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, CancellationToken ct)
    {
        var query = db.DistractionLogs.Where(d => d.OwnerId == ownerId);
        if (from.HasValue) query = query.Where(d => d.LocalDate >= from.Value);
        if (to.HasValue) query = query.Where(d => d.LocalDate <= to.Value);
        return await query.OrderByDescending(d => d.OccurredAtUtc).Take(100).ToListAsync(ct);
    }

    public async Task<DistractionLog> LogDistractionAsync(
        Guid ownerId, LogDistractionRequest request, CancellationToken ct)
    {
        var (tz, _) = await GetProfileInfoAsync(ownerId, ct);
        var today = GetLocalToday(tz);
        var localDate = request.LocalDate ?? today;
        if (localDate > today)
            throw new DomainException("Cannot log distractions for a future date.");

        var item = new DistractionLog
        {
            OwnerId = ownerId,
            FocusSessionId = request.FocusSessionId,
            LocalDate = localDate,
            Trigger = request.Trigger.Trim(),
            Category = string.IsNullOrWhiteSpace(request.Category) ? "interruption" : request.Category.Trim().ToLowerInvariant(),
            DurationMinutes = request.DurationMinutes,
            Notes = request.Notes?.Trim()
        };
        db.DistractionLogs.Add(item);
        await db.SaveChangesAsync(ct);
        return item;
    }

    public async Task<IReadOnlyList<ScreenTimeLog>> ListScreenTimeAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, CancellationToken ct)
    {
        var query = db.ScreenTimeLogs.Where(s => s.OwnerId == ownerId);
        if (from.HasValue) query = query.Where(s => s.LocalDate >= from.Value);
        if (to.HasValue) query = query.Where(s => s.LocalDate <= to.Value);
        return await query.OrderByDescending(s => s.LocalDate).ThenByDescending(s => s.CreatedAtUtc).Take(100).ToListAsync(ct);
    }

    public async Task<ScreenTimeLog> LogScreenTimeAsync(
        Guid ownerId, LogScreenTimeRequest request, CancellationToken ct)
    {
        var (tz, _) = await GetProfileInfoAsync(ownerId, ct);
        var today = GetLocalToday(tz);
        if (request.LocalDate > today)
            throw new DomainException("Cannot log screen time for a future date.");

        if (request.StartUtc.HasValue && request.EndUtc.HasValue && request.EndUtc.Value <= request.StartUtc.Value)
            throw new DomainException("EndUtc must be after StartUtc.");

        var item = new ScreenTimeLog
        {
            OwnerId = ownerId,
            LocalDate = request.LocalDate,
            AppOrCategory = request.AppOrCategory.Trim(),
            Minutes = request.Minutes,
            IsIntentional = request.IsIntentional,
            Source = "manual",
            StartUtc = request.StartUtc,
            EndUtc = request.EndUtc,
            Notes = request.Notes?.Trim()
        };
        db.ScreenTimeLogs.Add(item);
        await db.SaveChangesAsync(ct);
        return item;
    }

    private async Task EnsureDefaultCategoriesAsync(Guid ownerId, CancellationToken ct)
    {
        var any = await db.TimeCategories.AnyAsync(c => c.OwnerId == ownerId, ct);
        if (any) return;

        foreach (var (slug, name, area, color, order) in DefaultCategories)
        {
            db.TimeCategories.Add(new TimeCategory
            {
                OwnerId = ownerId,
                Slug = slug,
                Name = name,
                LifeArea = area,
                DisplayColor = color,
                IsSystem = true,
                SortOrder = order
            });
        }
        await db.SaveChangesAsync(ct);
    }

    private async Task<TimeCategory> ResolveCategoryAsync(Guid ownerId, Guid? categoryId, CancellationToken ct)
    {
        if (categoryId.HasValue)
        {
            return await db.TimeCategories.FirstOrDefaultAsync(c => c.Id == categoryId.Value && c.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Time category not found.");
        }

        return await db.TimeCategories.FirstOrDefaultAsync(c => c.OwnerId == ownerId && c.Slug == "other", ct)
               ?? await db.TimeCategories.FirstAsync(c => c.OwnerId == ownerId, ct);
    }

    private async Task<List<Guid>> FindOverlappingLogIdsAsync(
        Guid ownerId, Guid? excludeLogId, DateTimeOffset startUtc, DateTimeOffset endUtc, CancellationToken ct)
    {
        return await db.TimeLogs
            .Where(l => l.OwnerId == ownerId
                        && !l.IsDeleted
                        && l.PrecisionMode == "Interval"
                        && l.Id != excludeLogId
                        && l.StartUtc != null
                        && l.EndUtc != null
                        && l.StartUtc < endUtc
                        && l.EndUtc > startUtc)
            .Select(l => l.Id)
            .ToListAsync(ct);
    }

    private async Task SyncLogToActivityAsync(TimeLog log, bool isPrivate, CancellationToken ct)
    {
        if (log.SourceActivityId.HasValue)
        {
            // Link attribution without creating duplicate canonical duration
            var existingActivity = await db.ActivityProjections.FirstOrDefaultAsync(
                a => a.Id == log.SourceActivityId.Value && a.OwnerId == log.OwnerId, ct);
            if (existingActivity is not null && log.PrimaryCategoryId.HasValue)
            {
                var linked = await db.ActivityLinks.AnyAsync(
                    al => al.OwnerId == log.OwnerId
                          && al.ActivityId == existingActivity.Id
                          && al.TargetType == "time_category"
                          && al.TargetId == log.PrimaryCategoryId.Value,
                    ct);
                if (!linked)
                {
                    db.ActivityLinks.Add(new Modules.Analytics.Domain.ActivityLink
                    {
                        OwnerId = log.OwnerId,
                        ActivityId = existingActivity.Id,
                        TargetType = "time_category",
                        TargetId = log.PrimaryCategoryId.Value
                    });
                }
            }
            return;
        }

        var links = new List<(string, Guid)>();
        if (log.PrimaryCategoryId.HasValue) links.Add(("time_category", log.PrimaryCategoryId.Value));
        if (log.TaskId.HasValue) links.Add(("task", log.TaskId.Value));
        if (log.ProjectId.HasValue) links.Add(("project", log.ProjectId.Value));
        if (log.SkillId.HasValue) links.Add(("skill", log.SkillId.Value));
        if (log.ScheduleBlockId.HasValue) links.Add(("schedule_block", log.ScheduleBlockId.Value));

        var occurredAt = log.StartUtc ?? new DateTimeOffset(log.LocalDate.ToDateTime(new TimeOnly(12, 0)), TimeSpan.Zero);
        await activityService.UpsertAsync(new UpsertActivityCommand(
            OwnerId: log.OwnerId,
            SourceModule: "focus",
            SourceType: "time_log",
            SourceId: log.Id,
            OccurrenceId: null,
            SourceVersion: log.Version,
            ActivityKind: log.PrecisionMode == "Interval" ? "time_interval_logged" : "time_duration_logged",
            LifeArea: log.LifeArea,
            Title: log.Title,
            OccurredAtUtc: occurredAt,
            TimezoneId: log.TimezoneAtOccurrence,
            DurationSeconds: log.DurationSeconds,
            Status: "completed",
            Visibility: isPrivate ? "hidden" : "normal",
            Links: links), ct);
    }

    private static string NormalizePrecisionMode(string? mode)
    {
        if (string.Equals(mode?.Trim(), "DurationOnly", StringComparison.OrdinalIgnoreCase))
            return "DurationOnly";
        if (string.IsNullOrWhiteSpace(mode) || string.Equals(mode.Trim(), "Interval", StringComparison.OrdinalIgnoreCase))
            return "Interval";
        throw new DomainException("PrecisionMode must be 'Interval' or 'DurationOnly'.");
    }

    private static void ValidateInterval(DateTimeOffset startUtc, DateTimeOffset endUtc, DateTimeOffset nowUtc)
    {
        if (endUtc <= startUtc)
            throw new DomainException("EndUtc must be after StartUtc.");
        if (endUtc > nowUtc.AddMinutes(2))
            throw new DomainException("Cannot log actual time extending into the future.");
        if ((endUtc - startUtc).TotalMinutes > 1440)
            throw new DomainException("Single interval log cannot exceed 24 hours.");
    }

    private static string Slugify(string name)
    {
        var chars = name.Trim().ToLowerInvariant()
            .Select(ch => char.IsLetterOrDigit(ch) ? ch : '_')
            .ToArray();
        var joined = new string(chars);
        while (joined.Contains("__", StringComparison.Ordinal))
            joined = joined.Replace("__", "_", StringComparison.Ordinal);
        return joined.Trim('_') is { Length: > 0 } clean ? clean : "custom_category";
    }

    private async Task<(string TimezoneId, Modules.Profiles.Domain.UserProfile? Profile)> GetProfileInfoAsync(
        Guid ownerId, CancellationToken ct)
    {
        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == ownerId, ct);
        return (profile?.TimezoneId ?? "Asia/Kolkata", profile);
    }

    private static DateOnly GetLocalToday(string timezoneId) =>
        ToLocalDate(DateTimeOffset.UtcNow, timezoneId);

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
