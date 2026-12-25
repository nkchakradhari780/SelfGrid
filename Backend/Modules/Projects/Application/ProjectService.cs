using System.ComponentModel.DataAnnotations;
using System.Text.Json;
using Backend.BuildingBlocks.Exceptions;
using Backend.BuildingBlocks.Outbox;
using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Projects.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Projects.Application;

public sealed record CreateProjectRequest(
    [Required, MaxLength(160)] string Name,
    [MaxLength(2000)] string? Description,
    [Range(0, 720)] int DailyTargetMinutes = 60,
    [Range(0, 5040)] int WeeklyTargetMinutes = 300,
    DateOnly? TargetDate = null);

public sealed record CreateProjectIdeaRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(2000)] string? Notes);

public sealed record CreateProjectMilestoneRequest(
    [Required, MaxLength(160)] string Title,
    DateOnly? TargetDate = null);

public sealed record LogProjectWorkRequest(
    [Required, MaxLength(300)] string Summary,
    [Range(1, 1440)] int DurationMinutes,
    DateTimeOffset? OccurredAtUtc = null,
    Guid? LinkedTaskId = null,
    Guid? LinkedSkillId = null);

public interface IProjectService
{
    Task<IReadOnlyList<Project>> ListAsync(Guid ownerId, string? status, CancellationToken ct);
    Task<Project> CreateAsync(Guid ownerId, CreateProjectRequest request, CancellationToken ct);
    Task<ProjectIdea> CreateIdeaAsync(Guid ownerId, CreateProjectIdeaRequest request, CancellationToken ct);
    Task<ProjectMilestone> AddMilestoneAsync(Guid ownerId, Guid projectId, CreateProjectMilestoneRequest request, CancellationToken ct);
    Task<ProjectWorkSession> LogWorkAsync(Guid ownerId, Guid projectId, LogProjectWorkRequest request, CancellationToken ct);
}

public sealed class ProjectService(AppDbContext db, IActivityService activityService) : IProjectService
{
    public async Task<IReadOnlyList<Project>> ListAsync(Guid ownerId, string? status, CancellationToken ct)
    {
        var query = db.Projects.Where(p => p.OwnerId == ownerId);
        if (!string.IsNullOrWhiteSpace(status)) query = query.Where(p => p.Status == status);
        return await query.OrderByDescending(p => p.CreatedAtUtc).ToListAsync(ct);
    }

    public async Task<Project> CreateAsync(Guid ownerId, CreateProjectRequest request, CancellationToken ct)
    {
        var project = new Project
        {
            OwnerId = ownerId,
            Name = request.Name.Trim(),
            Description = request.Description?.Trim(),
            DailyTargetMinutes = request.DailyTargetMinutes,
            WeeklyTargetMinutes = request.WeeklyTargetMinutes,
            TargetDate = request.TargetDate
        };
        db.Projects.Add(project);
        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Projects.ProjectCreated",
            Payload = JsonSerializer.Serialize(new { project.Id, project.OwnerId, project.Name })
        });
        await db.SaveChangesAsync(ct);
        return project;
    }

    public async Task<ProjectIdea> CreateIdeaAsync(Guid ownerId, CreateProjectIdeaRequest request, CancellationToken ct)
    {
        var idea = new ProjectIdea
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            Notes = request.Notes?.Trim()
        };
        db.ProjectIdeas.Add(idea);
        await db.SaveChangesAsync(ct);
        return idea;
    }

    public async Task<ProjectMilestone> AddMilestoneAsync(Guid ownerId, Guid projectId, CreateProjectMilestoneRequest request, CancellationToken ct)
    {
        var exists = await db.Projects.AnyAsync(p => p.Id == projectId && p.OwnerId == ownerId, ct);
        if (!exists) throw new KeyNotFoundException("Project not found.");

        var milestone = new ProjectMilestone
        {
            OwnerId = ownerId,
            ProjectId = projectId,
            Title = request.Title.Trim(),
            TargetDate = request.TargetDate
        };
        db.ProjectMilestones.Add(milestone);
        await db.SaveChangesAsync(ct);
        return milestone;
    }

    public async Task<ProjectWorkSession> LogWorkAsync(Guid ownerId, Guid projectId, LogProjectWorkRequest request, CancellationToken ct)
    {
        var project = await db.Projects.FirstOrDefaultAsync(p => p.Id == projectId && p.OwnerId == ownerId, ct)
                      ?? throw new KeyNotFoundException("Project not found.");

        var occurredAt = request.OccurredAtUtc ?? DateTimeOffset.UtcNow;
        var session = new ProjectWorkSession
        {
            OwnerId = ownerId,
            ProjectId = project.Id,
            LinkedTaskId = request.LinkedTaskId,
            LinkedSkillId = request.LinkedSkillId,
            Summary = request.Summary.Trim(),
            DurationMinutes = request.DurationMinutes,
            OccurredAtUtc = occurredAt
        };
        db.ProjectWorkSessions.Add(session);

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        var links = new List<(string, Guid)> { ("project", project.Id) };
        if (request.LinkedTaskId.HasValue) links.Add(("task", request.LinkedTaskId.Value));
        if (request.LinkedSkillId.HasValue) links.Add(("skill", request.LinkedSkillId.Value));

        await activityService.UpsertAsync(new UpsertActivityCommand(
            OwnerId: ownerId,
            SourceModule: "projects",
            SourceType: "project_work_session",
            SourceId: session.Id,
            OccurrenceId: null,
            SourceVersion: session.Version,
            ActivityKind: "project_work_logged",
            LifeArea: "projects",
            Title: $"{project.Name}: {session.Summary}",
            OccurredAtUtc: occurredAt,
            TimezoneId: tz,
            DurationSeconds: request.DurationMinutes * 60,
            Status: "completed",
            Links: links), ct);

        db.OutboxMessages.Add(new OutboxMessage
        {
            EventType = "Projects.ProjectWorkLogged",
            Payload = JsonSerializer.Serialize(new { project.Id, SessionId = session.Id, request.DurationMinutes })
        });

        await db.SaveChangesAsync(ct);
        return session;
    }
}
