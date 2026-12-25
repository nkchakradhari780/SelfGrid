using Backend.BuildingBlocks.Security;
using Backend.Modules.Administration.Application;
using Backend.Modules.Administration.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Administration.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/admin")]
public sealed class AdminController(IAdminService adminService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("audit-logs")]
    public async Task<ActionResult<IReadOnlyList<AuditLog>>> GetAuditLogs(CancellationToken ct) =>
        Ok(await adminService.GetMyAuditLogsAsync(currentUser.GetRequiredUserId(), ct));

    [HttpGet("feature-flags")]
    public async Task<ActionResult<IReadOnlyList<FeatureFlag>>> ListFeatureFlags(CancellationToken ct) =>
        Ok(await adminService.ListFeatureFlagsAsync(ct));

    [HttpPost("feature-flags")]
    public async Task<ActionResult<FeatureFlag>> UpsertFeatureFlag(
        [FromBody] UpsertFeatureFlagRequest request, CancellationToken ct) =>
        Ok(await adminService.UpsertFeatureFlagAsync(request, ct));

    [HttpPost("exports")]
    public async Task<ActionResult<ExportRequest>> RequestExport(CancellationToken ct) =>
        Ok(await adminService.RequestExportAsync(currentUser.GetRequiredUserId(), ct));
}
