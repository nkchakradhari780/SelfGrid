using System.ComponentModel.DataAnnotations;
using Backend.Modules.Projects.Domain;

namespace Backend.Modules.Projects.Application;

public sealed record CreateDeliverableRequest([Required, MaxLength(160)] string Title);
public sealed record CreateReleaseRequest([Required, MaxLength(64)] string VersionTag, [MaxLength(1000)] string? Notes = null);
public sealed record CreateRiskRequest([Required, MaxLength(400)] string Description, [MaxLength(16)] string Severity = "medium");

public sealed record ProjectDetailDto(
    Project Project,
    IReadOnlyList<ProjectMilestone> Milestones,
    IReadOnlyList<ProjectWorkSession> WorkSessions,
    IReadOnlyList<ProjectDeliverable> Deliverables,
    IReadOnlyList<ProjectRelease> Releases,
    IReadOnlyList<ProjectRisk> Risks,
    int TotalMinutesLogged);

public interface IProjectService
{
    Task<IReadOnlyList<Project>> ListAsync(Guid ownerId, string? status, CancellationToken ct);
    Task<ProjectDetailDto> GetByIdAsync(Guid ownerId, Guid projectId, CancellationToken ct);
    Task<Project> CreateAsync(Guid ownerId, CreateProjectRequest request, CancellationToken ct);
    Task<Project> UpdateStatusAsync(Guid ownerId, Guid projectId, string status, CancellationToken ct);
    Task<IReadOnlyList<ProjectIdea>> ListIdeasAsync(Guid ownerId, CancellationToken ct);
    Task<ProjectIdea> CreateIdeaAsync(Guid ownerId, CreateProjectIdeaRequest request, CancellationToken ct);
    Task<Project> PromoteIdeaAsync(Guid ownerId, Guid ideaId, CancellationToken ct);
    Task<ProjectMilestone> AddMilestoneAsync(Guid ownerId, Guid projectId, CreateProjectMilestoneRequest request, CancellationToken ct);
    Task<ProjectMilestone> AcceptMilestoneAsync(Guid ownerId, Guid projectId, Guid milestoneId, CancellationToken ct);
    Task<ProjectWorkSession> LogWorkAsync(Guid ownerId, Guid projectId, LogProjectWorkRequest request, CancellationToken ct);
    Task<ProjectDeliverable> AddDeliverableAsync(Guid ownerId, Guid projectId, CreateDeliverableRequest request, CancellationToken ct);
    Task<ProjectRelease> AddReleaseAsync(Guid ownerId, Guid projectId, CreateReleaseRequest request, CancellationToken ct);
    Task<ProjectRisk> AddRiskAsync(Guid ownerId, Guid projectId, CreateRiskRequest request, CancellationToken ct);
}
