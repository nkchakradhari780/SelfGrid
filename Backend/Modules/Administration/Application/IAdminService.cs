using System.ComponentModel.DataAnnotations;
using Backend.Modules.Administration.Domain;

namespace Backend.Modules.Administration.Application;

public sealed record UpsertFeatureFlagRequest(
    [Required, MaxLength(100)] string Key,
    bool IsEnabled,
    [MaxLength(300)] string? Description = null);

public interface IAdminService
{
    Task<IReadOnlyList<AuditLog>> GetMyAuditLogsAsync(Guid ownerId, CancellationToken ct);
    Task<IReadOnlyList<FeatureFlag>> ListFeatureFlagsAsync(CancellationToken ct);
    Task<FeatureFlag> UpsertFeatureFlagAsync(UpsertFeatureFlagRequest request, CancellationToken ct);
    Task<ExportRequest> RequestExportAsync(Guid ownerId, CancellationToken ct);
}
