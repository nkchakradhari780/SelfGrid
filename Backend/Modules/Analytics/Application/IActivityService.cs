namespace Backend.Modules.Analytics.Application;

public interface IActivityService
{
    Task<Guid> UpsertAsync(UpsertActivityCommand cmd, CancellationToken ct);
    Task<IReadOnlyList<ActivityDto>> GetActivitiesAsync(
        Guid ownerId, DateOnly? from, DateOnly? to, string? area, string? source, string? status, int limit, int offset, CancellationToken ct);
}
