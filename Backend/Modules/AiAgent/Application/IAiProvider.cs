using System.Text.Json;

namespace Backend.Modules.AiAgent.Application;

public sealed record AiCompletionRequest(
    Guid OwnerId,
    string UserMessage,
    string ModelId,
    string ContextSummary);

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
        if (lower.Contains("task"))
        {
            var payload = JsonSerializer.Serialize(new
            {
                Title = "AI Proposed Task: " + request.UserMessage.Trim(),
                Priority = "medium",
                LifeArea = "productivity",
                DueDate = DateOnly.FromDateTime(DateTime.UtcNow)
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

        if (lower.Contains("plan") || lower.Contains("mission"))
        {
            var payload = JsonSerializer.Serialize(new
            {
                Title = "AI Proposed Weekly Plan",
                Horizon = "weekly",
                StartDate = DateOnly.FromDateTime(DateTime.UtcNow),
                EndDate = DateOnly.FromDateTime(DateTime.UtcNow.AddDays(6))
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
            Content: $"Acknowledged ({request.ContextSummary}): \"{request.UserMessage}\". (Mock provider; configure OpenAI/Gemini/Anthropic/Groq/Ollama for live LLM responses.)",
            TokensUsed: 24));
    }
}
