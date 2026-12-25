using Backend.BuildingBlocks.Security;
using Backend.Modules.Projects.Application;
using Backend.Modules.Projects.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Projects.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/projects")]
public sealed class ProjectsController(IProjectService projectService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Project>>> List([FromQuery] string? status, CancellationToken ct) =>
        Ok(await projectService.ListAsync(currentUser.GetRequiredUserId(), status, ct));

    [HttpGet("{projectId:guid}")]
    public async Task<ActionResult<ProjectDetailDto>> GetById(Guid projectId, CancellationToken ct) =>
        Ok(await projectService.GetByIdAsync(currentUser.GetRequiredUserId(), projectId, ct));

    [HttpPost]
    public async Task<ActionResult<Project>> Create([FromBody] CreateProjectRequest request, CancellationToken ct) =>
        Ok(await projectService.CreateAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("ideas")]
    public async Task<ActionResult<ProjectIdea>> CreateIdea([FromBody] CreateProjectIdeaRequest request, CancellationToken ct) =>
        Ok(await projectService.CreateIdeaAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("{projectId:guid}/milestones")]
    public async Task<ActionResult<ProjectMilestone>> AddMilestone(Guid projectId, [FromBody] CreateProjectMilestoneRequest request, CancellationToken ct) =>
        Ok(await projectService.AddMilestoneAsync(currentUser.GetRequiredUserId(), projectId, request, ct));

    [HttpPost("{projectId:guid}/work-sessions")]
    public async Task<ActionResult<ProjectWorkSession>> LogWork(Guid projectId, [FromBody] LogProjectWorkRequest request, CancellationToken ct) =>
        Ok(await projectService.LogWorkAsync(currentUser.GetRequiredUserId(), projectId, request, ct));

    [HttpPost("{projectId:guid}/deliverables")]
    public async Task<ActionResult<ProjectDeliverable>> AddDeliverable(Guid projectId, [FromBody] CreateDeliverableRequest request, CancellationToken ct) =>
        Ok(await projectService.AddDeliverableAsync(currentUser.GetRequiredUserId(), projectId, request, ct));

    [HttpPost("{projectId:guid}/releases")]
    public async Task<ActionResult<ProjectRelease>> AddRelease(Guid projectId, [FromBody] CreateReleaseRequest request, CancellationToken ct) =>
        Ok(await projectService.AddReleaseAsync(currentUser.GetRequiredUserId(), projectId, request, ct));

    [HttpPost("{projectId:guid}/risks")]
    public async Task<ActionResult<ProjectRisk>> AddRisk(Guid projectId, [FromBody] CreateRiskRequest request, CancellationToken ct) =>
        Ok(await projectService.AddRiskAsync(currentUser.GetRequiredUserId(), projectId, request, ct));
}
