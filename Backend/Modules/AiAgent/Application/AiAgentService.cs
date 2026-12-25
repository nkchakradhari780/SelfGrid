using System.ComponentModel.DataAnnotations;
using System.Security.Cryptography;
using System.Text;
using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.AiAgent.Domain;
using Backend.Modules.Planning.Application;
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
    ITaskService taskService) : IAiAgentService
{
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
        var contextSummary = $"ActiveGoals={activeGoalsCount};OpenTasks={openTasksCount};7dActivities={recentContrib}";

        var completion = await aiProvider.GenerateAsync(
            new AiCompletionRequest(ownerId, userMessage.Content, conversation.ModelId, contextSummary), ct);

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

        string resultJson = "{}";
        if (proposal.ProposalType == "GeneratePlan")
        {
            var planReq = JsonSerializer.Deserialize<CreatePlanRequest>(proposal.PayloadJson)
                          ?? throw new DomainException("Invalid plan proposal payload.");
            var createdPlan = await planningService.CreatePlanAsync(ownerId, planReq, ct);
            resultJson = JsonSerializer.Serialize(new { PlanId = createdPlan.Id, createdPlan.Title });
        }
        else if (proposal.ProposalType == "CreateTask")
        {
            var taskReq = JsonSerializer.Deserialize<CreateTaskRequest>(proposal.PayloadJson)
                          ?? throw new DomainException("Invalid task proposal payload.");
            var createdTask = await taskService.CreateAsync(ownerId, taskReq, ct);
            resultJson = JsonSerializer.Serialize(new { TaskId = createdTask.Id, createdTask.Title });
        }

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

    private static string HashPayload(string payload)
    {
        var bytes = SHA256.HashData(Encoding.UTF8.GetBytes(payload));
        return Convert.ToHexString(bytes);
    }
}
