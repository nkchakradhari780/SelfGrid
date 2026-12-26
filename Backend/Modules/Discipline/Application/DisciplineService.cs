using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Discipline.Domain;
using Backend.Modules.Gamification.Application;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Discipline.Application;

public sealed class DisciplineService(
    AppDbContext db,
    IGamificationService gamificationService) : IDisciplineService
{
    private static readonly string[] ProhibitedPenaltyKeywords =
        ["food", "meal", "calorie", "fasting", "starv", "weight", "diet", "sleep", "illness", "medical", "therapy", "medication", "disability", "emergency", "restroom"];

    public async Task<DailyChecklistDto> GetDailyChecklistAsync(Guid ownerId, DateOnly? requestedDate, CancellationToken ct)
    {
        var tz = await GetTimezoneAsync(ownerId, ct);
        var today = GetLocalDate(DateTimeOffset.UtcNow, tz);
        var date = requestedDate ?? today;

        var occurrences = await EnsureOccurrencesRangeAsync(ownerId, date, date, null, tz, today, ct);
        var ruleIds = occurrences.Select(o => o.RuleId).Distinct().ToList();
        var rulesMap = ruleIds.Count == 0
            ? new Dictionary<Guid, AvoidanceRule>()
            : await db.AvoidanceRules.Where(r => r.OwnerId == ownerId && ruleIds.Contains(r.Id)).ToDictionaryAsync(r => r.Id, ct);

        var avoidItems = occurrences
            .Select(o =>
            {
                rulesMap.TryGetValue(o.RuleId, out var r);
                return new ChecklistAvoidItemDto(
                    o.Id, o.RuleId, r?.Title ?? "Rule", r?.RuleType ?? "ObserveOnly",
                    r?.TargetMinutes, o.Status, o.ObservedMinutes, r?.PenaltyEnabled ?? false, r?.ReplacementAction);
            })
            .ToList();

        var tasks = await db.Tasks
            .Where(t => t.OwnerId == ownerId && t.Status != "archived" && (t.DueDate == date || (date == today && t.Status != "completed" && t.DueDate == null)))
            .OrderByDescending(t => t.Priority == "high")
            .ThenBy(t => t.Title)
            .Take(30)
            .Select(t => new ChecklistTaskItemDto(t.Id, t.Title, t.Status, t.Priority, t.EstimatedMinutes))
            .ToListAsync(ct);

        var habits = await db.Habits.Where(h => h.OwnerId == ownerId && !h.IsPaused).OrderBy(h => h.Name).ToListAsync(ct);
        var habitLogs = await db.HabitLogs.Where(l => l.OwnerId == ownerId && l.LocalDate == date).ToDictionaryAsync(l => l.HabitId, ct);
        var habitItems = habits.Select(h =>
        {
            habitLogs.TryGetValue(h.Id, out var l);
            var val = l?.Value ?? 0m;
            var st = l?.IsRestDay == true ? "rest" : (l is null || val <= 0 ? "pending" : (val >= h.TargetValue ? "completed" : "partial"));
            return new ChecklistHabitItemDto(h.Id, h.Name, st, val, h.TargetValue, h.Unit);
        }).ToList();

        var blocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Status != "Rescheduled" && b.Date == date)
            .OrderBy(b => b.StartTime)
            .Select(b => new ChecklistBlockItemDto(b.Id, b.Title, b.BlockKind, b.Status, b.StartTime, b.EndTime))
            .ToListAsync(ct);

        var incidents = await db.DisruptionIncidents
            .Where(i => i.OwnerId == ownerId && i.LocalDate == date && i.ReviewStatus != "Voided" && i.ReviewStatus != "Dismissed")
            .ToListAsync(ct);

        var policyView = await gamificationService.GetImpactPolicyAsync(ownerId, ct);
        var dayEntries = await db.XpEntries
            .Where(x => x.OwnerId == ownerId && x.AttributedLocalDate == date)
            .ToListAsync(ct);
        var rec = await db.DailyImpactReconciliations.FirstOrDefaultAsync(r => r.OwnerId == ownerId && r.LocalDate == date, ct);

        var gross = Math.Max(0, dayEntries.Where(x => x.EntryType is "Earned" or "EarnedReversal").Sum(x => x.Amount));
        var applied = Math.Max(0, -dayEntries.Where(x => x.EntryType is "ImpactDeduction" or "ImpactAdjustment").Sum(x => x.Amount));
        var rawCand = await db.BreachAssessments
            .Where(a => a.OwnerId == ownerId && a.LocalDate == date && a.Status == "Confirmed")
            .SumAsync(a => (int?)a.RawCandidateXp, ct) ?? 0;

        var policy = policyView.ActiveOrDefaultPolicy;
        var cap = rec?.CapXp ?? (policy.IsEnabled
            ? Math.Min(policy.MaxDailyDeductionXp, Math.Min((gross * policy.MaxDailyFractionPercent) / 100, gross))
            : 0);

        return new DailyChecklistDto(
            date, tz, gross, rawCand, applied, cap, Math.Max(0, gross - applied), policy.IsEnabled,
            incidents.Count(i => i.Classification == "Avoidable"),
            incidents.Count(i => i.Classification is "Unavoidable" or "Approved"),
            incidents.Count(i => i.Classification == "Uncertain"),
            tasks, habitItems, blocks, avoidItems);
    }

    public async Task<IReadOnlyList<AvoidanceRuleViewDto>> ListRulesAsync(
        Guid ownerId, bool includeArchived, CancellationToken ct)
    {
        var query = db.AvoidanceRules.Where(r => r.OwnerId == ownerId);
        if (!includeArchived) query = query.Where(r => r.Status != "archived");

        var rules = await query.OrderBy(r => r.Status == "paused").ThenBy(r => r.Title).ToListAsync(ct);
        var ids = rules.Select(r => r.Id).ToList();

        var occCounts = ids.Count == 0
            ? new Dictionary<Guid, (int Observed, int Adhered, int Breach)>()
            : (await db.AvoidanceOccurrences.Where(o => o.OwnerId == ownerId && ids.Contains(o.RuleId)).ToListAsync(ct))
                .GroupBy(o => o.RuleId)
                .ToDictionary(g => g.Key, g => (
                    Observed: g.Count(x => x.Status is "ConfirmedAdhered" or "WithinLimit" or "CandidateBreach" or "ConfirmedBreach"),
                    Adhered: g.Count(x => x.Status is "ConfirmedAdhered" or "WithinLimit"),
                    Breach: g.Count(x => x.Status == "ConfirmedBreach")));

        return rules.Select(r =>
        {
            var overlap = rules.Any(other => other.Id != r.Id && other.Status == "active" && r.Status == "active"
                && string.Equals(other.LifeArea, r.LifeArea, StringComparison.OrdinalIgnoreCase)
                && string.Equals(other.RuleType, r.RuleType, StringComparison.OrdinalIgnoreCase));
            occCounts.TryGetValue(r.Id, out var c);
            return new AvoidanceRuleViewDto(r, overlap, c.Observed, c.Adhered, c.Breach);
        }).ToList();
    }

    public async Task<AvoidanceRule> CreateRuleAsync(
        Guid ownerId, CreateAvoidanceRuleRequest request, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(request.ClientId))
        {
            var existing = await db.AvoidanceRules.FirstOrDefaultAsync(
                r => r.OwnerId == ownerId && r.ClientId == request.ClientId, ct);
            if (existing is not null) return existing;
        }

        var ruleType = NormalizeRuleType(request.RuleType);
        var penaltyMode = NormalizePenaltyMode(request.PenaltyMode);
        if (request.PenaltyEnabled && IsProhibitedHealthScope(request.Title, request.Purpose, request.LifeArea))
            throw new DomainException("Health, sleep, diet, illness, and protected emergency scopes cannot be penalized.");

        if (ruleType == "ObserveOnly" && request.PenaltyEnabled)
            throw new DomainException("ObserveOnly rules cannot enable XP deductions.");

        if (ruleType == "DurationUpperLimit" && (!request.TargetMinutes.HasValue || request.TargetMinutes < 0))
            throw new DomainException("DurationUpperLimit requires non-negative TargetMinutes.");

        if (ruleType == "ProtectedWindow" && (!request.WindowStartTime.HasValue || !request.WindowEndTime.HasValue || request.WindowEndTime <= request.WindowStartTime))
            throw new DomainException("ProtectedWindow requires valid WindowStartTime < WindowEndTime.");

        var tz = await GetTimezoneAsync(ownerId, ct);
        var today = GetLocalDate(DateTimeOffset.UtcNow, tz);

        var rule = new AvoidanceRule
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            Purpose = request.Purpose?.Trim(),
            LifeArea = string.IsNullOrWhiteSpace(request.LifeArea) ? "habits" : request.LifeArea.Trim(),
            RuleType = ruleType,
            TargetMinutes = request.TargetMinutes,
            TargetCount = request.TargetCount,
            WindowStartTime = request.WindowStartTime,
            WindowEndTime = request.WindowEndTime,
            WeekdaysCsv = NormalizeWeekdays(request.WeekdaysCsv),
            TimezoneId = tz,
            EffectiveFrom = request.EffectiveFrom ?? today,
            EffectiveTo = request.EffectiveTo,
            ReplacementAction = request.ReplacementAction?.Trim(),
            PenaltyEnabled = request.PenaltyEnabled,
            PenaltyMode = request.PenaltyEnabled ? (penaltyMode == "ObserveOnly" ? "Fixed10" : penaltyMode) : "ObserveOnly",
            Status = "active",
            ClientId = request.ClientId?.Trim()
        };

        db.AvoidanceRules.Add(rule);
        await db.SaveChangesAsync(ct);
        return rule;
    }

    public async Task<AvoidanceRule> UpdateRuleAsync(
        Guid ownerId, Guid ruleId, UpdateAvoidanceRuleRequest request, CancellationToken ct)
    {
        var rule = await db.AvoidanceRules.FirstOrDefaultAsync(r => r.Id == ruleId && r.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Avoidance rule not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != rule.Version)
            throw new ConcurrencyException("Avoidance rule version mismatch.");

        var title = request.Title?.Trim() ?? rule.Title;
        var purpose = request.Purpose?.Trim() ?? rule.Purpose;
        var nextPenalty = request.PenaltyEnabled ?? rule.PenaltyEnabled;
        if (nextPenalty && IsProhibitedHealthScope(title, purpose, rule.LifeArea))
            throw new DomainException("Health, sleep, diet, illness, and protected emergency scopes cannot be penalized.");

        bool versionBumped = false;
        if (request.Title is not null) { rule.Title = title; versionBumped = true; }
        if (request.Purpose is not null) { rule.Purpose = purpose; }
        if (request.TargetMinutes.HasValue) { rule.TargetMinutes = request.TargetMinutes; versionBumped = true; }
        if (request.TargetCount.HasValue) { rule.TargetCount = request.TargetCount; versionBumped = true; }
        if (request.WindowStartTime.HasValue) { rule.WindowStartTime = request.WindowStartTime; versionBumped = true; }
        if (request.WindowEndTime.HasValue) { rule.WindowEndTime = request.WindowEndTime; versionBumped = true; }
        if (!string.IsNullOrWhiteSpace(request.WeekdaysCsv)) { rule.WeekdaysCsv = NormalizeWeekdays(request.WeekdaysCsv); versionBumped = true; }
        if (request.EffectiveTo.HasValue) rule.EffectiveTo = request.EffectiveTo;
        if (request.ReplacementAction is not null) rule.ReplacementAction = request.ReplacementAction.Trim();
        if (request.PenaltyEnabled.HasValue) { rule.PenaltyEnabled = request.PenaltyEnabled.Value; versionBumped = true; }
        if (!string.IsNullOrWhiteSpace(request.PenaltyMode)) { rule.PenaltyMode = NormalizePenaltyMode(request.PenaltyMode); versionBumped = true; }
        if (!string.IsNullOrWhiteSpace(request.Status))
        {
            var st = request.Status.Trim().ToLowerInvariant();
            if (st is not ("draft" or "active" or "paused" or "archived"))
                throw new DomainException("Invalid rule status.");
            rule.Status = st;
        }

        if (versionBumped) rule.RuleVersion++;
        rule.UpdatedAtUtc = DateTimeOffset.UtcNow;
        rule.Version++;
        await db.SaveChangesAsync(ct);
        return rule;
    }

    public async Task<IReadOnlyList<AvoidanceOccurrence>> GetOccurrencesAsync(
        Guid ownerId, DateOnly from, DateOnly to, Guid? ruleId, CancellationToken ct)
    {
        if (to < from) throw new DomainException("'to' date must be on or after 'from'.");
        if (to.DayNumber - from.DayNumber > 93) throw new DomainException("Occurrence range cannot exceed 93 days.");

        var tz = await GetTimezoneAsync(ownerId, ct);
        var today = GetLocalDate(DateTimeOffset.UtcNow, tz);
        return await EnsureOccurrencesRangeAsync(ownerId, from, to, ruleId, tz, today, ct);
    }

    public async Task<AvoidanceOccurrence> CheckInOccurrenceAsync(
        Guid ownerId, Guid occurrenceId, CheckInAvoidanceRequest request, CancellationToken ct)
    {
        var occ = await db.AvoidanceOccurrences.FirstOrDefaultAsync(o => o.Id == occurrenceId && o.OwnerId == ownerId, ct)
                  ?? throw new KeyNotFoundException("Avoidance occurrence not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != occ.Version)
            throw new ConcurrencyException("Occurrence version mismatch.");

        var rule = await db.AvoidanceRules.FirstOrDefaultAsync(r => r.Id == occ.RuleId && r.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Avoidance rule not found.");

        var status = request.Status.Trim();
        var mapped = status switch
        {
            "ConfirmedAdhered" or "Adhered" or "Avoided" => "ConfirmedAdhered",
            "WithinLimit" => "WithinLimit",
            "BreachOccurred" or "CandidateBreach" => "CandidateBreach",
            "Excused" => "Excused",
            "Rest" => "Rest",
            "Unobserved" or "Unknown" => "Unobserved",
            _ => throw new DomainException("Status must be ConfirmedAdhered, WithinLimit, BreachOccurred, Unobserved, Excused, or Rest.")
        };

        if (rule.RuleType == "DurationUpperLimit" && request.ObservedMinutes.HasValue && rule.TargetMinutes.HasValue)
        {
            if (mapped is "WithinLimit" or "ConfirmedAdhered" && request.ObservedMinutes.Value > rule.TargetMinutes.Value)
                mapped = "CandidateBreach";
        }

        var now = DateTimeOffset.UtcNow;
        occ.Status = mapped;
        occ.ObservedMinutes = request.ObservedMinutes;
        occ.ObservedCount = request.ObservedCount;
        occ.Notes = request.Notes?.Trim();
        occ.CheckedInAtUtc = now;
        occ.UpdatedAtUtc = now;
        occ.Version++;

        if (mapped == "CandidateBreach" && request.LogIncidentOnBreach)
        {
            var inc = new DisruptionIncident
            {
                OwnerId = ownerId,
                LocalDate = occ.LocalDate,
                TimezoneAtOccurrence = rule.TimezoneId,
                PrecisionMode = request.ObservedMinutes.HasValue ? "DurationOnly" : "Unknown",
                DurationMinutes = request.ObservedMinutes,
                Title = $"{rule.Title} breach",
                Category = "other",
                Description = request.Notes?.Trim(),
                Classification = "Avoidable",
                ReviewStatus = "PendingConfirmation",
                RuleId = rule.Id,
                SourceType = "occurrence",
                SourceId = occ.Id,
                EvidenceType = "Observed"
            };
            db.DisruptionIncidents.Add(inc);
            await CreateOrUpdateCandidateAssessmentAsync(ownerId, inc, rule, occ, ct);
        }

        await db.SaveChangesAsync(ct);
        return occ;
    }

    public async Task<IReadOnlyList<DisruptionIncident>> ListIncidentsAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, string? classification, string? category, Guid? ruleId, int limit, CancellationToken ct)
    {
        var query = db.DisruptionIncidents.Where(i => i.OwnerId == ownerId);
        if (from.HasValue) query = query.Where(i => i.LocalDate >= from.Value);
        if (to.HasValue) query = query.Where(i => i.LocalDate <= to.Value);
        if (!string.IsNullOrWhiteSpace(classification)) query = query.Where(i => i.Classification == classification.Trim());
        if (!string.IsNullOrWhiteSpace(category)) query = query.Where(i => i.Category == category.Trim());
        if (ruleId.HasValue) query = query.Where(i => i.RuleId == ruleId.Value);

        var take = Math.Clamp(limit <= 0 ? 50 : limit, 1, 200);
        return await query.OrderByDescending(i => i.LocalDate).ThenByDescending(i => i.CreatedAtUtc).Take(take).ToListAsync(ct);
    }

    public async Task<IncidentDetailDto> GetIncidentDetailAsync(Guid ownerId, Guid incidentId, CancellationToken ct)
    {
        var inc = await db.DisruptionIncidents.FirstOrDefaultAsync(i => i.Id == incidentId && i.OwnerId == ownerId, ct)
                  ?? throw new KeyNotFoundException("Disruption incident not found.");
        var links = await db.ImpactLinks.Where(l => l.OwnerId == ownerId && l.IncidentId == incidentId).ToListAsync(ct);
        var assessments = await db.BreachAssessments.Where(a => a.OwnerId == ownerId && a.PrimaryIncidentId == incidentId).ToListAsync(ct);
        return new IncidentDetailDto(inc, links, assessments);
    }

    public async Task<IncidentDetailDto> CreateIncidentAsync(
        Guid ownerId, CreateDisruptionIncidentRequest request, CancellationToken ct)
    {
        if (!string.IsNullOrWhiteSpace(request.ClientId))
        {
            var existing = await db.DisruptionIncidents.FirstOrDefaultAsync(
                i => i.OwnerId == ownerId && i.ClientId == request.ClientId, ct);
            if (existing is not null)
                return await GetIncidentDetailAsync(ownerId, existing.Id, ct);
        }

        var tz = await GetTimezoneAsync(ownerId, ct);
        var now = DateTimeOffset.UtcNow;
        var today = GetLocalDate(now, tz);
        var localDate = request.LocalDate ?? today;

        if (localDate > today)
            throw new DomainException("Future disruptions cannot be logged as actual incidents.");
        if (request.StartUtc.HasValue && request.StartUtc.Value > now.AddMinutes(5))
            throw new DomainException("StartUtc cannot be in the future.");
        if (request.EndUtc.HasValue && request.StartUtc.HasValue && request.EndUtc <= request.StartUtc)
            throw new DomainException("EndUtc must be after StartUtc.");

        var precision = NormalizePrecision(request.PrecisionMode);
        int? dur = request.DurationMinutes;
        if (precision == "Interval" && request.StartUtc.HasValue && request.EndUtc.HasValue)
        {
            dur = Math.Max(1, (int)Math.Round((request.EndUtc.Value - request.StartUtc.Value).TotalMinutes));
        }

        var classification = NormalizeClassification(request.Classification);
        var inc = new DisruptionIncident
        {
            OwnerId = ownerId,
            LocalDate = localDate,
            TimezoneAtOccurrence = tz,
            PrecisionMode = precision,
            StartUtc = request.StartUtc,
            EndUtc = request.EndUtc,
            DurationMinutes = dur,
            Title = request.Title.Trim(),
            Category = string.IsNullOrWhiteSpace(request.Category) ? "other" : request.Category.Trim().ToLowerInvariant(),
            Description = request.Description?.Trim(),
            TriggerNotes = request.TriggerNotes?.Trim(),
            Classification = classification,
            ReviewStatus = classification == "Avoidable" && request.RuleId.HasValue ? "PendingConfirmation" : "Reported",
            RuleId = request.RuleId,
            SourceType = request.SourceType?.Trim(),
            SourceId = request.SourceId,
            EvidenceType = NormalizeEvidenceType(request.EvidenceType),
            ClientId = request.ClientId?.Trim()
        };
        db.DisruptionIncidents.Add(inc);

        var links = new List<ImpactLink>();
        if (request.ImpactLinks is { Count: > 0 })
        {
            foreach (var l in request.ImpactLinks)
            {
                links.Add(BuildImpactLink(ownerId, inc.Id, l, localDate));
            }
            db.ImpactLinks.AddRange(links);
        }

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Discipline.IncidentLogged",
            Payload = JsonSerializer.Serialize(new { inc.Id, inc.OwnerId, inc.LocalDate, inc.Classification, inc.RuleId })
        });

        await db.SaveChangesAsync(ct);
        return new IncidentDetailDto(inc, links, []);
    }

    public async Task<IncidentDetailDto> UpdateIncidentAsync(
        Guid ownerId, Guid incidentId, UpdateDisruptionIncidentRequest request, CancellationToken ct)
    {
        var inc = await db.DisruptionIncidents.FirstOrDefaultAsync(i => i.Id == incidentId && i.OwnerId == ownerId, ct)
                  ?? throw new KeyNotFoundException("Disruption incident not found.");

        if (request.ExpectedVersion.HasValue && request.ExpectedVersion.Value != inc.Version)
            throw new ConcurrencyException("Incident version mismatch.");

        var oldDate = inc.LocalDate;
        var tz = inc.TimezoneAtOccurrence;
        var today = GetLocalDate(DateTimeOffset.UtcNow, tz);

        if (request.LocalDate.HasValue)
        {
            if (request.LocalDate.Value > today) throw new DomainException("LocalDate cannot be in the future.");
            inc.LocalDate = request.LocalDate.Value;
        }
        if (request.Title is not null) inc.Title = request.Title.Trim();
        if (request.PrecisionMode is not null) inc.PrecisionMode = NormalizePrecision(request.PrecisionMode);
        if (request.StartUtc.HasValue) inc.StartUtc = request.StartUtc;
        if (request.EndUtc.HasValue) inc.EndUtc = request.EndUtc;
        if (request.DurationMinutes.HasValue) inc.DurationMinutes = request.DurationMinutes;
        if (inc.PrecisionMode == "Interval" && inc.StartUtc.HasValue && inc.EndUtc.HasValue)
        {
            if (inc.EndUtc <= inc.StartUtc) throw new DomainException("EndUtc must be after StartUtc.");
            inc.DurationMinutes = Math.Max(1, (int)Math.Round((inc.EndUtc.Value - inc.StartUtc.Value).TotalMinutes));
        }
        if (request.Category is not null) inc.Category = request.Category.Trim().ToLowerInvariant();
        if (request.Description is not null) inc.Description = request.Description.Trim();
        if (request.TriggerNotes is not null) inc.TriggerNotes = request.TriggerNotes.Trim();
        if (request.Classification is not null) inc.Classification = NormalizeClassification(request.Classification);
        if (request.RuleId.HasValue) inc.RuleId = request.RuleId;
        if (request.EvidenceType is not null) inc.EvidenceType = NormalizeEvidenceType(request.EvidenceType);

        inc.ReviewStatus = "Corrected";
        inc.UpdatedAtUtc = DateTimeOffset.UtcNow;
        inc.Version++;

        // Re-evaluate existing assessments if evidence changed (e.g. duration reduced below limit -> reverse prior deduction!)
        var relatedAssessments = await db.BreachAssessments
            .Where(a => a.OwnerId == ownerId && (a.PrimaryIncidentId == inc.Id || (inc.RuleId.HasValue && a.RuleId == inc.RuleId.Value && a.LocalDate == oldDate)))
            .ToListAsync(ct);

        foreach (var a in relatedAssessments)
        {
            if (inc.Classification != "Avoidable")
            {
                a.Status = "Corrected";
                a.RawCandidateXp = 0;
            }
            else if (a.RuleId == inc.RuleId && inc.RuleId.HasValue)
            {
                var rule = await db.AvoidanceRules.FirstOrDefaultAsync(r => r.Id == inc.RuleId.Value && r.OwnerId == ownerId, ct);
                if (rule is not null)
                {
                    var newRaw = await ComputeRawCandidateXpAsync(ownerId, inc, rule, ct);
                    a.RawCandidateXp = newRaw;
                    a.LocalDate = inc.LocalDate;
                    a.EvidenceHash = ComputeEvidenceHash(inc, rule, newRaw);
                    if (newRaw == 0) a.Status = "Corrected";
                }
            }
            a.UpdatedAtUtc = DateTimeOffset.UtcNow;
            a.Version++;
        }

        await gamificationService.ReconcileDayImpactAsync(ownerId, oldDate, ct);
        if (inc.LocalDate != oldDate)
            await gamificationService.ReconcileDayImpactAsync(ownerId, inc.LocalDate, ct);

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Discipline.IncidentCorrected",
            Payload = JsonSerializer.Serialize(new { inc.Id, oldDate, inc.LocalDate, inc.DurationMinutes, inc.Classification })
        });

        await db.SaveChangesAsync(ct);
        return await GetIncidentDetailAsync(ownerId, inc.Id, ct);
    }

    public async Task VoidIncidentAsync(
        Guid ownerId, Guid incidentId, int? expectedVersion, string? reason, CancellationToken ct)
    {
        var inc = await db.DisruptionIncidents.FirstOrDefaultAsync(i => i.Id == incidentId && i.OwnerId == ownerId, ct)
                  ?? throw new KeyNotFoundException("Disruption incident not found.");

        if (expectedVersion.HasValue && expectedVersion.Value != inc.Version)
            throw new ConcurrencyException("Incident version mismatch.");

        inc.ReviewStatus = "Voided";
        inc.UpdatedAtUtc = DateTimeOffset.UtcNow;
        inc.Version++;

        var assessments = await db.BreachAssessments
            .Where(a => a.OwnerId == ownerId && a.PrimaryIncidentId == inc.Id)
            .ToListAsync(ct);

        foreach (var a in assessments)
        {
            a.Status = "Voided";
            a.RawCandidateXp = 0;
            a.DismissReason = reason?.Trim() ?? "Incident voided";
            a.UpdatedAtUtc = DateTimeOffset.UtcNow;
            a.Version++;
        }

        await gamificationService.ReconcileDayImpactAsync(ownerId, inc.LocalDate, ct);
        await db.SaveChangesAsync(ct);
    }

    public async Task<IReadOnlyList<ImpactLink>> AddImpactLinksAsync(
        Guid ownerId, Guid incidentId, IReadOnlyList<ImpactLinkInput> links, CancellationToken ct)
    {
        var inc = await db.DisruptionIncidents.FirstOrDefaultAsync(i => i.Id == incidentId && i.OwnerId == ownerId, ct)
                  ?? throw new KeyNotFoundException("Disruption incident not found.");

        var created = new List<ImpactLink>();
        foreach (var input in links)
        {
            var link = BuildImpactLink(ownerId, inc.Id, input, inc.LocalDate);
            created.Add(link);
            db.ImpactLinks.Add(link);
        }

        await db.SaveChangesAsync(ct);
        return created;
    }

    public async Task<EvaluateIncidentDto> EvaluateIncidentAsync(Guid ownerId, Guid incidentId, CancellationToken ct)
    {
        var inc = await db.DisruptionIncidents.FirstOrDefaultAsync(i => i.Id == incidentId && i.OwnerId == ownerId, ct)
                  ?? throw new KeyNotFoundException("Disruption incident not found.");

        var policyView = await gamificationService.GetImpactPolicyAsync(ownerId, ct);
        var policy = policyView.ActiveOrDefaultPolicy;
        var dayGross = Math.Max(0, await db.XpEntries
            .Where(x => x.OwnerId == ownerId && x.AttributedLocalDate == inc.LocalDate && (x.EntryType == "Earned" || x.EntryType == "EarnedReversal"))
            .SumAsync(x => x.Amount, ct));
        var dayCap = policy.IsEnabled
            ? Math.Min(policy.MaxDailyDeductionXp, Math.Min((dayGross * policy.MaxDailyFractionPercent) / 100, dayGross))
            : 0;

        if (inc.Classification != "Avoidable")
        {
            return new EvaluateIncidentDto(inc.Id, [], dayGross, dayCap, 0, policy.IsEnabled,
                $"Classification '{inc.Classification}' is neutral; no breach deduction applies.");
        }

        var candidateRules = await db.AvoidanceRules
            .Where(r => r.OwnerId == ownerId && r.Status == "active" && r.EffectiveFrom <= inc.LocalDate && (r.EffectiveTo == null || r.EffectiveTo >= inc.LocalDate))
            .ToListAsync(ct);

        if (inc.RuleId.HasValue)
            candidateRules = candidateRules.Where(r => r.Id == inc.RuleId.Value).ToList();

        var existingAssessments = await db.BreachAssessments
            .Where(a => a.OwnerId == ownerId && a.PrimaryIncidentId == inc.Id)
            .ToListAsync(ct);

        var resultAssessments = new List<BreachAssessment>();
        foreach (var rule in candidateRules)
        {
            if (rule.RuleType == "ProtectedWindow" && (inc.PrecisionMode != "Interval" || !inc.StartUtc.HasValue || !inc.EndUtc.HasValue))
                continue; // AIP-T04: untimed report never proves ProtectedWindow overlap

            if (rule.RuleType == "ProtectedWindow" && !DoesIntervalOverlapWindow(inc, rule))
                continue;

            var rawXp = await ComputeRawCandidateXpAsync(ownerId, inc, rule, ct);
            var groupKey = BuildChargeGroupKey(inc, rule);
            var hash = ComputeEvidenceHash(inc, rule, rawXp);

            var existing = existingAssessments.FirstOrDefault(a => a.RuleId == rule.Id)
                ?? await db.BreachAssessments.FirstOrDefaultAsync(
                    a => a.OwnerId == ownerId && a.LocalDate == inc.LocalDate && a.ChargeGroupKey == groupKey && a.RuleId == rule.Id && a.Status != "Voided", ct);

            if (existing is not null)
            {
                existing.RawCandidateXp = rawXp;
                existing.EvidenceHash = hash;
                existing.RuleVersion = rule.RuleVersion;
                existing.UpdatedAtUtc = DateTimeOffset.UtcNow;
                existing.Version++;
                resultAssessments.Add(existing);
            }
            else
            {
                var assessment = new BreachAssessment
                {
                    OwnerId = ownerId,
                    ChargeGroupKey = groupKey,
                    PrimaryIncidentId = inc.Id,
                    RuleId = rule.Id,
                    RuleVersion = rule.RuleVersion,
                    LocalDate = inc.LocalDate,
                    EvidenceHash = hash,
                    RawCandidateXp = rawXp,
                    Status = rawXp == 0 ? "Candidate" : "Candidate",
                    PenaltyStatus = !policy.IsEnabled || !rule.PenaltyEnabled ? "Disabled" : "PendingConfirmation",
                    PolicyVersion = policy.PolicyVersion
                };
                db.BreachAssessments.Add(assessment);
                resultAssessments.Add(assessment);
            }
        }

        inc.ReviewStatus = resultAssessments.Count > 0 ? "PendingConfirmation" : inc.ReviewStatus;
        await db.SaveChangesAsync(ct);

        var maxGroupPreview = resultAssessments.Count == 0 ? 0 : resultAssessments.Max(x => x.RawCandidateXp);
        var estApplied = policy.IsEnabled ? Math.Min(maxGroupPreview, dayCap) : 0;

        return new EvaluateIncidentDto(inc.Id, resultAssessments, dayGross, dayCap, estApplied, policy.IsEnabled, null);
    }

    public async Task<ConfirmAssessmentResultDto> ConfirmAssessmentAsync(
        Guid ownerId, Guid assessmentId, ConfirmBreachAssessmentRequest request, CancellationToken ct)
    {
        var assessment = await db.BreachAssessments.FirstOrDefaultAsync(a => a.Id == assessmentId && a.OwnerId == ownerId, ct)
                         ?? throw new KeyNotFoundException("Breach assessment not found.");

        if (assessment.Status == "Confirmed" && !string.IsNullOrWhiteSpace(request.IdempotencyKey))
        {
            var existingRec = await db.DailyImpactReconciliations
                .FirstOrDefaultAsync(r => r.OwnerId == ownerId && r.LocalDate == assessment.LocalDate, ct);
            return new ConfirmAssessmentResultDto(
                assessment,
                existingRec?.GrossEarnedXp ?? 0,
                existingRec?.CapXp ?? 0,
                existingRec?.AppliedDeductionXp ?? 0,
                existingRec?.NetXp ?? 0);
        }

        if (request.ExpectedVersion != assessment.Version)
            throw new ConcurrencyException("Breach assessment version mismatch.");
        if (!string.Equals(request.EvidenceHash, assessment.EvidenceHash, StringComparison.Ordinal))
            throw new DomainException("EvidenceHash mismatch; re-evaluate before confirming.");

        if (assessment.PrimaryIncidentId.HasValue)
        {
            var inc = await db.DisruptionIncidents.FirstOrDefaultAsync(i => i.Id == assessment.PrimaryIncidentId.Value && i.OwnerId == ownerId, ct);
            if (inc is not null)
            {
                if (!string.IsNullOrWhiteSpace(request.ClassificationOverride))
                    inc.Classification = NormalizeClassification(request.ClassificationOverride);
                inc.ReviewStatus = "Confirmed";
                inc.UpdatedAtUtc = DateTimeOffset.UtcNow;
                inc.Version++;
            }
        }

        assessment.Status = "Confirmed";
        assessment.ConfirmedAtUtc = DateTimeOffset.UtcNow;
        assessment.UpdatedAtUtc = DateTimeOffset.UtcNow;
        assessment.Version++;

        var rec = await gamificationService.ReconcileDayImpactAsync(ownerId, assessment.LocalDate, ct);

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Discipline.BreachConfirmed",
            Payload = JsonSerializer.Serialize(new { assessment.Id, assessment.LocalDate, assessment.RawCandidateXp, assessment.AppliedXp })
        });

        await db.SaveChangesAsync(ct);
        return new ConfirmAssessmentResultDto(assessment, rec.GrossEarnedXp, rec.CapXp, rec.AppliedDeductionXp, rec.NetXp);
    }

    public async Task<BreachAssessment> DismissAssessmentAsync(
        Guid ownerId, Guid assessmentId, DismissBreachAssessmentRequest request, CancellationToken ct)
    {
        var assessment = await db.BreachAssessments.FirstOrDefaultAsync(a => a.Id == assessmentId && a.OwnerId == ownerId, ct)
                         ?? throw new KeyNotFoundException("Breach assessment not found.");

        if (request.ExpectedVersion != assessment.Version)
            throw new ConcurrencyException("Breach assessment version mismatch.");

        assessment.Status = "Dismissed";
        assessment.RawCandidateXp = 0;
        assessment.DismissReason = request.Reason.Trim();
        assessment.UpdatedAtUtc = DateTimeOffset.UtcNow;
        assessment.Version++;

        if (assessment.PrimaryIncidentId.HasValue)
        {
            var inc = await db.DisruptionIncidents.FirstOrDefaultAsync(i => i.Id == assessment.PrimaryIncidentId.Value && i.OwnerId == ownerId, ct);
            if (inc is not null)
            {
                inc.ReviewStatus = "Dismissed";
                inc.UpdatedAtUtc = DateTimeOffset.UtcNow;
                inc.Version++;
            }
        }

        await gamificationService.ReconcileDayImpactAsync(ownerId, assessment.LocalDate, ct);
        await db.SaveChangesAsync(ct);
        return assessment;
    }

    public async Task<ImpactAnalyticsDto> GetImpactAnalyticsAsync(
        Guid ownerId, string period, DateOnly? from, DateOnly? to, string? lifeArea, Guid? ruleId, CancellationToken ct)
    {
        var tz = await GetTimezoneAsync(ownerId, ct);
        var today = GetLocalDate(DateTimeOffset.UtcNow, tz);

        var p = string.IsNullOrWhiteSpace(period) ? "weekly" : period.Trim().ToLowerInvariant();
        DateOnly end = to ?? today;
        DateOnly start = from ?? p switch
        {
            "daily" => end,
            "weekly" => end.AddDays(-6),
            "monthly" => new DateOnly(end.Year, end.Month, 1),
            "quarterly" => end.AddDays(-89),
            "yearly" => new DateOnly(end.Year, 1, 1),
            _ => end.AddDays(-6)
        };
        if (end < start) throw new DomainException("'to' date must be on or after 'from'.");

        var occQuery = db.AvoidanceOccurrences.Where(o => o.OwnerId == ownerId && o.LocalDate >= start && o.LocalDate <= end);
        if (ruleId.HasValue) occQuery = occQuery.Where(o => o.RuleId == ruleId.Value);
        var occs = await occQuery.ToListAsync(ct);

        var rulesMap = await db.AvoidanceRules.Where(r => r.OwnerId == ownerId).ToDictionaryAsync(r => r.Id, ct);
        if (!string.IsNullOrWhiteSpace(lifeArea))
        {
            var areaIds = rulesMap.Values.Where(r => string.Equals(r.LifeArea, lifeArea.Trim(), StringComparison.OrdinalIgnoreCase)).Select(r => r.Id).ToHashSet();
            occs = occs.Where(o => areaIds.Contains(o.RuleId)).ToList();
        }

        var eligible = occs.Count(o => o.Status is not ("Upcoming" or "Rest" or "Paused" or "Excused" or "NotApplicable"));
        var observed = occs.Count(o => o.Status is "ConfirmedAdhered" or "WithinLimit" or "CandidateBreach" or "ConfirmedBreach");
        var adhered = occs.Count(o => o.Status is "ConfirmedAdhered" or "WithinLimit");
        var coverage = eligible == 0 ? 0d : Math.Round(observed * 100d / eligible, 1);
        double? adherenceRate = observed == 0 ? null : Math.Round(adhered * 100d / observed, 1);

        var incQuery = db.DisruptionIncidents
            .Where(i => i.OwnerId == ownerId && i.LocalDate >= start && i.LocalDate <= end && i.ReviewStatus != "Voided" && i.ReviewStatus != "Dismissed");
        if (ruleId.HasValue) incQuery = incQuery.Where(i => i.RuleId == ruleId.Value);
        var incidents = await incQuery.OrderByDescending(i => i.LocalDate).ThenByDescending(i => i.CreatedAtUtc).ToListAsync(ct);
        var incIds = incidents.Select(i => i.Id).ToList();

        var links = incIds.Count == 0
            ? []
            : await db.ImpactLinks.Where(l => l.OwnerId == ownerId && incIds.Contains(l.IncidentId)).ToListAsync(ct);

        var distinctCommitments = links.Select(l => (l.TargetType, l.TargetId)).Distinct().Count();
        var confirmedMinutes = ComputeUnionIntervalOrAllocatedMinutes(links);
        var estimatedMinutes = links.Sum(l => l.EstimatedMinutes ?? 0);

        var assessments = await db.BreachAssessments
            .Where(a => a.OwnerId == ownerId && a.LocalDate >= start && a.LocalDate <= end && a.Status == "Confirmed")
            .ToListAsync(ct);
        if (ruleId.HasValue) assessments = assessments.Where(a => a.RuleId == ruleId.Value).ToList();

        var ledgerEntries = await db.XpEntries
            .Where(x => x.OwnerId == ownerId && x.AttributedLocalDate >= start && x.AttributedLocalDate <= end)
            .ToListAsync(ct);

        var grossXp = Math.Max(0, ledgerEntries.Where(x => x.EntryType is "Earned" or "EarnedReversal").Sum(x => x.Amount));
        var appliedXp = Math.Max(0, -ledgerEntries.Where(x => x.EntryType is "ImpactDeduction" or "ImpactAdjustment").Sum(x => x.Amount));
        var netXp = Math.Max(0, grossXp - appliedXp);
        var rawCandidate = assessments.Sum(a => a.RawCandidateXp);

        var byRule = assessments
            .GroupBy(a => a.RuleId)
            .Select(g => new RuleImpactBreakdownDto(
                g.Key,
                rulesMap.GetValueOrDefault(g.Key)?.Title ?? "Rule",
                g.Count(),
                g.Sum(x => x.RawCandidateXp),
                g.Sum(x => x.AppliedXp)))
            .ToList();

        return new ImpactAnalyticsDto(
            start, end, p, eligible, observed, coverage, adherenceRate,
            assessments.Count,
            incidents.Count(i => i.Classification == "Avoidable"),
            incidents.Count(i => i.Classification is "Unavoidable" or "Approved"),
            incidents.Count(i => i.Classification == "Uncertain"),
            distinctCommitments, confirmedMinutes, estimatedMinutes,
            grossXp, rawCandidate, appliedXp, netXp, byRule, incidents);
    }

    private async Task<List<AvoidanceOccurrence>> EnsureOccurrencesRangeAsync(
        Guid ownerId, DateOnly from, DateOnly to, Guid? ruleId, string tz, DateOnly today, CancellationToken ct)
    {
        var rulesQuery = db.AvoidanceRules
            .Where(r => r.OwnerId == ownerId && r.Status == "active" && r.EffectiveFrom <= to && (r.EffectiveTo == null || r.EffectiveTo >= from));
        if (ruleId.HasValue) rulesQuery = rulesQuery.Where(r => r.Id == ruleId.Value);
        var rules = await rulesQuery.ToListAsync(ct);

        var existingQuery = db.AvoidanceOccurrences
            .Where(o => o.OwnerId == ownerId && o.LocalDate >= from && o.LocalDate <= to);
        if (ruleId.HasValue) existingQuery = existingQuery.Where(o => o.RuleId == ruleId.Value);
        var existing = await existingQuery.ToListAsync(ct);

        var keys = existing.Select(o => o.OccurrenceKey).ToHashSet(StringComparer.Ordinal);
        bool added = false;

        foreach (var rule in rules)
        {
            var days = ParseWeekdays(rule.WeekdaysCsv);
            for (var d = from; d <= to; d = d.AddDays(1))
            {
                if (d < rule.EffectiveFrom || (rule.EffectiveTo.HasValue && d > rule.EffectiveTo.Value)) continue;
                if (!days.Contains(IsoWeekday(d))) continue;

                var key = $"{rule.Id}:{d:yyyy-MM-dd}";
                if (keys.Add(key))
                {
                    var occ = new AvoidanceOccurrence
                    {
                        OwnerId = ownerId,
                        RuleId = rule.Id,
                        RuleVersion = rule.RuleVersion,
                        OccurrenceKey = key,
                        LocalDate = d,
                        Status = d > today ? "Upcoming" : "Pending"
                    };
                    db.AvoidanceOccurrences.Add(occ);
                    existing.Add(occ);
                    added = true;
                }
            }
        }

        if (added) await db.SaveChangesAsync(ct);
        return existing.OrderBy(o => o.LocalDate).ThenBy(o => o.RuleId).ToList();
    }

    private async Task CreateOrUpdateCandidateAssessmentAsync(
        Guid ownerId, DisruptionIncident inc, AvoidanceRule rule, AvoidanceOccurrence? occ, CancellationToken ct)
    {
        var policyView = await gamificationService.GetImpactPolicyAsync(ownerId, ct);
        var rawXp = await ComputeRawCandidateXpAsync(ownerId, inc, rule, ct);
        var groupKey = BuildChargeGroupKey(inc, rule);
        var hash = ComputeEvidenceHash(inc, rule, rawXp);

        db.BreachAssessments.Add(new BreachAssessment
        {
            OwnerId = ownerId,
            ChargeGroupKey = groupKey,
            PrimaryIncidentId = inc.Id,
            PrimaryOccurrenceId = occ?.Id,
            RuleId = rule.Id,
            RuleVersion = rule.RuleVersion,
            LocalDate = inc.LocalDate,
            EvidenceHash = hash,
            RawCandidateXp = rawXp,
            Status = "Candidate",
            PenaltyStatus = policyView.ActiveOrDefaultPolicy.IsEnabled && rule.PenaltyEnabled ? "PendingConfirmation" : "Disabled",
            PolicyVersion = policyView.ActiveOrDefaultPolicy.PolicyVersion
        });
    }

    private async Task<int> ComputeRawCandidateXpAsync(
        Guid ownerId, DisruptionIncident inc, AvoidanceRule rule, CancellationToken ct)
    {
        if (!rule.PenaltyEnabled || rule.RuleType == "ObserveOnly" || inc.Classification != "Avoidable")
            return 0;

        if (rule.RuleType == "DurationUpperLimit" && rule.TargetMinutes.HasValue)
        {
            var totalMins = (await db.DisruptionIncidents
                .Where(i => i.OwnerId == ownerId && i.LocalDate == inc.LocalDate && i.RuleId == rule.Id
                            && i.ReviewStatus != "Voided" && i.ReviewStatus != "Dismissed" && i.Id != inc.Id)
                .SumAsync(i => i.DurationMinutes ?? 0, ct)) + (inc.DurationMinutes ?? 0);

            var overage = totalMins - rule.TargetMinutes.Value;
            if (overage <= 0) return 0;
            if (rule.PenaltyMode == "DurationOverageTier")
            {
                return overage switch
                {
                    <= 15 => 5,
                    <= 30 => 10,
                    _ => 20
                };
            }
        }

        return rule.PenaltyMode switch
        {
            "Fixed5" => 5,
            "Fixed10" => 10,
            "Fixed20" => 20,
            "DurationOverageTier" => inc.DurationMinutes switch
            {
                null => 0,
                <= 0 => 0,
                <= 15 => 5,
                <= 30 => 10,
                _ => 20
            },
            _ => 0
        };
    }

    private static string BuildChargeGroupKey(DisruptionIncident inc, AvoidanceRule rule)
    {
        if (rule.RuleType == "DurationUpperLimit")
            return $"rule_daily:{rule.Id}:{inc.LocalDate:yyyy-MM-dd}";
        if (!string.IsNullOrWhiteSpace(inc.SourceType) && inc.SourceId.HasValue)
            return $"src:{inc.SourceType}:{inc.SourceId.Value}";
        return $"inc:{inc.Id}";
    }

    private static bool DoesIntervalOverlapWindow(DisruptionIncident inc, AvoidanceRule rule)
    {
        if (!inc.StartUtc.HasValue || !inc.EndUtc.HasValue || !rule.WindowStartTime.HasValue || !rule.WindowEndTime.HasValue)
            return false;

        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(rule.TimezoneId);
            var localStart = TimeZoneInfo.ConvertTime(inc.StartUtc.Value, tz);
            var localEnd = TimeZoneInfo.ConvertTime(inc.EndUtc.Value, tz);
            var s = TimeOnly.FromDateTime(localStart.DateTime);
            var e = TimeOnly.FromDateTime(localEnd.DateTime);
            return s < rule.WindowEndTime.Value && e > rule.WindowStartTime.Value;
        }
        catch
        {
            return false;
        }
    }

    private static int ComputeUnionIntervalOrAllocatedMinutes(IReadOnlyList<ImpactLink> links)
    {
        var intervals = links
            .Where(l => l.VerifiedStartUtc.HasValue && l.VerifiedEndUtc.HasValue && l.VerifiedEndUtc > l.VerifiedStartUtc)
            .OrderBy(l => l.VerifiedStartUtc!.Value)
            .ToList();

        double totalSec = 0;
        if (intervals.Count > 0)
        {
            var curStart = intervals[0].VerifiedStartUtc!.Value;
            var curEnd = intervals[0].VerifiedEndUtc!.Value;
            for (var i = 1; i < intervals.Count; i++)
            {
                var nextS = intervals[i].VerifiedStartUtc!.Value;
                var nextE = intervals[i].VerifiedEndUtc!.Value;
                if (nextS <= curEnd)
                {
                    if (nextE > curEnd) curEnd = nextE;
                }
                else
                {
                    totalSec += (curEnd - curStart).TotalSeconds;
                    curStart = nextS;
                    curEnd = nextE;
                }
            }
            totalSec += (curEnd - curStart).TotalSeconds;
        }

        var intervalMins = (int)Math.Round(totalSec / 60d);
        var unintervaledConfirmed = links
            .Where(l => !l.VerifiedStartUtc.HasValue && l.ConfirmedMinutes.HasValue)
            .GroupBy(l => l.IncidentId)
            .Sum(g => g.Max(x => x.ConfirmedMinutes ?? 0));

        return intervalMins + unintervaledConfirmed;
    }

    private static ImpactLink BuildImpactLink(Guid ownerId, Guid incidentId, ImpactLinkInput input, DateOnly defaultDate)
    {
        if (input.VerifiedStartUtc.HasValue && input.VerifiedEndUtc.HasValue && input.VerifiedEndUtc <= input.VerifiedStartUtc)
            throw new DomainException("VerifiedEndUtc must be after VerifiedStartUtc.");

        return new ImpactLink
        {
            OwnerId = ownerId,
            IncidentId = incidentId,
            TargetType = input.TargetType.Trim().ToLowerInvariant(),
            TargetId = input.TargetId,
            AffectedDate = input.AffectedDate ?? defaultDate,
            Outcome = string.IsNullOrWhiteSpace(input.Outcome) ? "interrupted" : input.Outcome.Trim().ToLowerInvariant(),
            VerifiedStartUtc = input.VerifiedStartUtc,
            VerifiedEndUtc = input.VerifiedEndUtc,
            ConfirmedMinutes = input.ConfirmedMinutes,
            EstimatedMinutes = input.EstimatedMinutes,
            EvidenceType = NormalizeEvidenceType(input.EvidenceType),
            Notes = input.Notes?.Trim()
        };
    }

    private static string ComputeEvidenceHash(DisruptionIncident inc, AvoidanceRule rule, int rawXp)
    {
        var payload = $"{inc.Id}|{inc.Version}|{inc.LocalDate:yyyy-MM-dd}|{inc.Classification}|{inc.DurationMinutes}|{rule.Id}|{rule.RuleVersion}|{rawXp}";
        return Convert.ToHexStringLower(SHA256.HashData(Encoding.UTF8.GetBytes(payload)));
    }

    private static bool IsProhibitedHealthScope(string title, string? purpose, string lifeArea)
    {
        if (string.Equals(lifeArea, "health", StringComparison.OrdinalIgnoreCase))
            return true;
        var text = $"{title} {purpose}".ToLowerInvariant();
        return ProhibitedPenaltyKeywords.Any(text.Contains);
    }

    private static string NormalizeRuleType(string raw) => raw.Trim() switch
    {
        "AvoidEntirely" or "DurationUpperLimit" or "ProtectedWindow" or "CountLimit" or "SpecificAction" or "ObserveOnly" => raw.Trim(),
        _ => throw new DomainException("Invalid RuleType.")
    };

    private static string NormalizePenaltyMode(string raw) => raw.Trim() switch
    {
        "ObserveOnly" or "DurationOverageTier" or "Fixed5" or "Fixed10" or "Fixed20" => raw.Trim(),
        _ => throw new DomainException("Invalid PenaltyMode.")
    };

    private static string NormalizePrecision(string raw) => raw.Trim() switch
    {
        "Interval" or "DurationOnly" or "Unknown" => raw.Trim(),
        _ => throw new DomainException("PrecisionMode must be Interval, DurationOnly, or Unknown.")
    };

    private static string NormalizeClassification(string raw) => raw.Trim() switch
    {
        "Avoidable" or "Unavoidable" or "Approved" or "Uncertain" => raw.Trim(),
        _ => throw new DomainException("Classification must be Avoidable, Unavoidable, Approved, or Uncertain.")
    };

    private static string NormalizeEvidenceType(string raw) => raw.Trim() switch
    {
        "Observed" or "ReportedEstimate" or "Unknown" => raw.Trim(),
        _ => "ReportedEstimate"
    };

    private static string NormalizeWeekdays(string csv)
    {
        var days = ParseWeekdays(csv);
        return days.Count == 0 ? "1,2,3,4,5,6,7" : string.Join(",", days.OrderBy(x => x));
    }

    private static HashSet<int> ParseWeekdays(string csv)
    {
        var set = new HashSet<int>();
        foreach (var part in csv.Split(',', StringSplitOptions.RemoveEmptyEntries | StringSplitOptions.TrimEntries))
            if (int.TryParse(part, out var n) && n is >= 1 and <= 7) set.Add(n);
        return set;
    }

    private static int IsoWeekday(DateOnly d) => d.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)d.DayOfWeek;

    private async Task<string> GetTimezoneAsync(Guid ownerId, CancellationToken ct) =>
        await db.UserProfiles.Where(p => p.UserId == ownerId).Select(p => p.TimezoneId).FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

    private static DateOnly GetLocalDate(DateTimeOffset utc, string timezoneId)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, tz).Date);
        }
        catch
        {
            return DateOnly.FromDateTime(utc.UtcDateTime);
        }
    }
}
