using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.AiAgent.Domain;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Discipline.Application;
using Backend.Modules.Focus.Application;
using Backend.Modules.Gamification.Application;
using Backend.Modules.Planning.Application;
using Backend.Modules.Reviews.Application;
using Backend.Modules.Tasks.Application;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.AiAgent.Application;

public sealed record CreateConversationRequest(
    [MaxLength(160)] string? Title = null,
    [MaxLength(64)] string? ModelId = null);

public sealed record SendMessageRequest([Required, MaxLength(4000)] string Content);

public sealed record SendMessageResponse(
    AiMessage UserMessage,
    AiMessage AssistantMessage,
    AiProposal? Proposal);

public sealed record ApproveProposalResponse(
    AiProposal Proposal,
    AiToolExecution Execution);

public sealed class AiAgentService(
    AppDbContext db,
    IAiProvider aiProvider,
    IPlanningService planningService,
    ISchedulingService schedulingService,
    IDisciplineService disciplineService,
    IGamificationService gamificationService,
    ITaskService taskService,
    ITimeManagementService timeManagementService,
    ITimeAnalyticsService timeAnalyticsService,
    IReviewService reviewService) : IAiAgentService
{
    private sealed record ExperimentPayload(
        string LifeArea,
        string ProblemSummary,
        string? BaselineMetric,
        string? TargetMetric,
        DateOnly? DueDate);

    public async Task<IReadOnlyList<AiConversation>> ListConversationsAsync(Guid ownerId, CancellationToken ct) =>
        await db.AiConversations
            .Where(c => c.OwnerId == ownerId && !c.IsArchived)
            .OrderByDescending(c => c.UpdatedAtUtc)
            .ToListAsync(ct);

    public async Task<AiConversation> CreateConversationAsync(Guid ownerId, CreateConversationRequest request, CancellationToken ct)
    {
        var conversation = new AiConversation
        {
            OwnerId = ownerId,
            Title = string.IsNullOrWhiteSpace(request.Title) ? "New conversation" : request.Title.Trim(),
            ModelId = string.IsNullOrWhiteSpace(request.ModelId) ? aiProvider.ProviderName : request.ModelId.Trim()
        };
        db.AiConversations.Add(conversation);
        await db.SaveChangesAsync(ct);
        return conversation;
    }

    public async Task<IReadOnlyList<AiMessage>> GetMessagesAsync(Guid ownerId, Guid conversationId, CancellationToken ct)
    {
        var owns = await db.AiConversations.AnyAsync(c => c.Id == conversationId && c.OwnerId == ownerId, ct);
        if (!owns) throw new KeyNotFoundException("Conversation not found.");

        return await db.AiMessages
            .Where(m => m.ConversationId == conversationId && m.OwnerId == ownerId)
            .OrderBy(m => m.CreatedAtUtc)
            .ToListAsync(ct);
    }

    public async Task<SendMessageResponse> SendMessageAsync(
        Guid ownerId, Guid conversationId, SendMessageRequest request, CancellationToken ct)
    {
        var conversation = await db.AiConversations.FirstOrDefaultAsync(
            c => c.Id == conversationId && c.OwnerId == ownerId, ct)
            ?? throw new KeyNotFoundException("Conversation not found.");

        var now = DateTimeOffset.UtcNow;
        var userMessage = new AiMessage
        {
            OwnerId = ownerId,
            ConversationId = conversationId,
            Role = "user",
            Content = request.Content.Trim(),
            CreatedAtUtc = now
        };
        db.AiMessages.Add(userMessage);

        // Owner-scoped context retrieval (never across owners)
        var activeGoalsCount = await db.Goals.CountAsync(g => g.OwnerId == ownerId && g.Status == "active", ct);
        var openTasksCount = await db.Tasks.CountAsync(t => t.OwnerId == ownerId && t.Status != "completed" && t.Status != "archived", ct);
        var recentContrib = await db.ActivityProjections.CountAsync(
            a => a.OwnerId == ownerId && a.LocalDate >= DateOnly.FromDateTime(DateTime.UtcNow.AddDays(-7)), ct);

        var timeCtx = await BuildTimeContextAsync(ownerId, ct);
        var siCtx = await BuildScheduleImpactContextAsync(ownerId, timeCtx?.Today, ct);
        var contextSummary = timeCtx is null
            ? $"ActiveGoals={activeGoalsCount};OpenTasks={openTasksCount};7dActivities={recentContrib}"
            : $"ActiveGoals={activeGoalsCount};OpenTasks={openTasksCount};7dActivities={recentContrib};AccountedToday={timeCtx.AccountedMinutes}m;UnknownToday={timeCtx.UnknownMinutes}m;FlexibleCap={timeCtx.NetFlexibleCapacityMinutes}m";

        var completion = await aiProvider.GenerateAsync(
            new AiCompletionRequest(ownerId, userMessage.Content, conversation.ModelId, contextSummary, timeCtx, siCtx), ct);

        var assistantMessage = new AiMessage
        {
            OwnerId = ownerId,
            ConversationId = conversationId,
            Role = "assistant",
            Content = completion.Content,
            ModelId = conversation.ModelId,
            TokensUsed = completion.TokensUsed,
            CreatedAtUtc = DateTimeOffset.UtcNow
        };
        db.AiMessages.Add(assistantMessage);

        AiProposal? proposal = null;
        if (completion.ProposedAction is not null)
        {
            proposal = new AiProposal
            {
                OwnerId = ownerId,
                ConversationId = conversationId,
                ProposalType = completion.ProposedAction.ProposalType,
                Summary = completion.ProposedAction.Summary,
                DiffJson = completion.ProposedAction.DiffJson,
                PayloadJson = completion.ProposedAction.PayloadJson,
                PayloadHash = HashPayload(completion.ProposedAction.PayloadJson),
                Status = "pending",
                ExpiresAtUtc = DateTimeOffset.UtcNow.AddHours(24)
            };
            db.AiProposals.Add(proposal);
        }

        conversation.UpdatedAtUtc = DateTimeOffset.UtcNow;
        conversation.Version++;
        await db.SaveChangesAsync(ct);

        return new SendMessageResponse(userMessage, assistantMessage, proposal);
    }

    public async Task<IReadOnlyList<AiProposal>> ListProposalsAsync(Guid ownerId, string? status, CancellationToken ct)
    {
        var query = db.AiProposals.Where(p => p.OwnerId == ownerId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(p => p.Status == status);
        return await query.OrderByDescending(p => p.CreatedAtUtc).Take(30).ToListAsync(ct);
    }

    public async Task<ApproveProposalResponse> ApproveProposalAsync(Guid ownerId, Guid proposalId, CancellationToken ct)
    {
        var proposal = await db.AiProposals.FirstOrDefaultAsync(p => p.Id == proposalId && p.OwnerId == ownerId, ct)
                       ?? throw new KeyNotFoundException("Proposal not found.");

        if (proposal.Status != "pending")
            throw new DomainException($"Proposal cannot be approved in status '{proposal.Status}'.", StatusCodes.Status409Conflict);

        var now = DateTimeOffset.UtcNow;
        if (proposal.ExpiresAtUtc <= now)
        {
            proposal.Status = "expired";
            await db.SaveChangesAsync(ct);
            throw new DomainException("Proposal has expired.", StatusCodes.Status409Conflict);
        }

        if (proposal.PayloadHash != HashPayload(proposal.PayloadJson))
            throw new DomainException("Proposal payload integrity check failed.", StatusCodes.Status409Conflict);

        proposal.Status = "approved";
        proposal.ApprovedAtUtc = now;

        string resultJson = await ExecuteProposalActionAsync(ownerId, proposal, ct);

        proposal.Status = "executed";
        proposal.ExecutedAtUtc = DateTimeOffset.UtcNow;
        proposal.UpdatedAtUtc = proposal.ExecutedAtUtc.Value;
        proposal.Version++;

        var execution = new AiToolExecution
        {
            OwnerId = ownerId,
            ConversationId = proposal.ConversationId,
            ProposalId = proposal.Id,
            ToolName = proposal.ProposalType,
            IdempotencyKey = proposal.Id.ToString(),
            Status = "succeeded",
            ResultJson = resultJson,
            ExecutedAtUtc = proposal.ExecutedAtUtc.Value
        };
        db.AiToolExecutions.Add(execution);

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "AiAgent.ProposalExecuted",
            Payload = JsonSerializer.Serialize(new { proposal.Id, proposal.OwnerId, proposal.ProposalType })
        });

        await db.SaveChangesAsync(ct);
        return new ApproveProposalResponse(proposal, execution);
    }

    public async Task<AiProposal> RejectProposalAsync(Guid ownerId, Guid proposalId, CancellationToken ct)
    {
        var proposal = await db.AiProposals.FirstOrDefaultAsync(p => p.Id == proposalId && p.OwnerId == ownerId, ct)
                       ?? throw new KeyNotFoundException("Proposal not found.");

        if (proposal.Status != "pending")
            throw new DomainException($"Proposal cannot be rejected in status '{proposal.Status}'.", StatusCodes.Status409Conflict);

        proposal.Status = "rejected";
        proposal.UpdatedAtUtc = DateTimeOffset.UtcNow;
        proposal.Version++;
        await db.SaveChangesAsync(ct);
        return proposal;
    }

    private async Task<string> ExecuteProposalActionAsync(Guid ownerId, AiProposal proposal, CancellationToken ct)
    {
        switch (proposal.ProposalType)
        {
            case "GeneratePlan":
            {
                var planReq = JsonSerializer.Deserialize<CreatePlanRequest>(proposal.PayloadJson)
                              ?? throw new DomainException("Invalid plan proposal payload.");
                var createdPlan = await planningService.CreatePlanAsync(ownerId, planReq, ct);
                return JsonSerializer.Serialize(new { PlanId = createdPlan.Id, createdPlan.Title });
            }
            case "CreateTask":
            {
                var taskReq = JsonSerializer.Deserialize<CreateTaskRequest>(proposal.PayloadJson)
                              ?? throw new DomainException("Invalid task proposal payload.");
                var createdTask = await taskService.CreateAsync(ownerId, taskReq, ct);
                return JsonSerializer.Serialize(new { TaskId = createdTask.Id, createdTask.Title });
            }
            case "LogActualTime":
            {
                var logReq = JsonSerializer.Deserialize<CreateTimeLogRequest>(proposal.PayloadJson)
                             ?? throw new DomainException("Invalid time log proposal payload.");
                var result = await timeManagementService.CreateLogAsync(
                    ownerId, logReq with { ClientId = $"ai_proposal:{proposal.Id}" }, ct);
                return JsonSerializer.Serialize(new { TimeLogId = result.Log.Id, result.Log.Title, result.OverlapDetected });
            }
            case "ProposeTimeBudget":
            {
                var budgetReq = JsonSerializer.Deserialize<UpsertTimeBudgetRequest>(proposal.PayloadJson)
                                ?? throw new DomainException("Invalid budget proposal payload.");
                if (budgetReq.CategoryId == Guid.Empty)
                {
                    var cats = await timeManagementService.ListCategoriesAsync(ownerId, false, ct);
                    var fallbackCat = cats.FirstOrDefault(c => c.Slug == "technical_learning") ?? cats.First();
                    budgetReq = budgetReq with { CategoryId = fallbackCat.Id };
                }
                var budget = await timeManagementService.UpsertBudgetAsync(ownerId, budgetReq, ct);
                return JsonSerializer.Serialize(new { BudgetId = budget.Id, budget.Minutes, budget.PeriodType });
            }
            case "ProposeTimeSavingExperiment":
            {
                var expReq = JsonSerializer.Deserialize<ExperimentPayload>(proposal.PayloadJson)
                             ?? throw new DomainException("Invalid experiment proposal payload.");
                var reviews = await reviewService.ListAsync(ownerId, null, null, ct);
                var targetReview = reviews.FirstOrDefault();
                if (targetReview is null)
                {
                    var end = DateOnly.FromDateTime(DateTime.UtcNow);
                    targetReview = await reviewService.CreateDraftAsync(
                        ownerId, new CreateReviewRequest("weekly", end.AddDays(-6), end), ct);
                }
                var created = await reviewService.CreateActionAsync(
                    ownerId,
                    new CreateImprovementActionRequest(
                        targetReview.Id,
                        expReq.LifeArea,
                        expReq.ProblemSummary,
                        expReq.BaselineMetric,
                        expReq.TargetMetric,
                        expReq.DueDate),
                    ct);
                return JsonSerializer.Serialize(new { ImprovementActionId = created.Id, created.ProblemSummary });
            }
            case "ScheduleBlock":
            {
                var blockReq = JsonSerializer.Deserialize<AddScheduleBlockRequest>(proposal.PayloadJson)
                               ?? throw new DomainException("Invalid schedule block proposal payload.");
                var plans = await planningService.ListPlansAsync(ownerId, ct);
                var activePlan = plans.FirstOrDefault(p => p.StartDate <= blockReq.Date && p.EndDate >= blockReq.Date)
                                 ?? plans.FirstOrDefault()
                                 ?? await planningService.CreatePlanAsync(
                                     ownerId,
                                     new CreatePlanRequest("Weekly Time Plan", null, "weekly", blockReq.Date, blockReq.Date.AddDays(6)),
                                     ct);
                var block = await planningService.AddScheduleBlockAsync(ownerId, activePlan.Id, blockReq, ct);
                return JsonSerializer.Serialize(new { ScheduleBlockId = block.Id, block.Title, block.Date });
            }
            case "ProposeScheduleDraft":
            {
                var draftReq = JsonSerializer.Deserialize<CreateScheduleDraftRequest>(proposal.PayloadJson)
                               ?? throw new DomainException("Invalid schedule draft proposal payload.");
                var created = await schedulingService.CreateDraftAsync(
                    ownerId, draftReq with { ClientRequestId = $"ai_proposal:{proposal.Id}" }, ct);
                return JsonSerializer.Serialize(new { DraftPlanId = created.Id, created.Title, created.StartDate, created.EndDate });
            }
            case "ProposeReplan":
            {
                var replanReq = JsonSerializer.Deserialize<ReplanRequest>(proposal.PayloadJson)
                                ?? throw new DomainException("Invalid replan proposal payload.");
                var result = await schedulingService.ReplanAsync(ownerId, replanReq, ct);
                return JsonSerializer.Serialize(new { result.MovedCount, result.UnplacedCount, result.UpdatedBlocks });
            }
            case "ProposeAvoidanceRule":
            {
                var ruleReq = JsonSerializer.Deserialize<CreateAvoidanceRuleRequest>(proposal.PayloadJson)
                              ?? throw new DomainException("Invalid avoidance rule proposal payload.");
                var rule = await disciplineService.CreateRuleAsync(
                    ownerId, ruleReq with { PenaltyEnabled = false, PenaltyMode = "ObserveOnly", ClientId = $"ai_proposal:{proposal.Id}" }, ct);
                return JsonSerializer.Serialize(new { RuleId = rule.Id, rule.Title, rule.RuleType, rule.PenaltyEnabled });
            }
            case "ProposeIncidentDraft":
            {
                var incReq = JsonSerializer.Deserialize<CreateDisruptionIncidentRequest>(proposal.PayloadJson)
                             ?? throw new DomainException("Invalid incident draft proposal payload.");
                var created = await disciplineService.CreateIncidentAsync(
                    ownerId, incReq with { ClientId = $"ai_proposal:{proposal.Id}" }, ct);
                return JsonSerializer.Serialize(new { IncidentId = created.Incident.Id, created.Incident.Title, created.Incident.Classification });
            }
            default:
                return "{}";
        }
    }

    private async Task<AiTimeContext?> BuildTimeContextAsync(Guid ownerId, CancellationToken ct)
    {
        try
        {
            var tz = await db.UserProfiles
                .Where(p => p.UserId == ownerId)
                .Select(p => p.TimezoneId)
                .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";
            var today = ResolveLocalToday(tz);

            var audit = await timeAnalyticsService.GetDayAuditAsync(ownerId, today, tz, ct);
            var weekly = await timeAnalyticsService.GetAnalyticsAsync(ownerId, "weekly", null, null, null, tz, ct);
            var categories = await timeManagementService.ListCategoriesAsync(ownerId, false, ct);

            var topCats = audit.Overview.PrimaryAllocation.Count == 0
                ? "none recorded today"
                : string.Join(", ", audit.Overview.PrimaryAllocation.Take(4).Select(c => $"{c.CategoryName} ({c.Minutes}m)"));

            var gaps = audit.UnknownGaps.Count == 0
                ? "none"
                : string.Join(", ", audit.UnknownGaps.Take(3).Select(g => $"{g.LocalStartTime:HH:mm}-{g.LocalEndTime:HH:mm} ({g.DurationMinutes}m)"));

            var screenSummary = weekly.Distractions.ObservedScreenMinutes > 0
                ? $"{weekly.Distractions.ObservedScreenMinutes}m total ({weekly.Distractions.UnwantedScreenMinutes}m unwanted)"
                : "no screen-time observations logged";

            var learningId = categories.FirstOrDefault(c => c.Slug == "technical_learning")?.Id;
            var projectId = categories.FirstOrDefault(c => c.Slug == "personal_projects")?.Id;

            return new AiTimeContext(
                today,
                audit.Overview.Timezone,
                audit.Overview.DayLengthMinutes,
                audit.Overview.ElapsedDayMinutes,
                audit.Overview.AccountedElapsedMinutes,
                audit.Overview.UnknownElapsedMinutes,
                audit.Overview.FutureMinutes,
                audit.Overview.UntimedReportedMinutes,
                audit.Overview.NetFlexibleCapacityMinutes,
                topCats,
                gaps,
                screenSummary,
                learningId,
                projectId);
        }
        catch
        {
            return null;
        }
    }

    private async Task<AiScheduleImpactContext?> BuildScheduleImpactContextAsync(
        Guid ownerId, DateOnly? localToday, CancellationToken ct)
    {
        try
        {
            var today = localToday ?? DateOnly.FromDateTime(DateTime.UtcNow);
            var dow = today.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)today.DayOfWeek;
            var weekStart = today.AddDays(-(dow - 1));

            var week = await schedulingService.GetWeeklyScheduleAsync(ownerId, weekStart, null, ct);
            var templates = await schedulingService.ListTemplatesAsync(ownerId, false, ct);
            var checklist = await disciplineService.GetDailyChecklistAsync(ownerId, today, ct);
            var impact = await disciplineService.GetImpactAnalyticsAsync(ownerId, "weekly", weekStart, weekStart.AddDays(6), null, null, ct);
            var policy = await gamificationService.GetImpactPolicyAsync(ownerId, ct);

            var todayCol = week.Days.FirstOrDefault(d => d.Date == today);
            return new AiScheduleImpactContext(
                weekStart,
                week.TotalNetFlexibleMinutes,
                week.TotalPlannedFlexibleMinutes,
                week.Conflicts.Count,
                todayCol?.PublishedBlocks.Count ?? 0,
                templates.FirstOrDefault(t => t.Template.IsDefault)?.Template.Id ?? templates.FirstOrDefault()?.Template.Id,
                checklist.ToAvoidOccurrences.Count,
                checklist.ToAvoidOccurrences.Count(o => o.Status == "Pending"),
                impact.GrossEarnedXp,
                impact.AppliedDeductionXp,
                impact.NetXp,
                impact.ConfirmedImpactedMinutes,
                policy.ActiveOrDefaultPolicy.IsEnabled);
        }
        catch
        {
            return null;
        }
    }

    private static DateOnly ResolveLocalToday(string timezoneId)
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

    private static string HashPayload(string payload)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(bytes);
    }
}
