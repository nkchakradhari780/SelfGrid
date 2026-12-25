using Backend.BuildingBlocks.Security;
using Backend.Modules.AiAgent.Application;
using Backend.Modules.AiAgent.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.AiAgent.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/ai")]
public sealed class AiController(IAiAgentService aiAgentService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("conversations")]
    public async Task<ActionResult<IReadOnlyList<AiConversation>>> ListConversations(CancellationToken ct) =>
        Ok(await aiAgentService.ListConversationsAsync(currentUser.GetRequiredUserId(), ct));

    [HttpPost("conversations")]
    public async Task<ActionResult<AiConversation>> CreateConversation(
        [FromBody] CreateConversationRequest request, CancellationToken ct) =>
        Ok(await aiAgentService.CreateConversationAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpGet("conversations/{conversationId:guid}/messages")]
    public async Task<ActionResult<IReadOnlyList<AiMessage>>> GetMessages(Guid conversationId, CancellationToken ct) =>
        Ok(await aiAgentService.GetMessagesAsync(currentUser.GetRequiredUserId(), conversationId, ct));

    [HttpPost("conversations/{conversationId:guid}/messages")]
    public async Task<ActionResult<SendMessageResponse>> SendMessage(
        Guid conversationId, [FromBody] SendMessageRequest request, CancellationToken ct) =>
        Ok(await aiAgentService.SendMessageAsync(currentUser.GetRequiredUserId(), conversationId, request, ct));

    [HttpGet("actions")]
    public async Task<ActionResult<IReadOnlyList<AiProposal>>> ListProposals(
        [FromQuery] string? status = null, CancellationToken ct = default) =>
        Ok(await aiAgentService.ListProposalsAsync(currentUser.GetRequiredUserId(), status, ct));

    [HttpPost("actions/{proposalId:guid}/approve")]
    public async Task<ActionResult<ApproveProposalResponse>> Approve(Guid proposalId, CancellationToken ct) =>
        Ok(await aiAgentService.ApproveProposalAsync(currentUser.GetRequiredUserId(), proposalId, ct));

    [HttpPost("actions/{proposalId:guid}/reject")]
    public async Task<ActionResult<AiProposal>> Reject(Guid proposalId, CancellationToken ct) =>
        Ok(await aiAgentService.RejectProposalAsync(currentUser.GetRequiredUserId(), proposalId, ct));
}
