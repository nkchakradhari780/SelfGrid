using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Backend.Modules.Reviews.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Reviews.Application;

public sealed class ReviewService(AppDbContext db) : IReviewService
{
    public async Task<IReadOnlyList<PeriodReview>> ListAsync(
        Guid ownerId, string? periodType, string? status, CancellationToken ct)
    {
        var query = db.PeriodReviews.Where(r => r.OwnerId == ownerId);
        if (!string.IsNullOrWhiteSpace(periodType)) query = query.Where(r => r.PeriodType == periodType);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(r => r.Status == status);
        return await query.OrderByDescending(r => r.PeriodStart).ThenByDescending(r => r.ReviewVersion).ToListAsync(ct);
    }

    public async Task<PeriodReview> CreateDraftAsync(Guid ownerId, CreateReviewRequest request, CancellationToken ct)
    {
        if (request.PeriodEnd < request.PeriodStart)
            throw new DomainException("PeriodEnd must be on or after PeriodStart.");

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        var snapshot = await BuildMetricsSnapshotAsync(ownerId, request.PeriodStart, request.PeriodEnd, ct);

        var review = new PeriodReview
        {
            OwnerId = ownerId,
            PeriodType = request.PeriodType.Trim().ToLowerInvariant(),
            PeriodStart = request.PeriodStart,
            PeriodEnd = request.PeriodEnd,
            TimezoneId = tz,
            Status = "draft",
            ReviewVersion = 1,
            MetricsSnapshotJson = snapshot,
            UserReflection = request.UserReflection?.Trim()
        };
        db.PeriodReviews.Add(review);
        await db.SaveChangesAsync(ct);
        return review;
    }

    public async Task<PeriodReview> UpdateDraftAsync(
        Guid ownerId, Guid reviewId, UpdateReviewRequest request, CancellationToken ct)
    {
        var review = await db.PeriodReviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.OwnerId == ownerId, ct)
                     ?? throw new KeyNotFoundException("Review not found.");

        if (review.Status != "draft")
            throw new DomainException("Only draft reviews can be edited directly. Use revise for finalized reviews.", StatusCodes.Status409Conflict);

        if (review.Version != request.ExpectedVersion)
            throw new ConcurrencyException("Review version mismatch.");

        review.UserReflection = request.UserReflection?.Trim();
        review.UpdatedAtUtc = DateTimeOffset.UtcNow;
        review.Version++;
        await db.SaveChangesAsync(ct);
        return review;
    }

    public async Task<PeriodReview> FinalizeAsync(Guid ownerId, Guid reviewId, CancellationToken ct)
    {
        var review = await db.PeriodReviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.OwnerId == ownerId, ct)
                     ?? throw new KeyNotFoundException("Review not found.");

        if (review.Status == "final") return review;

        review.MetricsSnapshotJson = await BuildMetricsSnapshotAsync(ownerId, review.PeriodStart, review.PeriodEnd, ct);
        review.Status = "final";
        review.FinalizedAtUtc = DateTimeOffset.UtcNow;
        review.UpdatedAtUtc = review.FinalizedAtUtc.Value;
        review.Version++;
        await db.SaveChangesAsync(ct);
        return review;
    }

    public async Task<PeriodReview> ReviseAsync(Guid ownerId, Guid reviewId, CancellationToken ct)
    {
        var original = await db.PeriodReviews.FirstOrDefaultAsync(r => r.Id == reviewId && r.OwnerId == ownerId, ct)
                       ?? throw new KeyNotFoundException("Review not found.");

        var snapshot = await BuildMetricsSnapshotAsync(ownerId, original.PeriodStart, original.PeriodEnd, ct);
        var revised = new PeriodReview
        {
            OwnerId = ownerId,
            PeriodType = original.PeriodType,
            PeriodStart = original.PeriodStart,
            PeriodEnd = original.PeriodEnd,
            TimezoneId = original.TimezoneId,
            Status = "revised",
            ReviewVersion = original.ReviewVersion + 1,
            MetricsSnapshotJson = snapshot,
            UserReflection = original.UserReflection
        };
        db.PeriodReviews.Add(revised);
        await db.SaveChangesAsync(ct);
        return revised;
    }

    public async Task<IReadOnlyList<ImprovementAction>> ListActionsAsync(
        Guid ownerId, Guid? reviewId, string? status, CancellationToken ct)
    {
        var query = db.ImprovementActions.Where(a => a.OwnerId == ownerId);
        if (reviewId.HasValue) query = query.Where(a => a.ReviewId == reviewId.Value);
        if (!string.IsNullOrWhiteSpace(status))
        {
            var s = status.Trim().ToLowerInvariant();
            query = query.Where(a => a.Status == s);
        }
        return await query.OrderByDescending(a => a.CreatedAtUtc).ToListAsync(ct);
    }

    public async Task<ImprovementAction> CreateActionAsync(
        Guid ownerId, CreateImprovementActionRequest request, CancellationToken ct)
    {
        var reviewExists = await db.PeriodReviews.AnyAsync(r => r.Id == request.ReviewId && r.OwnerId == ownerId, ct);
        if (!reviewExists) throw new KeyNotFoundException("Review not found.");

        var action = new ImprovementAction
        {
            OwnerId = ownerId,
            ReviewId = request.ReviewId,
            LifeArea = request.LifeArea.Trim(),
            ProblemSummary = request.ProblemSummary.Trim(),
            BaselineMetric = request.BaselineMetric?.Trim(),
            TargetMetric = request.TargetMetric?.Trim(),
            DueDate = request.DueDate
        };
        db.ImprovementActions.Add(action);
        await db.SaveChangesAsync(ct);
        return action;
    }

    public async Task<ImprovementAction> UpdateActionAsync(
        Guid ownerId, Guid actionId, UpdateImprovementActionRequest request, CancellationToken ct)
    {
        var action = await db.ImprovementActions.FirstOrDefaultAsync(a => a.Id == actionId && a.OwnerId == ownerId, ct)
                     ?? throw new KeyNotFoundException("Improvement action not found.");

        action.Status = request.Status.Trim().ToLowerInvariant();
        action.OutcomeNotes = request.OutcomeNotes?.Trim();
        action.UpdatedAtUtc = DateTimeOffset.UtcNow;
        action.Version++;
        await db.SaveChangesAsync(ct);
        return action;
    }

    private async Task<string> BuildMetricsSnapshotAsync(
        Guid ownerId, DateOnly start, DateOnly end, CancellationToken ct)
    {
        var activities = await db.ActivityProjections
            .Where(a => a.OwnerId == ownerId && a.LocalDate >= start && a.LocalDate <= end && a.Status == "completed")
            .ToListAsync(ct);

        var totalActivities = activities.Count;
        var totalMinutes = activities.Sum(a => (a.DurationSeconds ?? 0) / 60);
        var byArea = activities.GroupBy(a => a.LifeArea).ToDictionary(g => g.Key, g => g.Count());

        return JsonSerializer.Serialize(new { totalActivities, totalMinutes, byArea });
    }
}
