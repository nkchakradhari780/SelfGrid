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

public sealed record CreateTopicRequest(
    [Required, MaxLength(200)] string Title,
    int OrderIndex = 0);

public sealed record UpdateTopicStatusRequest(
    [Required, MaxLength(32)] string Status);

public sealed record CreateAssessmentRequest(
    [Required, MaxLength(200)] string Title,
    [Range(0, 100)] decimal ScorePercent);

public sealed record SkillDetailDto(
    Skill Skill,
    IReadOnlyList<LearningTopic> Topics,
    IReadOnlyList<LearningSession> Sessions,
    IReadOnlyList<LearningAssessment> Assessments);

public interface ILearningService
{
    Task<IReadOnlyList<Skill>> ListSkillsAsync(Guid ownerId, CancellationToken ct);
    Task<SkillDetailDto> GetSkillDetailAsync(Guid ownerId, Guid skillId, CancellationToken ct);
    Task<Skill> CreateSkillAsync(Guid ownerId, CreateSkillRequest request, CancellationToken ct);
    Task<LearningSession> LogSessionAsync(Guid ownerId, Guid skillId, LogLearningSessionRequest request, CancellationToken ct);
    Task<LearningTopic> AddTopicAsync(Guid ownerId, Guid skillId, CreateTopicRequest request, CancellationToken ct);
    Task<LearningTopic> UpdateTopicStatusAsync(Guid ownerId, Guid skillId, Guid topicId, UpdateTopicStatusRequest request, CancellationToken ct);
    Task<LearningAssessment> AddAssessmentAsync(Guid ownerId, Guid skillId, CreateAssessmentRequest request, CancellationToken ct);
}
