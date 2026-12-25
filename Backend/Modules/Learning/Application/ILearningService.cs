using System.ComponentModel.DataAnnotations;
using Backend.Modules.Learning.Domain;

namespace Backend.Modules.Learning.Application;

public sealed record CreateSkillRequest(
    [Required, MaxLength(120)] string Name,
    [MaxLength(64)] string Category = "technical",
    [Range(1, 10000)] int TargetHours = 50);

public sealed record LogLearningSessionRequest(
    [Required, MaxLength(200)] string Topic,
    [Range(1, 1440)] int DurationMinutes,
    DateTimeOffset? OccurredAtUtc = null);

public interface ILearningService
{
    Task<IReadOnlyList<Skill>> ListSkillsAsync(Guid ownerId, CancellationToken ct);
    Task<Skill> CreateSkillAsync(Guid ownerId, CreateSkillRequest request, CancellationToken ct);
    Task<LearningSession> LogSessionAsync(Guid ownerId, Guid skillId, LogLearningSessionRequest request, CancellationToken ct);
}
