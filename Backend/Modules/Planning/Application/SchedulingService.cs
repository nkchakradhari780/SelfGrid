using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Planning.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Planning.Application;

public sealed class SchedulingService(AppDbContext db) : ISchedulingService
{
    public async Task<WeeklyScheduleDto> GetWeeklyScheduleAsync(
        Guid ownerId, DateOnly weekStart, string? zone, CancellationToken ct)
    {
        var weekEnd = weekStart.AddDays(6);
        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == ownerId, ct);
        var tz = !string.IsNullOrWhiteSpace(zone) ? zone.Trim() : (profile?.TimezoneId ?? "Asia/Kolkata");

        var overlappingPlans = await db.Plans
            .Where(p => p.OwnerId == ownerId && p.Status != "archived" && p.StartDate <= weekEnd && p.EndDate >= weekStart)
            .OrderByDescending(p => p.UpdatedAtUtc)
            .ToListAsync(ct);

        var activePublished = overlappingPlans.FirstOrDefault(p => p.Status == "published");
        var activeDraft = overlappingPlans.FirstOrDefault(p => p.Status == "draft");

        var allBlocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && b.Status != "Cancelled" && b.Status != "Rescheduled" && b.Date >= weekStart && b.Date <= weekEnd)
            .OrderBy(b => b.Date)
            .ThenBy(b => b.StartTime)
            .ToListAsync(ct);

        var matchedMap = await LoadMatchedMinutesMapAsync(ownerId, allBlocks, ct);

        var priorities = (await db.DailyPriorityLinks
            .Where(p => p.OwnerId == ownerId && p.Date >= weekStart && p.Date <= weekEnd)
            .OrderBy(p => p.Rank)
            .ToListAsync(ct))
            .GroupBy(p => p.Date)
            .ToDictionary(g => g.Key, g => (IReadOnlyList<DailyPriorityLink>)g.ToList());

        var days = new List<ScheduleDayColumnDto>();
        var conflicts = new List<ScheduleConflictDto>();
        int totalNetFlex = 0, totalPlannedFlex = 0, totalMatched = 0;

        for (var i = 0; i < 7; i++)
        {
            var d = weekStart.AddDays(i);
            var dayPub = allBlocks.Where(b => !b.IsDraft && b.Date == d).Select(b => ToViewDto(b, matchedMap.GetValueOrDefault(b.Id))).ToList();
            var dayDraft = allBlocks.Where(b => b.IsDraft && b.Date == d).Select(b => ToViewDto(b, matchedMap.GetValueOrDefault(b.Id))).ToList();

            var cap = ComputeDayCapacity(d, profile, allBlocks.Where(b => !b.IsDraft && b.Date == d).ToList());
            totalNetFlex += cap.NetFlexibleMinutes;
            totalPlannedFlex += cap.PlannedFlexibleMinutes;
            totalMatched += dayPub.Sum(x => x.MatchedActualMinutes);

            conflicts.AddRange(DetectDayConflicts(d, profile, allBlocks.Where(b => !b.IsDraft && b.Date == d).ToList()));
            if (cap.IsOverbooked)
            {
                conflicts.Add(new ScheduleConflictDto(
                    d, "soft",
                    $"Planned flexible time ({cap.PlannedFlexibleMinutes}m) exceeds net capacity ({cap.NetFlexibleMinutes}m).",
                    dayPub.Select(x => x.Id).ToList()));
            }

            days.Add(new ScheduleDayColumnDto(
                d,
                d.DayOfWeek.ToString()[..3],
                cap,
                dayPub,
                dayDraft,
                priorities.GetValueOrDefault(d, [])));
        }

        var scheduledTaskIds = allBlocks.Where(b => b.TaskId.HasValue).Select(b => b.TaskId!.Value).ToHashSet();
        var openTasks = await db.Tasks
            .Where(t => t.OwnerId == ownerId && t.Status != "completed" && t.Status != "archived")
            .OrderBy(t => t.DueDate ?? DateOnly.MaxValue)
            .ThenByDescending(t => t.Priority == "high")
            .Take(50)
            .ToListAsync(ct);

        var unscheduled = openTasks
            .Where(t => !scheduledTaskIds.Contains(t.Id))
            .Select(t => new UnscheduledTaskItemDto(
                t.Id, t.Title, t.Priority, t.LifeArea, t.DueDate, t.EstimatedMinutes ?? 30, t.GoalId, t.ProjectId))
            .ToList();

        var totalDemand = unscheduled.Sum(t => t.EstimatedMinutes);
        var missions = await db.Missions
            .Where(m => m.OwnerId == ownerId && m.Status == "active")
            .OrderBy(m => m.EndDate)
            .ToListAsync(ct);

        return new WeeklyScheduleDto(
            weekStart, weekEnd, tz, activePublished, activeDraft,
            totalNetFlex, totalPlannedFlex, totalMatched, totalDemand,
            days, conflicts, unscheduled, missions);
    }

    public async Task<DailyScheduleDto> GetDailyScheduleAsync(
        Guid ownerId, DateOnly date, string? zone, CancellationToken ct)
    {
        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == ownerId, ct);
        var tz = !string.IsNullOrWhiteSpace(zone) ? zone.Trim() : (profile?.TimezoneId ?? "Asia/Kolkata");

        var blocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && b.Status != "Cancelled" && b.Status != "Rescheduled" && b.Date == date)
            .OrderBy(b => b.StartTime)
            .ToListAsync(ct);

        var matchedMap = await LoadMatchedMinutesMapAsync(ownerId, blocks, ct);
        var pubBlocks = blocks.Where(b => !b.IsDraft).Select(b => ToViewDto(b, matchedMap.GetValueOrDefault(b.Id))).ToList();
        var draftBlocks = blocks.Where(b => b.IsDraft).Select(b => ToViewDto(b, matchedMap.GetValueOrDefault(b.Id))).ToList();

        var cap = ComputeDayCapacity(date, profile, blocks.Where(b => !b.IsDraft).ToList());
        var conflicts = DetectDayConflicts(date, profile, blocks.Where(b => !b.IsDraft).ToList());

        var priorities = await db.DailyPriorityLinks
            .Where(p => p.OwnerId == ownerId && p.Date == date)
            .OrderBy(p => p.Rank)
            .ToListAsync(ct);

        var scheduledTaskIds = blocks.Where(b => b.TaskId.HasValue).Select(b => b.TaskId!.Value).ToHashSet();
        var unscheduled = await db.Tasks
            .Where(t => t.OwnerId == ownerId && t.Status != "completed" && t.Status != "archived" && (t.DueDate == null || t.DueDate <= date))
            .OrderByDescending(t => t.Priority == "high")
            .ThenBy(t => t.DueDate)
            .Take(30)
            .ToListAsync(ct);

        var unscheduledDtos = unscheduled
            .Where(t => !scheduledTaskIds.Contains(t.Id))
            .Select(t => new UnscheduledTaskItemDto(t.Id, t.Title, t.Priority, t.LifeArea, t.DueDate, t.EstimatedMinutes ?? 30, t.GoalId, t.ProjectId))
            .ToList();

        return new DailyScheduleDto(
            date,
            tz,
            profile?.WorkStartTime ?? new TimeOnly(9, 30),
            profile?.WorkEndTime ?? new TimeOnly(18, 30),
            profile?.CommuteMinutes ?? 30,
            cap,
            pubBlocks,
            draftBlocks,
            priorities,
            conflicts,
            unscheduledDtos);
    }

    public async Task<IReadOnlyList<ScheduleTemplateDetailDto>> ListTemplatesAsync(
        Guid ownerId, bool includeArchived, CancellationToken ct)
    {
        var query = db.ScheduleTemplates.Where(t => t.OwnerId == ownerId);
        if (!includeArchived) query = query.Where(t => t.Status != "archived");

        var templates = await query.OrderByDescending(t => t.IsDefault).ThenBy(t => t.Name).ToListAsync(ct);
        var ids = templates.Select(t => t.Id).ToList();
        var rulesByTemplate = ids.Count == 0
            ? new Dictionary<Guid, List<TemplateRule>>()
            : (await db.TemplateRules.Where(r => r.OwnerId == ownerId && ids.Contains(r.TemplateId) && r.IsActive)
                .OrderBy(r => r.StartTime)
                .ToListAsync(ct))
                .GroupBy(r => r.TemplateId)
                .ToDictionary(g => g.Key, g => g.ToList());

        return templates
            .Select(t => new ScheduleTemplateDetailDto(t, rulesByTemplate.GetValueOrDefault(t.Id, [])))
            .ToList();
    }

    public async Task<ScheduleTemplate> CreateTemplateAsync(
        Guid ownerId, CreateScheduleTemplateRequest request, CancellationToken ct)
    {
        var tz = await GetTimezoneAsync(ownerId, ct);
        var template = new ScheduleTemplate
        {
            OwnerId = ownerId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            IsDefault = request.IsDefault,
            EffectiveFrom = request.EffectiveFrom ?? GetMondayOfWeek(GetLocalToday(tz)),
            Status = "active"
        };
        db.ScheduleTemplates.Add(template);
        await db.SaveChangesAsync(ct);
        return template;
    }

    public async Task<TemplateRule> AddTemplateRuleAsync(
        Guid ownerId, Guid templateId, AddTemplateRuleRequest request, CancellationToken ct)
    {
        if (request.EndTime <= request.StartTime)
            throw new DomainException("EndTime must be after StartTime.");

        var template = await db.ScheduleTemplates.FirstOrDefaultAsync(t => t.Id == templateId && t.OwnerId == ownerId, ct)
                       ?? throw new KeyNotFoundException("Schedule template not found.");

        var weekdays = ParseWeekdays(request.WeekdaysCsv);
        if (weekdays.Count == 0)
            throw new DomainException("WeekdaysCsv must contain at least one weekday (1=Mon..7=Sun).");

        var tz = await GetTimezoneAsync(ownerId, ct);
        var rule = new TemplateRule
        {
            OwnerId = ownerId,
            TemplateId = template.Id,
            Title = request.Title.Trim(),
            LifeArea = string.IsNullOrWhiteSpace(request.LifeArea) ? "learning" : request.LifeArea.Trim(),
            BlockKind = NormalizeBlockKind(request.BlockKind),
            WeekdaysCsv = string.Join(",", weekdays.OrderBy(x => x)),
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            TimezoneId = tz,
            CategoryId = request.CategoryId,
            TaskId = request.TaskId,
            HabitId = request.HabitId,
            ProjectId = request.ProjectId,
            SkillId = request.SkillId,
            EffectiveFrom = template.EffectiveFrom
        };
        db.TemplateRules.Add(rule);
        await db.SaveChangesAsync(ct);
        return rule;
    }

    public async Task<ScheduleTemplate> SetTemplateStatusAsync(
        Guid ownerId, Guid templateId, string status, CancellationToken ct)
    {
        var normalized = status.Trim().ToLowerInvariant();
        if (normalized is not ("active" or "archived"))
            throw new DomainException("Template status must be active or archived.");

        var template = await db.ScheduleTemplates.FirstOrDefaultAsync(t => t.Id == templateId && t.OwnerId == ownerId, ct)
                       ?? throw new KeyNotFoundException("Template not found.");

        template.Status = normalized;
        template.UpdatedAtUtc = DateTimeOffset.UtcNow;
        template.Version++;
        await db.SaveChangesAsync(ct);
        return template;
    }

    public async Task<ScheduleOverride> UpsertOverrideAsync(
        Guid ownerId, CreateScheduleOverrideRequest request, CancellationToken ct)
    {
        var ruleExists = await db.TemplateRules.AnyAsync(r => r.Id == request.TemplateRuleId && r.OwnerId == ownerId, ct);
        if (!ruleExists) throw new KeyNotFoundException("Template rule not found.");

        var type = request.OverrideType.Trim();
        if (!string.Equals(type, "Modified", StringComparison.OrdinalIgnoreCase) &&
            !string.Equals(type, "Skipped", StringComparison.OrdinalIgnoreCase))
            throw new DomainException("OverrideType must be Modified or Skipped.");

        if (string.Equals(type, "Modified", StringComparison.OrdinalIgnoreCase) &&
            request.StartTime.HasValue && request.EndTime.HasValue && request.EndTime <= request.StartTime)
            throw new DomainException("EndTime must be after StartTime.");

        var existing = await db.ScheduleOverrides.FirstOrDefaultAsync(
            o => o.OwnerId == ownerId && o.TemplateRuleId == request.TemplateRuleId && o.OccurrenceDate == request.OccurrenceDate, ct);

        if (existing is not null)
        {
            existing.OverrideType = string.Equals(type, "Skipped", StringComparison.OrdinalIgnoreCase) ? "Skipped" : "Modified";
            existing.StartTime = request.StartTime;
            existing.EndTime = request.EndTime;
            existing.Title = request.Title?.Trim();
            existing.Reason = request.Reason?.Trim();
            existing.UpdatedAtUtc = DateTimeOffset.UtcNow;
            existing.Version++;
            await db.SaveChangesAsync(ct);
            return existing;
        }

        var ov = new ScheduleOverride
        {
            OwnerId = ownerId,
            TemplateRuleId = request.TemplateRuleId,
            OccurrenceDate = request.OccurrenceDate,
            OverrideType = string.Equals(type, "Skipped", StringComparison.OrdinalIgnoreCase) ? "Skipped" : "Modified",
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            Title = request.Title?.Trim(),
            Reason = request.Reason?.Trim()
        };
        db.ScheduleOverrides.Add(ov);
        await db.SaveChangesAsync(ct);
        return ov;
    }

    public async Task<Plan> CreateDraftAsync(
        Guid ownerId, CreateScheduleDraftRequest request, CancellationToken ct)
    {
        var tz = await GetTimezoneAsync(ownerId, ct);
        var today = GetLocalToday(tz);
        var start = request.StartDate ?? GetMondayOfWeek(today);
        var end = request.EndDate ?? start.AddDays(6);

        if (end < start)
            throw new DomainException("EndDate must be on or after StartDate.");

        // Idempotent reuse of existing open draft matching same ClientRequestId or template+range
        if (!string.IsNullOrWhiteSpace(request.ClientRequestId))
        {
            var existingIdemp = await db.Plans.FirstOrDefaultAsync(
                p => p.OwnerId == ownerId && p.Status == "draft" && p.StartDate == start && p.EndDate == end && p.Title == (request.Title ?? p.Title),
                ct);
            if (existingIdemp is not null && await db.ScheduleBlocks.AnyAsync(b => b.PlanId == existingIdemp.Id && b.OccurrenceKey == $"req:{request.ClientRequestId}", ct))
            {
                return existingIdemp;
            }
        }

        var draft = new Plan
        {
            OwnerId = ownerId,
            Title = string.IsNullOrWhiteSpace(request.Title) ? $"Schedule Draft ({start:MMM dd}–{end:MMM dd})" : request.Title.Trim(),
            Horizon = string.IsNullOrWhiteSpace(request.Horizon) ? "weekly" : request.Horizon.Trim().ToLowerInvariant(),
            StartDate = start,
            EndDate = end,
            Status = "draft",
            PredecessorPlanId = request.CopyFromPlanId,
            ActiveVersionNumber = 1
        };
        db.Plans.Add(draft);
        db.PlanVersions.Add(new PlanVersion
        {
            OwnerId = ownerId,
            PlanId = draft.Id,
            VersionNumber = 1,
            Summary = "Created draft"
        });

        if (request.TemplateId.HasValue)
        {
            var rules = await db.TemplateRules
                .Where(r => r.OwnerId == ownerId && r.TemplateId == request.TemplateId.Value && r.IsActive)
                .ToListAsync(ct);

            var ruleIds = rules.Select(r => r.Id).ToList();
            var overrides = ruleIds.Count == 0
                ? new Dictionary<(Guid RuleId, DateOnly Date), ScheduleOverride>()
                : (await db.ScheduleOverrides
                    .Where(o => o.OwnerId == ownerId && ruleIds.Contains(o.TemplateRuleId) && o.OccurrenceDate >= start && o.OccurrenceDate <= end)
                    .ToListAsync(ct))
                    .ToDictionary(o => (o.TemplateRuleId, o.OccurrenceDate));

            var seenKeys = new HashSet<string>();
            for (var d = start; d <= end; d = d.AddDays(1))
            {
                var isoDay = IsoWeekday(d);
                foreach (var rule in rules)
                {
                    if (d < rule.EffectiveFrom || (rule.EffectiveTo.HasValue && d > rule.EffectiveTo.Value))
                        continue;
                    if (!ParseWeekdays(rule.WeekdaysCsv).Contains(isoDay))
                        continue;

                    var occKey = $"{rule.Id}:{d:yyyy-MM-dd}";
                    if (!seenKeys.Add(occKey)) continue;

                    var startT = rule.StartTime;
                    var endT = rule.EndTime;
                    var title = rule.Title;

                    if (overrides.TryGetValue((rule.Id, d), out var ov))
                    {
                        if (ov.OverrideType == "Skipped") continue;
                        if (ov.StartTime.HasValue) startT = ov.StartTime.Value;
                        if (ov.EndTime.HasValue) endT = ov.EndTime.Value;
                        if (!string.IsNullOrWhiteSpace(ov.Title)) title = ov.Title;
                    }

                    if (endT <= startT) continue;

                    db.ScheduleBlocks.Add(new ScheduleBlock
                    {
                        OwnerId = ownerId,
                        PlanId = draft.Id,
                        PlanVersionNumber = 1,
                        IsDraft = true,
                        Title = title,
                        LifeArea = rule.LifeArea,
                        BlockKind = rule.BlockKind,
                        Status = "Scheduled",
                        Date = d,
                        StartTime = startT,
                        EndTime = endT,
                        TimezoneId = tz,
                        PlannedDurationMinutes = (int)(endT.ToTimeSpan() - startT.ToTimeSpan()).TotalMinutes,
                        CategoryId = rule.CategoryId,
                        TaskId = rule.TaskId,
                        HabitId = rule.HabitId,
                        ProjectId = rule.ProjectId,
                        SkillId = rule.SkillId,
                        OriginTemplateRuleId = rule.Id,
                        OccurrenceKey = occKey
                    });
                }
            }
        }
        else if (request.CopyFromPlanId.HasValue)
        {
            var sourcePlan = await db.Plans.FirstOrDefaultAsync(p => p.Id == request.CopyFromPlanId.Value && p.OwnerId == ownerId, ct)
                             ?? throw new KeyNotFoundException("Source plan not found.");

            var sourceBlocks = await db.ScheduleBlocks
                .Where(b => b.OwnerId == ownerId && b.PlanId == sourcePlan.Id && b.Status != "Cancelled" && b.Status != "Rescheduled")
                .ToListAsync(ct);

            foreach (var sb in sourceBlocks)
            {
                var offset = sb.Date.DayNumber - sourcePlan.StartDate.DayNumber;
                var targetDate = start.AddDays(offset);
                if (targetDate > end) continue;

                db.ScheduleBlocks.Add(new ScheduleBlock
                {
                    OwnerId = ownerId,
                    PlanId = draft.Id,
                    PlanVersionNumber = 1,
                    IsDraft = true,
                    Title = sb.Title,
                    LifeArea = sb.LifeArea,
                    BlockKind = sb.BlockKind,
                    Status = "Scheduled", // Never copy completed state!
                    Date = targetDate,
                    StartTime = sb.StartTime,
                    EndTime = sb.EndTime,
                    TimezoneId = tz,
                    PlannedDurationMinutes = sb.PlannedDurationMinutes > 0
                        ? sb.PlannedDurationMinutes
                        : Math.Max(1, (int)(sb.EndTime.ToTimeSpan() - sb.StartTime.ToTimeSpan()).TotalMinutes),
                    CategoryId = sb.CategoryId,
                    TaskId = sb.TaskId,
                    HabitId = sb.HabitId,
                    ProjectId = sb.ProjectId,
                    SkillId = sb.SkillId,
                    GoalId = sb.GoalId
                });
            }
        }

        await db.SaveChangesAsync(ct);
        return draft;
    }

    public async Task<ScheduleBlock> AddDraftBlockAsync(
        Guid ownerId, Guid planId, UpsertDraftBlockRequest request, CancellationToken ct)
    {
        if (request.EndTime <= request.StartTime)
            throw new DomainException("EndTime must be after StartTime.");

        var plan = await db.Plans.FirstOrDefaultAsync(p => p.Id == planId && p.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Draft plan not found.");

        if (request.Date < plan.StartDate || request.Date > plan.EndDate)
            throw new DomainException($"Block date must fall inside plan range ({plan.StartDate}..{plan.EndDate}).");

        var tz = await GetTimezoneAsync(ownerId, ct);
        var block = new ScheduleBlock
        {
            OwnerId = ownerId,
            PlanId = plan.Id,
            PlanVersionNumber = plan.ActiveVersionNumber,
            IsDraft = plan.Status == "draft",
            Title = request.Title.Trim(),
            LifeArea = string.IsNullOrWhiteSpace(request.LifeArea) ? "learning" : request.LifeArea.Trim(),
            BlockKind = NormalizeBlockKind(request.BlockKind),
            Status = "Scheduled",
            Date = request.Date,
            StartTime = request.StartTime,
            EndTime = request.EndTime,
            TimezoneId = tz,
            PlannedDurationMinutes = Math.Max(1, (int)(request.EndTime.ToTimeSpan() - request.StartTime.ToTimeSpan()).TotalMinutes),
            CategoryId = request.CategoryId,
            TaskId = request.TaskId,
            HabitId = request.HabitId,
            ProjectId = request.ProjectId,
            SkillId = request.SkillId,
            GoalId = request.GoalId
        };
        db.ScheduleBlocks.Add(block);
        await db.SaveChangesAsync(ct);
        return block;
    }

    public async Task<ScheduleBlock> UpdateDraftBlockAsync(
        Guid ownerId, Guid planId, Guid blockId, UpsertDraftBlockRequest request, CancellationToken ct)
    {
        if (request.EndTime <= request.StartTime)
            throw new DomainException("EndTime must be after StartTime.");

        var block = await db.ScheduleBlocks.FirstOrDefaultAsync(
                        b => b.Id == blockId && b.PlanId == planId && b.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Schedule block not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != block.Version)
            throw new ConcurrencyException("Schedule block version mismatch.");

        block.Title = request.Title.Trim();
        block.LifeArea = string.IsNullOrWhiteSpace(request.LifeArea) ? block.LifeArea : request.LifeArea.Trim();
        block.BlockKind = NormalizeBlockKind(request.BlockKind);
        block.Date = request.Date;
        block.StartTime = request.StartTime;
        block.EndTime = request.EndTime;
        block.PlannedDurationMinutes = Math.Max(1, (int)(request.EndTime.ToTimeSpan() - request.StartTime.ToTimeSpan()).TotalMinutes);
        block.CategoryId = request.CategoryId;
        block.TaskId = request.TaskId;
        block.HabitId = request.HabitId;
        block.ProjectId = request.ProjectId;
        block.SkillId = request.SkillId;
        block.GoalId = request.GoalId;
        block.UpdatedAtUtc = DateTimeOffset.UtcNow;
        block.Version++;

        await db.SaveChangesAsync(ct);
        return block;
    }

    public async Task DeleteDraftBlockAsync(Guid ownerId, Guid planId, Guid blockId, CancellationToken ct)
    {
        var block = await db.ScheduleBlocks.FirstOrDefaultAsync(
                        b => b.Id == blockId && b.PlanId == planId && b.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Schedule block not found.");

        if (block.IsDraft)
        {
            db.ScheduleBlocks.Remove(block);
        }
        else
        {
            block.Status = "Cancelled";
            block.UpdatedAtUtc = DateTimeOffset.UtcNow;
            block.Version++;
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ScheduleBlock>> SplitBlockAsync(
        Guid ownerId, Guid planId, Guid blockId, SplitBlockRequest request, CancellationToken ct)
    {
        var block = await db.ScheduleBlocks.FirstOrDefaultAsync(
                        b => b.Id == blockId && b.PlanId == planId && b.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Schedule block not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != block.Version)
            throw new ConcurrencyException("Schedule block version mismatch.");

        var totalMins = block.PlannedDurationMinutes > 0
            ? block.PlannedDurationMinutes
            : (int)(block.EndTime.ToTimeSpan() - block.StartTime.ToTimeSpan()).TotalMinutes;
        if (request.FirstDurationMinutes >= totalMins)
            throw new DomainException("FirstDurationMinutes must be less than total block duration.");

        var remainder = totalMins - request.FirstDurationMinutes;
        block.EndTime = block.StartTime.AddMinutes(request.FirstDurationMinutes);
        block.PlannedDurationMinutes = request.FirstDurationMinutes;
        block.UpdatedAtUtc = DateTimeOffset.UtcNow;
        block.Version++;

        var secondEnd = request.SecondStartTime.AddMinutes(remainder);
        if (secondEnd <= request.SecondStartTime)
            throw new DomainException("Split second block cannot cross midnight cleanly; choose an earlier slot.");

        var second = new ScheduleBlock
        {
            OwnerId = ownerId,
            PlanId = block.PlanId,
            PlanVersionNumber = block.PlanVersionNumber,
            IsDraft = block.IsDraft,
            Title = block.Title,
            LifeArea = block.LifeArea,
            BlockKind = block.BlockKind,
            Status = "Scheduled",
            Date = request.SecondDate,
            StartTime = request.SecondStartTime,
            EndTime = secondEnd,
            TimezoneId = block.TimezoneId,
            PlannedDurationMinutes = remainder,
            CategoryId = block.CategoryId,
            TaskId = block.TaskId, // Same canonical TaskId, never duplicate task
            HabitId = block.HabitId,
            ProjectId = block.ProjectId,
            SkillId = block.SkillId,
            GoalId = block.GoalId,
            RescheduledFromBlockId = block.Id
        };
        db.ScheduleBlocks.Add(second);
        await db.SaveChangesAsync(ct);

        return [block, second];
    }

    public async Task<DraftPreviewDto> PreviewDraftAsync(Guid ownerId, Guid planId, CancellationToken ct)
    {
        var plan = await db.Plans.FirstOrDefaultAsync(p => p.Id == planId && p.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Draft plan not found.");

        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == ownerId, ct);

        var draftBlocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && b.PlanId == plan.Id && b.Status != "Cancelled")
            .OrderBy(b => b.Date)
            .ThenBy(b => b.StartTime)
            .ToListAsync(ct);

        var existingPublished = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Status != "Rescheduled"
                        && b.Date >= plan.StartDate && b.Date <= plan.EndDate && b.PlanId != plan.Id)
            .ToListAsync(ct);

        var hardConflicts = new List<ScheduleConflictDto>();
        var warnings = new List<ScheduleConflictDto>();

        foreach (var dayGroup in draftBlocks.GroupBy(b => b.Date))
        {
            var dayList = dayGroup.ToList();
            var dayConflicts = DetectDayConflicts(dayGroup.Key, profile, dayList);
            hardConflicts.AddRange(dayConflicts.Where(c => c.Severity == "hard"));
            warnings.AddRange(dayConflicts.Where(c => c.Severity == "soft"));

            var cap = ComputeDayCapacity(dayGroup.Key, profile, dayList);
            if (cap.IsOverbooked)
            {
                warnings.Add(new ScheduleConflictDto(
                    dayGroup.Key,
                    "soft",
                    $"Over capacity by {Math.Abs(cap.UnallocatedFlexibleMinutes)}m on {dayGroup.Key}.",
                    dayList.Select(b => b.Id).ToList()));
            }
        }

        var existingByLogical = existingPublished.ToDictionary(b => b.LogicalBlockId, b => b);
        var diffs = new List<DraftDiffItemDto>();
        foreach (var dbBlock in draftBlocks)
        {
            string change = "added";
            if (existingByLogical.TryGetValue(dbBlock.LogicalBlockId, out var prev))
            {
                change = prev.Date == dbBlock.Date && prev.StartTime == dbBlock.StartTime && prev.EndTime == dbBlock.EndTime
                    ? "unchanged"
                    : "moved";
            }
            diffs.Add(new DraftDiffItemDto(change, dbBlock.Date, dbBlock.StartTime, dbBlock.EndTime, dbBlock.Title, dbBlock.LogicalBlockId));
        }

        var draftLogicalIds = draftBlocks.Select(b => b.LogicalBlockId).ToHashSet();
        foreach (var rem in existingPublished.Where(b => b.Status == "Scheduled" && !draftLogicalIds.Contains(b.LogicalBlockId)))
        {
            diffs.Add(new DraftDiffItemDto("removed", rem.Date, rem.StartTime, rem.EndTime, rem.Title, rem.LogicalBlockId));
        }

        var rawHash = Convert.ToHexString(SHA256.HashData(Encoding.UTF8.GetBytes(JsonSerializer.Serialize(diffs))));
        return new DraftPreviewDto(plan.Id, plan.Version, rawHash, hardConflicts.Count == 0, hardConflicts, warnings, diffs);
    }

    public async Task<Plan> PublishDraftAsync(
        Guid ownerId, Guid planId, PublishDraftRequest request, CancellationToken ct)
    {
        var plan = await db.Plans.FirstOrDefaultAsync(p => p.Id == planId && p.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Draft plan not found.");

        if (plan.Status == "published")
            return plan;

        if (request.ExpectedVersion != plan.Version)
            throw new ConcurrencyException("Draft version is stale. Refresh preview before publishing.");

        var preview = await PreviewDraftAsync(ownerId, planId, ct);
        if (!string.IsNullOrWhiteSpace(request.DiffHash) && request.DiffHash != preview.DiffHash)
            throw new ConcurrencyException("Schedule diff changed since preview. Refresh preview.");
        if (!preview.CanPublish)
            throw new DomainException(
                preview.HardConflicts[0].Message, StatusCodes.Status422UnprocessableEntity, "Hard schedule conflict");

        // Mark uncompleted prior published blocks inside the replaced range as Rescheduled; preserve Completed/Partial history
        var priorBlocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.PlanId != plan.Id
                        && b.Status == "Scheduled" && b.Date >= plan.StartDate && b.Date <= plan.EndDate)
            .ToListAsync(ct);

        var now = DateTimeOffset.UtcNow;
        foreach (var pb in priorBlocks)
        {
            pb.Status = "Rescheduled";
            pb.StatusReason = $"Superseded by published plan '{plan.Title}'";
            pb.UpdatedAtUtc = now;
            pb.Version++;
        }

        var draftBlocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && b.PlanId == plan.Id)
            .ToListAsync(ct);
        foreach (var dbBlock in draftBlocks)
        {
            dbBlock.IsDraft = false;
            dbBlock.PlanVersionNumber = plan.ActiveVersionNumber;
            dbBlock.UpdatedAtUtc = now;
            dbBlock.Version++;
        }

        plan.Status = "published";
        plan.PublishedAtUtc = now;
        plan.ActiveVersionNumber++;
        plan.UpdatedAtUtc = now;
        plan.Version++;

        db.PlanVersions.Add(new PlanVersion
        {
            OwnerId = ownerId,
            PlanId = plan.Id,
            VersionNumber = plan.ActiveVersionNumber,
            Summary = $"Published {draftBlocks.Count} blocks ({plan.StartDate}..{plan.EndDate})"
        });

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Planning.SchedulePublished",
            Payload = JsonSerializer.Serialize(new { plan.Id, plan.OwnerId, plan.StartDate, plan.EndDate, plan.ActiveVersionNumber })
        });

        await db.SaveChangesAsync(ct);
        return plan;
    }

    public async Task<ScheduleBlock> SetBlockOutcomeAsync(
        Guid ownerId, Guid blockId, SetBlockOutcomeRequest request, CancellationToken ct)
    {
        var block = await db.ScheduleBlocks.FirstOrDefaultAsync(b => b.Id == blockId && b.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Schedule block not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != block.Version)
            throw new ConcurrencyException("Schedule block version mismatch.");

        var normalized = request.Status.Trim();
        var validStatuses = new[] { "Scheduled", "Completed", "Partial", "Missed", "Skipped", "Excused", "Cancelled" };
        var match = validStatuses.FirstOrDefault(s => string.Equals(s, normalized, StringComparison.OrdinalIgnoreCase))
                    ?? throw new DomainException("Invalid schedule block outcome status.");

        block.Status = match;
        block.StatusReason = request.Reason?.Trim();
        block.UpdatedAtUtc = DateTimeOffset.UtcNow;
        block.Version++;
        await db.SaveChangesAsync(ct);
        return block;
    }

    public async Task<BlockActualLink> LinkActualToBlockAsync(
        Guid ownerId, Guid blockId, LinkActualToBlockRequest request, CancellationToken ct)
    {
        var block = await db.ScheduleBlocks.FirstOrDefaultAsync(b => b.Id == blockId && b.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Schedule block not found.");

        var sourceType = request.SourceType.Trim().ToLowerInvariant();
        if (sourceType is not ("focus_session" or "time_log" or "activity"))
            throw new DomainException("SourceType must be focus_session, time_log, or activity.");

        var existing = await db.BlockActualLinks.FirstOrDefaultAsync(
            l => l.OwnerId == ownerId && l.ScheduleBlockId == blockId && l.SourceType == sourceType && l.SourceId == request.SourceId, ct);

        if (existing is not null)
        {
            existing.AllocatedMinutes = request.AllocatedMinutes;
            existing.Notes = request.Notes?.Trim();
            existing.UpdatedAtUtc = DateTimeOffset.UtcNow;
            existing.Version++;
            await db.SaveChangesAsync(ct);
            return existing;
        }

        var link = new BlockActualLink
        {
            OwnerId = ownerId,
            ScheduleBlockId = block.Id,
            SourceType = sourceType,
            SourceId = request.SourceId,
            AllocatedMinutes = request.AllocatedMinutes,
            Notes = request.Notes?.Trim()
        };
        db.BlockActualLinks.Add(link);
        await db.SaveChangesAsync(ct);
        return link;
    }

    public async Task<IReadOnlyList<DailyPriorityLink>> SetDailyPrioritiesAsync(
        Guid ownerId, DateOnly date, SetDailyPrioritiesRequest request, CancellationToken ct)
    {
        var existing = await db.DailyPriorityLinks
            .Where(p => p.OwnerId == ownerId && p.Date == date)
            .ToListAsync(ct);
        db.DailyPriorityLinks.RemoveRange(existing);

        var created = new List<DailyPriorityLink>();
        foreach (var item in request.Items.OrderBy(i => i.Rank).Take(5))
        {
            var entry = new DailyPriorityLink
            {
                OwnerId = ownerId,
                Date = date,
                TaskId = item.TaskId,
                GoalId = item.GoalId,
                Title = item.Title.Trim(),
                Rank = item.Rank
            };
            db.DailyPriorityLinks.Add(entry);
            created.Add(entry);
        }

        await db.SaveChangesAsync(ct);
        return created;
    }

    public async Task<ReplanResultDto> ReplanAsync(Guid ownerId, ReplanRequest request, CancellationToken ct)
    {
        var targetDate = request.TargetDate ?? request.FromDate.AddDays(1);
        var profile = await db.UserProfiles.FirstOrDefaultAsync(p => p.UserId == ownerId, ct);
        var action = string.IsNullOrWhiteSpace(request.Action) ? "Move" : request.Action.Trim();

        var candidatesQuery = db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Date == request.FromDate
                        && (b.Status == "Scheduled" || b.Status == "Partial"));
        if (request.BlockIds is { Count: > 0 })
        {
            candidatesQuery = candidatesQuery.Where(b => request.BlockIds.Contains(b.Id));
        }

        var candidates = await candidatesQuery.OrderBy(b => b.StartTime).ToListAsync(ct);
        if (candidates.Count == 0)
            return new ReplanResultDto(0, 0, null, [], []);

        if (string.Equals(action, "Excuse", StringComparison.OrdinalIgnoreCase) ||
            string.Equals(action, "Cancel", StringComparison.OrdinalIgnoreCase))
        {
            var status = string.Equals(action, "Excuse", StringComparison.OrdinalIgnoreCase) ? "Excused" : "Cancelled";
            foreach (var c in candidates)
            {
                c.Status = status;
                c.StatusReason = request.Reason?.Trim() ?? $"Marked {status.ToLowerInvariant()} via replan";
                c.UpdatedAtUtc = DateTimeOffset.UtcNow;
                c.Version++;
            }
            await db.SaveChangesAsync(ct);
            return new ReplanResultDto(0, 0, null, candidates.Select(c => ToViewDto(c, 0)).ToList(), []);
        }

        var matchedMap = await LoadMatchedMinutesMapAsync(ownerId, candidates, ct);

        var targetBlocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Status != "Rescheduled" && b.Date == targetDate)
            .OrderBy(b => b.StartTime)
            .ToListAsync(ct);

        Plan? draftPlan = null;
        if (request.CreateAsDraft)
        {
            draftPlan = new Plan
            {
                OwnerId = ownerId,
                Title = $"Replan ({request.FromDate:MMM dd} -> {targetDate:MMM dd})",
                Horizon = "daily",
                StartDate = targetDate,
                EndDate = targetDate,
                Status = "draft",
                ActiveVersionNumber = 1
            };
            db.Plans.Add(draftPlan);
        }

        // Build occupied intervals on targetDate (Work + Commute + existing blocks)
        var occupied = new List<(TimeOnly Start, TimeOnly End)>();
        if (profile is not null)
        {
            var busyStart = profile.WorkStartTime.AddMinutes(-profile.CommuteMinutes);
            var busyEnd = profile.WorkEndTime.AddMinutes(profile.CommuteMinutes);
            if (busyEnd > busyStart) occupied.Add((busyStart, busyEnd));
        }
        foreach (var tb in targetBlocks)
        {
            occupied.Add((tb.StartTime, tb.EndTime));
        }

        var updatedViews = new List<ScheduleBlockViewDto>();
        var unplaced = new List<string>();
        var now = DateTimeOffset.UtcNow;

        foreach (var src in candidates)
        {
            var planned = src.PlannedDurationMinutes > 0
                ? src.PlannedDurationMinutes
                : (int)(src.EndTime.ToTimeSpan() - src.StartTime.ToTimeSpan()).TotalMinutes;
            var remaining = Math.Max(15, planned - matchedMap.GetValueOrDefault(src.Id));

            var slot = FindFreeSlot(occupied, remaining, new TimeOnly(6, 30), new TimeOnly(22, 30));
            if (slot is null)
            {
                unplaced.Add(src.Title);
                continue;
            }

            occupied.Add(slot.Value);

            if (!request.CreateAsDraft && src.Status == "Scheduled")
            {
                src.Status = "Rescheduled";
                src.StatusReason = request.Reason?.Trim() ?? $"Carryover to {targetDate}";
                src.UpdatedAtUtc = now;
                src.Version++;
            }

            var moved = new ScheduleBlock
            {
                OwnerId = ownerId,
                PlanId = draftPlan?.Id ?? src.PlanId,
                PlanVersionNumber = draftPlan?.ActiveVersionNumber ?? src.PlanVersionNumber,
                LogicalBlockId = src.LogicalBlockId,
                IsDraft = request.CreateAsDraft,
                Title = src.Title,
                LifeArea = src.LifeArea,
                BlockKind = src.BlockKind,
                Status = "Scheduled",
                Date = targetDate,
                StartTime = slot.Value.Start,
                EndTime = slot.Value.End,
                TimezoneId = src.TimezoneId,
                PlannedDurationMinutes = remaining,
                CategoryId = src.CategoryId,
                TaskId = src.TaskId,
                HabitId = src.HabitId,
                ProjectId = src.ProjectId,
                SkillId = src.SkillId,
                GoalId = src.GoalId,
                RescheduledFromBlockId = src.Id
            };
            db.ScheduleBlocks.Add(moved);
            updatedViews.Add(ToViewDto(moved, 0));
        }

        await db.SaveChangesAsync(ct);
        return new ReplanResultDto(updatedViews.Count, unplaced.Count, draftPlan?.Id, updatedViews, unplaced);
    }

    private async Task<Dictionary<Guid, int>> LoadMatchedMinutesMapAsync(
        Guid ownerId, List<ScheduleBlock> blocks, CancellationToken ct)
    {
        if (blocks.Count == 0) return [];
        var blockIds = blocks.Select(b => b.Id).ToHashSet();

        var explicitLinks = await db.BlockActualLinks
            .Where(l => l.OwnerId == ownerId && blockIds.Contains(l.ScheduleBlockId))
            .ToListAsync(ct);

        var map = explicitLinks
            .GroupBy(l => l.ScheduleBlockId)
            .ToDictionary(g => g.Key, g => g.Sum(x => x.AllocatedMinutes));

        var focusMatched = await db.FocusSessions
            .Where(f => f.OwnerId == ownerId && f.Status == "completed" && f.ScheduleBlockId.HasValue && blockIds.Contains(f.ScheduleBlockId.Value))
            .Select(f => new { BlockId = f.ScheduleBlockId!.Value, Minutes = f.AccumulatedActiveSeconds / 60 })
            .ToListAsync(ct);

        foreach (var fm in focusMatched)
        {
            map[fm.BlockId] = map.GetValueOrDefault(fm.BlockId) + fm.Minutes;
        }

        var logMatched = await db.TimeLogs
            .Where(l => l.OwnerId == ownerId && !l.IsDeleted && l.ScheduleBlockId.HasValue && blockIds.Contains(l.ScheduleBlockId.Value))
            .Select(l => new { BlockId = l.ScheduleBlockId!.Value, Minutes = l.DurationSeconds / 60 })
            .ToListAsync(ct);

        foreach (var lm in logMatched)
        {
            map[lm.BlockId] = map.GetValueOrDefault(lm.BlockId) + lm.Minutes;
        }

        return map;
    }

    private static ScheduleDayCapacityDto ComputeDayCapacity(
        DateOnly date, Modules.Profiles.Domain.UserProfile? profile, List<ScheduleBlock> dayBlocks)
    {
        var work = profile is not null
            ? Math.Max(0, (int)(profile.WorkEndTime.ToTimeSpan() - profile.WorkStartTime.ToTimeSpan()).TotalMinutes)
            : 540;
        var commute = (profile?.CommuteMinutes ?? 30) * 2;
        var protectedWorkAndCommute = work + commute;
        var sleep = profile?.SleepTargetMinutes ?? 480;
        var netFlex = Math.Max(0, 1440 - protectedWorkAndCommute - sleep);

        var plannedFlex = dayBlocks
            .Where(b => !string.Equals(b.BlockKind, "Fixed", StringComparison.OrdinalIgnoreCase))
            .Sum(b => b.PlannedDurationMinutes > 0
                ? b.PlannedDurationMinutes
                : Math.Max(0, (int)(b.EndTime.ToTimeSpan() - b.StartTime.ToTimeSpan()).TotalMinutes));

        return new ScheduleDayCapacityDto(
            date,
            1440,
            protectedWorkAndCommute,
            sleep,
            netFlex,
            plannedFlex,
            netFlex - plannedFlex,
            plannedFlex > netFlex);
    }

    private static List<ScheduleConflictDto> DetectDayConflicts(
        DateOnly date, Modules.Profiles.Domain.UserProfile? profile, List<ScheduleBlock> blocks)
    {
        var list = new List<ScheduleConflictDto>();
        var sorted = blocks.OrderBy(b => b.StartTime).ToList();

        if (profile is not null)
        {
            var busyStart = profile.WorkStartTime.AddMinutes(-profile.CommuteMinutes);
            var busyEnd = profile.WorkEndTime.AddMinutes(profile.CommuteMinutes);
            foreach (var b in sorted.Where(x => !string.Equals(x.BlockKind, "Fixed", StringComparison.OrdinalIgnoreCase)))
            {
                if (b.StartTime < busyEnd && b.EndTime > busyStart)
                {
                    list.Add(new ScheduleConflictDto(
                        date,
                        "hard",
                        $"'{b.Title}' ({b.StartTime:HH:mm}-{b.EndTime:HH:mm}) overlaps protected work/commute window ({busyStart:HH:mm}-{busyEnd:HH:mm}).",
                        [b.Id]));
                }
            }
        }

        for (int i = 0; i < sorted.Count; i++)
        {
            for (int j = i + 1; j < sorted.Count; j++)
            {
                if (sorted[j].StartTime >= sorted[i].EndTime) break;
                list.Add(new ScheduleConflictDto(
                    date,
                    "hard",
                    $"'{sorted[i].Title}' overlaps '{sorted[j].Title}' on {date:MMM dd}.",
                    [sorted[i].Id, sorted[j].Id]));
            }
        }

        return list;
    }

    private static (TimeOnly Start, TimeOnly End)? FindFreeSlot(
        List<(TimeOnly Start, TimeOnly End)> occupied, int durationMinutes, TimeOnly earliest, TimeOnly latest)
    {
        var sorted = occupied.OrderBy(o => o.Start).ThenBy(o => o.End).ToList();
        var cursor = earliest;

        foreach (var (s, e) in sorted)
        {
            if (s > cursor && (s.ToTimeSpan() - cursor.ToTimeSpan()).TotalMinutes >= durationMinutes)
            {
                return (cursor, cursor.AddMinutes(durationMinutes));
            }
            if (e > cursor) cursor = e;
        }

        if ((latest.ToTimeSpan() - cursor.ToTimeSpan()).TotalMinutes >= durationMinutes)
        {
            return (cursor, cursor.AddMinutes(durationMinutes));
        }
        return null;
    }

    private static ScheduleBlockViewDto ToViewDto(ScheduleBlock b, int matchedMinutes) =>
        new(
            b.Id,
            b.PlanId,
            b.LogicalBlockId,
            b.IsDraft,
            b.Title,
            b.LifeArea,
            b.BlockKind,
            b.Status,
            b.StatusReason,
            b.Date,
            b.StartTime,
            b.EndTime,
            b.PlannedDurationMinutes > 0
                ? b.PlannedDurationMinutes
                : Math.Max(0, (int)(b.EndTime.ToTimeSpan() - b.StartTime.ToTimeSpan()).TotalMinutes),
            matchedMinutes,
            b.CategoryId,
            b.TaskId,
            b.HabitId,
            b.ProjectId,
            b.SkillId,
            b.GoalId,
            b.RescheduledFromBlockId,
            b.Version);

    private static List<int> ParseWeekdays(string csv) =>
        csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries)
            .Select(s => int.TryParse(s, out var v) ? v : -1)
            .Where(v => v is >= 1 and <= 7)
            .Distinct()
            .ToList();

    private static int IsoWeekday(DateOnly d) =>
        d.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)d.DayOfWeek;

    private static DateOnly GetMondayOfWeek(DateOnly d)
    {
        var diff = IsoWeekday(d) - 1;
        return d.AddDays(-diff);
    }

    private static string NormalizeBlockKind(string? kind)
    {
        if (string.Equals(kind?.Trim(), "Fixed", StringComparison.OrdinalIgnoreCase)) return "Fixed";
        if (string.Equals(kind?.Trim(), "Buffer", StringComparison.OrdinalIgnoreCase)) return "Buffer";
        return "Flexible";
    }

    private async Task<string> GetTimezoneAsync(Guid ownerId, CancellationToken ct) =>
        await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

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
