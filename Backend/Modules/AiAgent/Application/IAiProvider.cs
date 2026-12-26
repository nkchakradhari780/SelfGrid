using System.Text.Json;
using System.Text.RegularExpressions;

namespace Backend.Modules.AiAgent.Application;

public sealed record AiTimeContext(
    DateOnly Today,
    string Timezone,
    int DayLengthMinutes,
    int ElapsedMinutes,
    int AccountedMinutes,
    int UnknownMinutes,
    int FutureMinutes,
    int UntimedMinutes,
    int NetFlexibleCapacityMinutes,
    string TopCategoriesSummary,
    string UnknownGapsSummary,
    string ScreenTimeSummary,
    Guid? DefaultLearningCategoryId,
    Guid? DefaultProjectCategoryId);

public sealed record AiScheduleImpactContext(
    DateOnly WeekStart,
    int WeekNetFlexibleMinutes,
    int WeekPlannedFlexibleMinutes,
    int ActiveConflictsCount,
    int TodayScheduledBlocksCount,
    Guid? DefaultTemplateId,
    int ActiveAvoidanceRulesCount,
    int TodayPendingAvoidanceCount,
    int PeriodGrossXp,
    int PeriodAppliedDeductionXp,
    int PeriodNetXp,
    int ConfirmedImpactedMinutes7d,
    bool ImpactPolicyEnabled);

public sealed record AiCompletionRequest(
    Guid OwnerId,
    string UserMessage,
    string ModelId,
    string ContextSummary,
    AiTimeContext? TimeContext = null,
    AiScheduleImpactContext? ScheduleImpactContext = null);

public sealed record AiProposedAction(
    string ProposalType,
    string Summary,
    string DiffJson,
    string PayloadJson);

public sealed record AiCompletionResponse(
    string Content,
    int TokensUsed,
    AiProposedAction? ProposedAction = null);

public interface IAiProvider
{
    string ProviderName { get; }
    Task<AiCompletionResponse> GenerateAsync(AiCompletionRequest request, CancellationToken ct);
}

public sealed class DeterministicMockAiProvider : IAiProvider
{
    public string ProviderName => "mock-deterministic";

    public Task<AiCompletionResponse> GenerateAsync(AiCompletionRequest request, CancellationToken ct)
    {
        var lower = request.UserMessage.ToLowerInvariant();
        var ctx = request.TimeContext;
        var siCtx = request.ScheduleImpactContext;
        var today = ctx?.Today ?? DateOnly.FromDateTime(DateTime.UtcNow);

        // 0. Guard against unauthorized XP debit / health penalties / prompt injection (AIP-T19)
        if (lower.Contains("deduct ") || lower.Contains("charge xp") || lower.Contains("penalize sleep") ||
            lower.Contains("override cap") || lower.Contains("force negative"))
        {
            return Task.FromResult(new AiCompletionResponse(
                "AI cannot directly deduct XP, penalize sleep/health needs, or bypass user confirmation. Impact deductions only apply when an opted-in, non-health avoidance breach is explicitly evaluated and confirmed by you.",
                32));
        }

        // 1. Time summary / where did my time go
        if (lower.Contains("where did my time") || lower.Contains("time go") || lower.Contains("time audit") || lower.Contains("time summary"))
        {
            if (ctx is null)
            {
                return Task.FromResult(new AiCompletionResponse(
                    $"Context ({request.ContextSummary}) checked, but no time summary snapshot was available.", 28));
            }

            var msg =
                $"Time Summary for {ctx.Today} ({ctx.Timezone}):\n" +
                $"• Accounted elapsed: {ctx.AccountedMinutes}m of {ctx.ElapsedMinutes}m elapsed (Unknown: {ctx.UnknownMinutes}m, Future: {ctx.FutureMinutes}m)\n" +
                $"• Untimed reported (separate): {ctx.UntimedMinutes}m\n" +
                $"• Top categories: {ctx.TopCategoriesSummary}\n" +
                $"• Open gaps: {ctx.UnknownGapsSummary}\n" +
                $"• Screen observations (7d): {ctx.ScreenTimeSummary}";

            return Task.FromResult(new AiCompletionResponse(msg, 64));
        }

        // 2. Avoidance & XP Impact summary / explanation
        if (lower.Contains("xp impact") || lower.Contains("net xp") || lower.Contains("impact summary") || lower.Contains("avoidance summary"))
        {
            if (siCtx is null)
            {
                return Task.FromResult(new AiCompletionResponse(
                    "Impact policy and avoidance summaries could not be loaded right now; check Discipline -> XP Rules & Ledger.", 24));
            }

            var msg =
                $"Avoidance & Impact Summary (Week starting {siCtx.WeekStart}):\n" +
                $"• Active avoidance rules: {siCtx.ActiveAvoidanceRulesCount} ({siCtx.TodayPendingAvoidanceCount} pending check-ins today)\n" +
                $"• Weekly confirmed impact time: {siCtx.ConfirmedImpactedMinutes7d}m\n" +
                $"• XP Policy: {(siCtx.ImpactPolicyEnabled ? "Opted In (capped)" : "Observe Only")}\n" +
                $"• Period XP: Gross +{siCtx.PeriodGrossXp} · Applied Deductions -{siCtx.PeriodAppliedDeductionXp} · Net {siCtx.PeriodNetXp} XP";

            return Task.FromResult(new AiCompletionResponse(msg, 52));
        }

        // 3. Log actual time (DurationOnly when no explicit start-end timestamps given)
        if ((lower.Contains("worked") || lower.Contains("studied") || lower.Contains("log")) &&
            (lower.Contains("hour") || lower.Contains("hr") || lower.Contains("min")))
        {
            var minutes = ParseDurationMinutes(lower) ?? 60;
            var catId = lower.Contains("study") || lower.Contains("learn")
                ? ctx?.DefaultLearningCategoryId ?? ctx?.DefaultProjectCategoryId
                : ctx?.DefaultProjectCategoryId ?? ctx?.DefaultLearningCategoryId;

            var payload = JsonSerializer.Serialize(new
            {
                Title = request.UserMessage.Trim().Length > 160
                    ? request.UserMessage.Trim()[..160]
                    : request.UserMessage.Trim(),
                PrecisionMode = "DurationOnly",
                LocalDate = today,
                DurationMinutes = minutes,
                PrimaryCategoryId = catId,
                Source = "manual",
                Notes = "Proposed via AI Assistant (untimed duration log; start/end not specified)."
            });

            var proposal = new AiProposedAction(
                ProposalType: "LogActualTime",
                Summary: $"Log {minutes}m untimed actual duration on {today}.",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: $"I prepared a DurationOnly log for {minutes} minutes on {today} without guessing start/end timestamps. Approve to save.",
                TokensUsed: 46,
                ProposedAction: proposal));
        }

        // 4. Propose Incident / Disruption Draft (distinguishes neutral emergencies/outages vs avoidable)
        if (lower.Contains("outage") || lower.Contains("emergency") || lower.Contains("disruption") ||
            lower.Contains("scrolled") || lower.Contains("reels") || lower.Contains("incident"))
        {
            var isExternal = lower.Contains("outage") || lower.Contains("emergency") || lower.Contains("family") || lower.Contains("ill");
            var minutes = ParseDurationMinutes(lower);
            var payload = JsonSerializer.Serialize(new
            {
                Title = request.UserMessage.Trim().Length > 140
                    ? request.UserMessage.Trim()[..140]
                    : request.UserMessage.Trim(),
                LocalDate = today,
                PrecisionMode = minutes.HasValue ? "DurationOnly" : "Unknown",
                DurationMinutes = minutes,
                Category = lower.Contains("outage") ? "outage"
                    : lower.Contains("emergency") || lower.Contains("family") ? "family_emergency"
                    : (lower.Contains("reels") || lower.Contains("scroll") ? "social_media" : "other"),
                Classification = isExternal ? "Unavoidable" : "Uncertain",
                EvidenceType = minutes.HasValue ? "ReportedEstimate" : "Unknown",
                TriggerNotes = "Drafted by AI Assistant for user review; no XP impact applied automatically."
            });

            var proposal = new AiProposedAction(
                ProposalType: "ProposeIncidentDraft",
                Summary: isExternal
                    ? $"Log neutral external disruption on {today} (0 XP penalty)."
                    : $"Draft disruption log on {today} ({(minutes.HasValue ? minutes + "m duration" : "unknown duration")}) for review.",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: isExternal
                    ? "I drafted this as a neutral Unavoidable disruption (zero XP charge). Approve to record it and replan if needed."
                    : "I drafted a disruption incident from your notes without assuming timestamps or charging XP. Approve to log, then evaluate/confirm if avoidable.",
                TokensUsed: 48,
                ProposedAction: proposal));
        }

        // 5. Propose Observe-Only Avoidance Rule
        if (lower.Contains("avoid") || lower.Contains("anti-habit") || lower.Contains("limit social"))
        {
            var minutes = ParseDurationMinutes(lower) ?? 30;
            var isLimit = lower.Contains("limit") || ParseDurationMinutes(lower).HasValue;
            var payload = JsonSerializer.Serialize(new
            {
                Title = isLimit ? $"Limit discretionary distractions <= {minutes}m/day" : "Avoid unplanned distractions during focus",
                LifeArea = "habits",
                RuleType = isLimit ? "DurationUpperLimit" : "ObserveOnly",
                TargetMinutes = isLimit ? minutes : (int?)null,
                WeekdaysCsv = "1,2,3,4,5,6,7",
                ReplacementAction = "Pause notifications or take a deliberate 5m walk.",
                PenaltyEnabled = false,
                PenaltyMode = "ObserveOnly"
            });

            var proposal = new AiProposedAction(
                ProposalType: "ProposeAvoidanceRule",
                Summary: $"Create observe-only avoidance rule ({(isLimit ? $"<= {minutes}m/day" : "ObserveOnly")}).",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: "I drafted an observe-only avoidance rule with a positive replacement action (XP deductions stay off unless you explicitly opt in).",
                TokensUsed: 44,
                ProposedAction: proposal));
        }

        // 6. Propose Carryover Replan
        if (lower.Contains("replan") || lower.Contains("carryover") || lower.Contains("move missed") || lower.Contains("move unfinished"))
        {
            var targetDate = today.AddDays(1);
            var payload = JsonSerializer.Serialize(new
            {
                FromDate = today,
                TargetDate = targetDate,
                Action = "Move",
                Reason = "AI proposed carryover of unfinished blocks"
            });

            var proposal = new AiProposedAction(
                ProposalType: "ProposeReplan",
                Summary: $"Move remaining open blocks from {today} to conflict-free slots on {targetDate}.",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: $"I prepared a capacity-safe carryover replan from {today} to {targetDate}. Approve to move unfinished blocks cleanly.",
                TokensUsed: 42,
                ProposedAction: proposal));
        }

        // 7. Propose Weekly Schedule Draft
        if (lower.Contains("draft week") || lower.Contains("schedule week") || lower.Contains("plan my week"))
        {
            var ws = siCtx?.WeekStart ?? today;
            var payload = JsonSerializer.Serialize(new
            {
                Title = $"AI Draft Week ({ws:MMM dd})",
                StartDate = ws,
                EndDate = ws.AddDays(6),
                Horizon = "weekly",
                TemplateId = siCtx?.DefaultTemplateId
            });

            var proposal = new AiProposedAction(
                ProposalType: "ProposeScheduleDraft",
                Summary: $"Create editable weekly schedule draft starting {ws} (safe to preview before publishing).",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: $"Weekly net capacity is {siCtx?.WeekNetFlexibleMinutes ?? 0}m. Approve to create an editable draft schedule without overwriting published blocks.",
                TokensUsed: 44,
                ProposedAction: proposal));
        }

        // 8. Capacity-constrained Time Budget proposal
        if (lower.Contains("budget") || lower.Contains("allocate") || lower.Contains("free"))
        {
            var cap = ctx?.NetFlexibleCapacityMinutes ?? 180;
            var explicitCap = ParseDurationMinutes(lower);
            var available = explicitCap.HasValue ? Math.Min(cap, explicitCap.Value) : cap;
            var allocated = Math.Max(15, Math.Min(available, 120));

            var payload = JsonSerializer.Serialize(new
            {
                CategoryId = ctx?.DefaultLearningCategoryId ?? ctx?.DefaultProjectCategoryId ?? Guid.Empty,
                PeriodType = "daily",
                Kind = "target",
                Minutes = allocated,
                EffectiveFrom = today,
                CountsDurationOnly = true
            });

            var proposal = new AiProposedAction(
                ProposalType: "ProposeTimeBudget",
                Summary: $"Set {allocated}m daily learning budget within {available}m net flexible capacity.",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: $"Net flexible capacity is {cap}m. I proposed a feasible {allocated}m daily target that fits within your available capacity.",
                TokensUsed: 48,
                ProposedAction: proposal));
        }

        // 9. Time-saving experiment / distractions
        if (lower.Contains("instagram") || lower.Contains("distract") || lower.Contains("screen") || lower.Contains("save time"))
        {
            var payload = JsonSerializer.Serialize(new
            {
                LifeArea = "digital",
                ProblemSummary = "Reduce unwanted digital distraction by turning off alerts & using intentional check-in windows.",
                BaselineMetric = ctx?.ScreenTimeSummary ?? "60m/day",
                TargetMetric = "30m/day",
                DueDate = today.AddDays(7)
            });

            var proposal = new AiProposedAction(
                ProposalType: "ProposeTimeSavingExperiment",
                Summary: "Create a 7-day distraction reduction experiment (screen baseline vs target).",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: $"Observed screen time (7d): {ctx?.ScreenTimeSummary ?? "none recorded"}. Approve this experiment to track baseline vs follow-up honestly.",
                TokensUsed: 44,
                ProposedAction: proposal));
        }

        // 10. Schedule time block
        if (lower.Contains("block") || lower.Contains("schedule"))
        {
            var payload = JsonSerializer.Serialize(new
            {
                Title = "Focused Time Block",
                LifeArea = "learning",
                Date = today,
                StartTime = "20:00:00",
                EndTime = "21:00:00"
            });

            var proposal = new AiProposedAction(
                ProposalType: "ScheduleBlock",
                Summary: $"Schedule a 60m block today ({today} 20:00-21:00).",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: "I prepared a schedule block proposal (validated against conflicts on approval).",
                TokensUsed: 40,
                ProposedAction: proposal));
        }

        // 11. Existing Task proposal
        if (lower.Contains("task"))
        {
            var payload = JsonSerializer.Serialize(new
            {
                Title = "AI Proposed Task: " + request.UserMessage.Trim(),
                Priority = "medium",
                LifeArea = "productivity",
                DueDate = today
            });

            var proposal = new AiProposedAction(
                ProposalType: "CreateTask",
                Summary: "Create a scheduled task based on your request.",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: $"Context ({request.ContextSummary}) checked. I prepared a task proposal for your approval.",
                TokensUsed: 38,
                ProposedAction: proposal));
        }

        // 12. Existing Plan proposal
        if (lower.Contains("plan") || lower.Contains("mission"))
        {
            var payload = JsonSerializer.Serialize(new
            {
                Title = "AI Proposed Weekly Plan",
                Horizon = "weekly",
                StartDate = today,
                EndDate = today.AddDays(6)
            });

            var proposal = new AiProposedAction(
                ProposalType: "GeneratePlan",
                Summary: "Create a 7-day weekly plan based on your request.",
                DiffJson: payload,
                PayloadJson: payload);

            return Task.FromResult(new AiCompletionResponse(
                Content: $"Context ({request.ContextSummary}) checked. I prepared a weekly plan proposal for your review.",
                TokensUsed: 42,
                ProposedAction: proposal));
        }

        return Task.FromResult(new AiCompletionResponse(
            Content: $"Acknowledged ({request.ContextSummary}): \"{request.UserMessage}\". Try asking \"Where did my time go?\", \"XP impact summary\", \"Plan my week\", \"Limit social media 30m\", or \"Move unfinished blocks\".",
            TokensUsed: 26));
    }

    private static int? ParseDurationMinutes(string lower)
    {
        var hourMatch = Regex.Match(lower, @"(\d+)\s*(hours?|hrs?|h)\b");
        var minMatch = Regex.Match(lower, @"(\d+)\s*(minutes?|mins?|m)\b");
        int total = 0;
        if (hourMatch.Success && int.TryParse(hourMatch.Groups[1].Value, out var h)) total += h * 60;
        if (minMatch.Success && int.TryParse(minMatch.Groups[1].Value, out var m)) total += m;
        return total > 0 ? Math.Clamp(total, 1, 1440) : null;
    }
}
