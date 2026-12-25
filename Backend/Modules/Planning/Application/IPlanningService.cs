using Backend.Modules.Planning.Domain;

namespace Backend.Modules.Planning.Application;

public interface IPlanningService
{
    Task<IReadOnlyList<Mission>> ListMissionsAsync(Guid ownerId, CancellationToken ct);
    Task<Mission> CreateMissionAsync(Guid ownerId, CreateMissionRequest request, CancellationToken ct);
    Task<IReadOnlyList<Plan>> ListPlansAsync(Guid ownerId, CancellationToken ct);
    Task<Plan> CreatePlanAsync(Guid ownerId, CreatePlanRequest request, CancellationToken ct);
    Task<ScheduleBlock> AddScheduleBlockAsync(Guid ownerId, Guid planId, AddScheduleBlockRequest request, CancellationToken ct);
    Task<IReadOnlyList<TargetVersion>> ListTargetsAsync(Guid ownerId, CancellationToken ct);
    Task<TargetVersion> CreateTargetAsync(Guid ownerId, CreateTargetRequest request, CancellationToken ct);
}
