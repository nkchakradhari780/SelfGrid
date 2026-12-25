using Backend.Modules.AiAgent.Domain;

namespace Backend.Modules.AiAgent.Application;

public interface IAiAgentService
{
    Task<IReadOnlyList<AiConversation>> ListConversationsAsync(Guid ownerId, CancellationToken ct);
    Task<AiConversation> CreateConversationAsync(Guid ownerId, CreateConversationRequest request, CancellationToken ct);
    Task<IReadOnlyList<AiMessage>> GetMessagesAsync(Guid ownerId, Guid conversationId, CancellationToken ct);
    Task<SendMessageResponse> SendMessageAsync(Guid ownerId, Guid conversationId, SendMessageRequest request, CancellationToken ct);
    Task<IReadOnlyList<AiProposal>> ListProposalsAsync(Guid ownerId, string? status, CancellationToken ct);
    Task<ApproveProposalResponse> ApproveProposalAsync(Guid ownerId, Guid proposalId, CancellationToken ct);
    Task<AiProposal> RejectProposalAsync(Guid ownerId, Guid proposalId, CancellationToken ct);
}
