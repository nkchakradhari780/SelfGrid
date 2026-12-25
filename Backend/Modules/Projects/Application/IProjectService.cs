using Backend.Modules.Projects.Domain;

namespace Backend.Modules.Projects.Application;

public interface IProjectService
{
    Task<IReadOnlyList<Project>> ListAsync(Guid ownerId, string? status, CancellationToken ct);
    Task<Project> CreateAsync(Guid ownerId, CreateProjectRequest request, CancellationToken ct);
    Task<ProjectIdea> CreateIdeaAsync(Guid ownerId, CreateProjectIdeaRequest request, CancellationToken ct);
    Task<ProjectMilestone> AddMilestoneAsync(Guid ownerId, Guid projectId, CreateProjectMilestoneRequest request, CancellationToken ct);
    Task<ProjectWorkSession> LogWorkAsync(Guid ownerId, Guid projectId, LogProjectWorkRequest request, CancellationToken ct);
}
