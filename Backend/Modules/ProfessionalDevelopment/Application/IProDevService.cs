using System.ComponentModel.DataAnnotations;
using Backend.Modules.ProfessionalDevelopment.Domain;

namespace Backend.Modules.ProfessionalDevelopment.Application;

public sealed record LogPracticeRequest(
    [Required, MaxLength(48)] string PracticeType,
    [Required, MaxLength(200)] string Topic,
    [Range(1, 480)] int DurationMinutes,
    [Range(1, 5)] int? SelfRating = null,
    [MaxLength(2000)] string? Notes = null,
    DateTimeOffset? OccurredAtUtc = null);

public interface IProDevService
{
    Task<IReadOnlyList<PracticeSession>> ListAsync(Guid ownerId, CancellationToken ct);
    Task<PracticeSession> LogAsync(Guid ownerId, LogPracticeRequest request, CancellationToken ct);
}
