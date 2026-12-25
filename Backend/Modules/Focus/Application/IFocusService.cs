using System.ComponentModel.DataAnnotations;
using Backend.Modules.Focus.Domain;

namespace Backend.Modules.Focus.Application;

public sealed record StartFocusRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(32)] string Mode = "pomodoro",
    [MaxLength(64)] string LifeArea = "focus",
    Guid? TaskId = null,
    Guid? ProjectId = null,
    Guid? SkillId = null);

public interface IFocusService
{
    Task<IReadOnlyList<FocusSession>> ListAsync(Guid ownerId, CancellationToken ct);
    Task<FocusSession> StartAsync(Guid ownerId, StartFocusRequest request, CancellationToken ct);
    Task<FocusSession> PauseAsync(Guid ownerId, Guid sessionId, CancellationToken ct);
    Task<FocusSession> ResumeAsync(Guid ownerId, Guid sessionId, CancellationToken ct);
    Task<FocusSession> CompleteAsync(Guid ownerId, Guid sessionId, CancellationToken ct);
}
