namespace Backend.Modules.Profiles.Application;

public interface IProfileService
{
    Task<ProfileDto> GetMyProfileAsync(Guid userId, CancellationToken ct);
    Task<ProfileDto> UpdateMyProfileAsync(Guid userId, UpdateProfileRequest request, CancellationToken ct);
    Task<ScheduleImpactPreviewResponse> PreviewScheduleImpactAsync(Guid userId, ScheduleImpactPreviewRequest request, CancellationToken ct);
}
