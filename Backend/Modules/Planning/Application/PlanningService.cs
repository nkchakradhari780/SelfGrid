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

    public async Task<IReadOnlyList<ScheduleBlock>> ListBlocksAsync(Guid ownerId, DateOnly date, CancellationToken ct) =>
        await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Status != "Rescheduled" && b.Date == date)
            .OrderBy(b => b.StartTime)
            .ToListAsync(ct);

    public async Task<DailyCapacityDto> GetCapacityAsync(Guid ownerId, DateOnly date, CancellationToken ct)
    {
        var profile = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => new { p.WorkStartTime, p.WorkEndTime, p.CommuteMinutes, p.SleepTargetMinutes })
            .FirstOrDefaultAsync(ct);

        int sleep = profile?.SleepTargetMinutes ?? 450;
        int work = profile is not null
            ? Math.Max(0, (int)(profile.WorkEndTime.ToTimeSpan() - profile.WorkStartTime.ToTimeSpan()).TotalMinutes)
            : 540;
        int commute = (profile?.CommuteMinutes ?? 30) * 2;
        int protectedWork = work + commute;

        var blocks = await db.ScheduleBlocks
            .Where(b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Status != "Rescheduled" && b.Date == date)
            .Select(b => new { b.StartTime, b.EndTime })
            .ToListAsync(ct);

        int planned = blocks.Sum(b => Math.Max(0, (int)(b.EndTime.ToTimeSpan() - b.StartTime.ToTimeSpan()).TotalMinutes));
        int remaining = Math.Max(0, 1440 - sleep - protectedWork - planned);

        return new DailyCapacityDto(date, 1440, sleep, protectedWork, planned, remaining);
    }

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
            b => b.OwnerId == ownerId && !b.IsDraft && b.Status != "Cancelled" && b.Status != "Rescheduled" && b.Date == request.Date && b.StartTime < request.EndTime && b.EndTime > request.StartTime,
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
            EndTime = request.EndTime,
            PlannedDurationMinutes = Math.Max(1, (int)(request.EndTime.ToTimeSpan() - request.StartTime.ToTimeSpan()).TotalMinutes)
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
