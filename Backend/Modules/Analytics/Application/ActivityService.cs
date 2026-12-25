using Backend.Data;
using Backend.Modules.Analytics.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Analytics.Application;

public sealed record UpsertActivityCommand(
    Guid OwnerId,
    string SourceModule,
    string SourceType,
    Guid SourceId,
    string? OccurrenceId,
    int SourceVersion,
    string ActivityKind,
    string LifeArea,
    string Title,
    DateTimeOffset OccurredAtUtc,
    string TimezoneId,
    int? DurationSeconds,
    string Status,
    string Visibility = "normal",
    IReadOnlyList<(string TargetType, Guid TargetId)>? Links = null);

public sealed record ActivityDto(
    Guid Id,
    string SourceModule,
    string SourceType,
    Guid SourceId,
    string ActivityKind,
    string LifeArea,
    string Title,
    DateTimeOffset OccurredAtUtc,
    DateOnly LocalDate,
    int? DurationSeconds,
    string Status,
    int SourceVersion);

public interface IActivityService
{
    Task<Guid> UpsertAsync(UpsertActivityCommand cmd, CancellationToken ct);
    Task<IReadOnlyList<ActivityDto>> GetActivitiesAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, string? area, string? source, string? status, int limit, CancellationToken ct);
}

public sealed class ActivityService(AppDbContext db) : IActivityService
{
    public async Task<Guid> UpsertAsync(UpsertActivityCommand cmd, CancellationToken ct)
    {
        var occ = cmd.OccurrenceId ?? string.Empty;
        var existing = await db.ActivityProjections.FirstOrDefaultAsync(
            a => a.OwnerId == cmd.OwnerId
                 && a.SourceModule == cmd.SourceModule
                 && a.SourceType == cmd.SourceType
                 && a.SourceId == cmd.SourceId
                 && a.OccurrenceId == occ,
            ct);

        var localDate = ToLocalDate(cmd.OccurredAtUtc, cmd.TimezoneId);
        var now = DateTimeOffset.UtcNow;

        if (existing is not null)
        {
            if (cmd.SourceVersion < existing.SourceVersion)
            {
                return existing.Id;
            }

            existing.SourceVersion = cmd.SourceVersion;
            existing.ActivityKind = cmd.ActivityKind;
            existing.LifeArea = cmd.LifeArea;
            existing.Title = cmd.Title;
            existing.OccurredAtUtc = cmd.OccurredAtUtc;
            existing.LocalDate = localDate;
            existing.TimezoneAtOccurrence = cmd.TimezoneId;
            existing.DurationSeconds = cmd.DurationSeconds;
            existing.Status = cmd.Status;
            existing.Visibility = cmd.Visibility;
            existing.UpdatedAtUtc = now;
            return existing.Id;
        }

        var projection = new ActivityProjection
        {
            OwnerId = cmd.OwnerId,
            SourceModule = cmd.SourceModule,
            SourceType = cmd.SourceType,
            SourceId = cmd.SourceId,
            OccurrenceId = occ,
            SourceVersion = cmd.SourceVersion,
            ActivityKind = cmd.ActivityKind,
            LifeArea = cmd.LifeArea,
            Title = cmd.Title,
            OccurredAtUtc = cmd.OccurredAtUtc,
            LocalDate = localDate,
            TimezoneAtOccurrence = cmd.TimezoneId,
            DurationSeconds = cmd.DurationSeconds,
            Status = cmd.Status,
            Visibility = cmd.Visibility,
            CreatedAtUtc = now,
            UpdatedAtUtc = now
        };

        db.ActivityProjections.Add(projection);

        if (cmd.Links is { Count: > 0 })
        {
            foreach (var (targetType, targetId) in cmd.Links)
            {
                db.ActivityLinks.Add(new ActivityLink
                {
                    OwnerId = cmd.OwnerId,
                    ActivityId = projection.Id,
                    TargetType = targetType,
                    TargetId = targetId
                });
            }
        }

        return projection.Id;
    }

    public async Task<IReadOnlyList<ActivityDto>> GetActivitiesAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, string? area, string? source, string? status, int limit, CancellationToken ct)
    {
        var query = db.ActivityProjections
            .Where(a => a.OwnerId == ownerId && a.Visibility != "hidden");

        if (from.HasValue) query = query.Where(a => a.LocalDate >= from.Value);
        if (to.HasValue) query = query.Where(a => a.LocalDate <= to.Value);
        if (!string.IsNullOrWhiteSpace(area)) query = query.Where(a => a.LifeArea == area);
        if (!string.IsNullOrWhiteSpace(source)) query = query.Where(a => a.SourceModule == source);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(a => a.Status == status);

        var bounded = Math.Clamp(limit, 1, 200);
        return await query
            .OrderByDescending(a => a.OccurredAtUtc)
            .Take(bounded)
            .Select(a => new ActivityDto(
                a.Id, a.SourceModule, a.SourceType, a.SourceId, a.ActivityKind,
                a.LifeArea, a.Title, a.OccurredAtUtc, a.LocalDate, a.DurationSeconds, a.Status, a.SourceVersion))
            .ToListAsync(ct);
    }

    private static DateOnly ToLocalDate(DateTimeOffset utc, string timezoneId)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            return DateOnly.FromDateTime(TimeZoneInfo.ConvertTime(utc, tz).DateTime);
        }
        catch (TimeZoneNotFoundException)
        {
            return DateOnly.FromDateTime(utc.UtcDateTime);
        }
    }
}
