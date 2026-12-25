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
                Content: "I have prepared a weekly plan proposal for your review. Please approve it to persist.",
                TokensUsed: 42,
                ProposedAction: proposal));
        }

        return Task.FromResult(new AiCompletionResponse(
            Content: $"Acknowledged: \"{request.UserMessage}\". (Deterministic mock provider; configure OpenAI/Gemini/Anthropic/Groq/Ollama for live LLM responses.)",
            TokensUsed: 24));
    }
}
