using System.ComponentModel.DataAnnotations;
using Backend.Modules.Reviews.Domain;

namespace Backend.Modules.Reviews.Application;

public sealed record CreateReviewRequest(
    [Required, MaxLength(32)] string PeriodType,
    DateOnly PeriodStart,
    DateOnly PeriodEnd,
    [MaxLength(4000)] string? UserReflection = null);

public sealed record UpdateReviewRequest(
    [MaxLength(4000)] string? UserReflection,
    int ExpectedVersion);

public sealed record CreateImprovementActionRequest(
    Guid ReviewId,
    [Required, MaxLength(64)] string LifeArea,
    [Required, MaxLength(500)] string ProblemSummary,
    [MaxLength(120)] string? BaselineMetric = null,
    [MaxLength(120)] string? TargetMetric = null,
    DateOnly? DueDate = null);

public sealed record UpdateImprovementActionRequest(
    [Required, MaxLength(32)] string Status,
    [MaxLength(500)] string? OutcomeNotes = null);

public interface IReviewService
{
    Task<IReadOnlyList<PeriodReview>> ListAsync(Guid ownerId, string? periodType, string? status, CancellationToken ct);
    Task<PeriodReview> CreateDraftAsync(Guid ownerId, CreateReviewRequest request, CancellationToken ct);
    Task<PeriodReview> UpdateDraftAsync(Guid ownerId, Guid reviewId, UpdateReviewRequest request, CancellationToken ct);
    Task<PeriodReview> FinalizeAsync(Guid ownerId, Guid reviewId, CancellationToken ct);
    Task<PeriodReview> ReviseAsync(Guid ownerId, Guid reviewId, CancellationToken ct);
    Task<IReadOnlyList<ImprovementAction>> ListActionsAsync(Guid ownerId, Guid? reviewId, string? status, CancellationToken ct);
    Task<ImprovementAction> CreateActionAsync(Guid ownerId, CreateImprovementActionRequest request, CancellationToken ct);
    Task<ImprovementAction> UpdateActionAsync(Guid ownerId, Guid actionId, UpdateImprovementActionRequest request, CancellationToken ct);
}
