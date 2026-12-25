using System.ComponentModel.DataAnnotations;
using Backend.BuildingBlocks.Exceptions;
using Backend.Data;
using Backend.Modules.Planning.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Planning.Application;

public sealed record CreateMissionRequest(
    [Required, MaxLength(160)] string Title,
    DateOnly StartDate,
    DateOnly EndDate);

public sealed record CreatePlanRequest(
    [Required, MaxLength(160)] string Title,
    Guid? MissionId,
    [MaxLength(32)] string Horizon,
    DateOnly StartDate,
    DateOnly EndDate);

public sealed record AddScheduleBlockRequest(
    [Required, MaxLength(160)] string Title,
    [MaxLength(64)] string LifeArea,
    DateOnly Date,
    TimeOnly StartTime,
    TimeOnly EndTime);

public sealed record CreateTargetRequest(
    [Required, MaxLength(64)] string LifeArea,
    [Required, MaxLength(64)] string MetricKey,
    decimal TargetValue,
    [Required, MaxLength(32)] string Unit,
    DateOnly EffectiveFrom);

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

public sealed class PlanningService(AppDbContext db) : IPlanningService
{
    public async Task<IReadOnlyList<Mission>> ListMissionsAsync(Guid ownerId, CancellationToken ct) =>
        await db.Missions.Where(m => m.OwnerId == ownerId).OrderByDescending(m => m.StartDate).ToListAsync(ct);

    public async Task<Mission> CreateMissionAsync(Guid ownerId, CreateMissionRequest request, CancellationToken ct)
    {
        if (request.EndDate < request.StartDate)
            throw new DomainException("EndDate must be on or after StartDate.");

        var mission = new Mission
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate
        };
        db.Missions.Add(mission);
        await db.SaveChangesAsync(ct);
        return mission;
    }

    public async Task<IReadOnlyList<Plan>> ListPlansAsync(Guid ownerId, CancellationToken ct) =>
        await db.Plans.Where(p => p.OwnerId == ownerId).OrderByDescending(p => p.StartDate).ToListAsync(ct);

    public async Task<Plan> CreatePlanAsync(Guid ownerId, CreatePlanRequest request, CancellationToken ct)
    {
        if (request.EndDate < request.StartDate)
            throw new DomainException("EndDate must be on or after StartDate.");

        var plan = new Plan
        {
            OwnerId = ownerId,
            MissionId = request.MissionId,
            Title = request.Title.Trim(),
            Horizon = request.Horizon.Trim(),
            StartDate = request.StartDate,
            EndDate = request.EndDate,
            ActiveVersionNumber = 1
        };
        db.Plans.Add(plan);
        db.PlanVersions.Add(new PlanVersion
        {
            OwnerId = ownerId,
            PlanId = plan.Id,
            VersionNumber = 1,
            Summary = "Initial version"
        });
        await db.SaveChangesAsync(ct);
        return plan;
    }

    public async Task<ScheduleBlock> AddScheduleBlockAsync(Guid ownerId, Guid planId, AddScheduleBlockRequest request, CancellationToken ct)
    {
        if (request.EndTime <= request.StartTime)
            throw new DomainException("EndTime must be after StartTime.");

        var plan = await db.Plans.FirstOrDefaultAsync(p => p.Id == planId && p.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Plan not found.");

        var conflict = await db.ScheduleBlocks.AnyAsync(
            b => b.OwnerId == ownerId && b.Date == request.Date && b.StartTime < request.EndTime && b.EndTime > request.StartTime,
            ct);
        if (conflict)
            throw new DomainException("Schedule block conflicts with an existing block.", StatusCodes.Status409Conflict, "Schedule conflict");

        var block = new ScheduleBlock
        {
            OwnerId = ownerId,
            PlanId = plan.Id,
            PlanVersionNumber = plan.ActiveVersionNumber,
            Title = request.Title.Trim(),
            LifeArea = request.LifeArea.Trim(),
            Date = request.Date,
            StartTime = request.StartTime,
            EndTime = request.EndTime
        };
        db.ScheduleBlocks.Add(block);
        await db.SaveChangesAsync(ct);
        return block;
    }

    public async Task<IReadOnlyList<TargetVersion>> ListTargetsAsync(Guid ownerId, CancellationToken ct) =>
        await db.TargetVersions.Where(t => t.OwnerId == ownerId).OrderByDescending(t => t.EffectiveFrom).ToListAsync(ct);

    public async Task<TargetVersion> CreateTargetAsync(Guid ownerId, CreateTargetRequest request, CancellationToken ct)
    {
        var target = new TargetVersion
        {
            OwnerId = ownerId,
            LifeArea = request.LifeArea.Trim(),
            MetricKey = request.MetricKey.Trim(),
            TargetValue = request.TargetValue,
            Unit = request.Unit.Trim(),
            EffectiveFrom = request.EffectiveFrom
        };
        db.TargetVersions.Add(target);
        await db.SaveChangesAsync(ct);
        return target;
    }
}
