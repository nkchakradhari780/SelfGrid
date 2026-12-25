using Backend.Data;
using Backend.Modules.Administration.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Administration.Application;

public sealed class AdminService(AppDbContext db) : IAdminService
{
    public async Task<IReadOnlyList<AuditLog>> GetMyAuditLogsAsync(Guid ownerId, CancellationToken ct) =>
        await db.AuditLogs
            .Where(a => a.OwnerId == ownerId)
            .OrderByDescending(a => a.OccurredAtUtc)
            .Take(100)
            .ToListAsync(ct);

    public async Task<IReadOnlyList<FeatureFlag>> ListFeatureFlagsAsync(CancellationToken ct) =>
        await db.FeatureFlags.OrderBy(f => f.Key).ToListAsync(ct);

    public async Task<FeatureFlag> UpsertFeatureFlagAsync(UpsertFeatureFlagRequest request, CancellationToken ct)
    {
        var key = request.Key.Trim().ToLowerInvariant();
        var flag = await db.FeatureFlags.FirstOrDefaultAsync(f => f.Key == key, ct);
        if (flag is not null)
        {
            flag.IsEnabled = request.IsEnabled;
            flag.Description = request.Description?.Trim();
            flag.UpdatedAtUtc = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(ct);
            return flag;
        }

        flag = new FeatureFlag
        {
            Key = key,
            IsEnabled = request.IsEnabled,
            Description = request.Description?.Trim()
        };
        db.FeatureFlags.Add(flag);
        await db.SaveChangesAsync(ct);
        return flag;
    }

    public async Task<ExportRequest> RequestExportAsync(Guid ownerId, CancellationToken ct)
    {
        var now = DateTimeOffset.UtcNow;
        var export = new ExportRequest
        {
            OwnerId = ownerId,
            Status = "completed",
            CreatedAtUtc = now,
            CompletedAtUtc = now
        };
        db.ExportRequests.Add(export);
        db.AuditLogs.Add(new AuditLog
        {
            OwnerId = ownerId,
            Action = "ExportRequested",
            ResourceType = "ExportRequest",
            ResourceId = export.Id.ToString(),
            OccurredAtUtc = now
        });
        await db.SaveChangesAsync(ct);
        return export;
    }
}
