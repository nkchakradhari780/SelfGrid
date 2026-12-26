using System.ComponentModel.DataAnnotations;
using Backend.Modules.Focus.Domain;

namespace Backend.Modules.Focus.Application;

public sealed record StartFocusRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(32)] string Mode = "pomodoro",
    [MaxLength(64)] string LifeArea = "focus",
    Guid? PrimaryCategoryId = null,
    Guid? TaskId = null,
    Guid? ProjectId = null,
    Guid? SkillId = null,
    Guid? ScheduleBlockId = null,
    [Range(1, 480)] int? TargetDurationMinutes = null);

public sealed record CompleteFocusRequest(
    [Range(0, 1440)] int? AdjustedMinutes = null,
    [MaxLength(1000)] string? Notes = null,
    bool ConfirmLongSession = false);

public sealed record FocusSessionDetailDto(
    FocusSession Session,
    IReadOnlyList<FocusSegment> Segments);

public interface IFocusService
{
    Task<IReadOnlyList<FocusSession>> ListAsync(Guid ownerId, CancellationToken ct);
    Task<FocusSessionDetailDto?> GetActiveAsync(Guid ownerId, CancellationToken ct);
    Task<FocusSession> StartAsync(Guid ownerId, StartFocusRequest request, CancellationToken ct);
    Task<FocusSession> PauseAsync(Guid ownerId, Guid sessionId, CancellationToken ct);
    Task<FocusSession> ResumeAsync(Guid ownerId, Guid sessionId, CancellationToken ct);
    Task<FocusSession> CompleteAsync(Guid ownerId, Guid sessionId, CompleteFocusRequest? request, CancellationToken ct);
    Task<FocusSession> DiscardAsync(Guid ownerId, Guid sessionId, CancellationToken ct);
}
