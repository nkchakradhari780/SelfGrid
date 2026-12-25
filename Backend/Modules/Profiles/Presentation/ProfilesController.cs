using Backend.BuildingBlocks.Security;
using Backend.Modules.Profiles.Application;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Profiles.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/users/me")]
public sealed class ProfilesController(IProfileService profileService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<ProfileDto>> GetMyProfile(CancellationToken ct)
    {
        var profile = await profileService.GetMyProfileAsync(currentUser.GetRequiredUserId(), ct);
        return Ok(profile);
    }

    [HttpPatch]
    public async Task<ActionResult<ProfileDto>> UpdateMyProfile([FromBody] UpdateProfileRequest request, CancellationToken ct)
    {
        var profile = await profileService.UpdateMyProfileAsync(currentUser.GetRequiredUserId(), request, ct);
        return Ok(profile);
    }

    [HttpPost("schedule-impact-preview")]
    public async Task<ActionResult<ScheduleImpactPreviewResponse>> PreviewScheduleImpact(
        [FromBody] ScheduleImpactPreviewRequest request,
        CancellationToken ct)
    {
        var preview = await profileService.PreviewScheduleImpactAsync(currentUser.GetRequiredUserId(), request, ct);
        return Ok(preview);
    }
}
