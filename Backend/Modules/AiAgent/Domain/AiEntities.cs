using Backend.BuildingBlocks.Persistence;

namespace Backend.Modules.AiAgent.Domain;

public sealed class AiConversation : BaseEntity
{
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = "New conversation";
    public string ModelId { get; set; } = "mock-deterministic";
    public bool IsArchived { get; set; }
}

public sealed class AiMessage
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public Guid ConversationId { get; set; }
    public string Role { get; set; } = "user"; // user, assistant, tool
    public string Content { get; set; } = string.Empty;
    public string? ModelId { get; set; }
    public int TokensUsed { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class AiMemory
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public string Content { get; set; } = string.Empty;
    public string SourceType { get; set; } = "preference";
    public string ModelVersion { get; set; } = "v1";
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class AiProposal : BaseEntity
{
    public Guid OwnerId { get; set; }
    public Guid ConversationId { get; set; }
    public string ProposalType { get; set; } = "GeneratePlan"; // GeneratePlan, CreateTask
    public string Summary { get; set; } = string.Empty;
    public string DiffJson { get; set; } = "{}";
    public string PayloadJson { get; set; } = "{}";
    public string PayloadHash { get; set; } = string.Empty;
    public int ExpectedVersion { get; set; } = 1;
    public string Status { get; set; } = "pending"; // pending, approved, rejected, executed, expired
    public DateTimeOffset ExpiresAtUtc { get; set; }
    public DateTimeOffset? ApprovedAtUtc { get; set; }
    public DateTimeOffset? ExecutedAtUtc { get; set; }
}

public sealed class AiToolExecution
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public Guid ConversationId { get; set; }
    public Guid? ProposalId { get; set; }
    public string ToolName { get; set; } = string.Empty;
    public string IdempotencyKey { get; set; } = string.Empty;
    public string Status { get; set; } = "succeeded";
    public string ResultJson { get; set; } = "{}";
    public DateTimeOffset ExecutedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
