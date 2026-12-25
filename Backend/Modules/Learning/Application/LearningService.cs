using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Gamification.Application;
using Backend.Modules.Learning.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Learning.Application;

public sealed class LearningService(
    AppDbContext db,
    IActivityService activityService,
    IGamificationService gamificationService) : ILearningService
{
    public async Task<IReadOnlyList<Skill>> ListSkillsAsync(Guid ownerId, CancellationToken ct) =>
        await db.Skills.Where(s => s.OwnerId == ownerId).OrderBy(s => s.Name).ToListAsync(ct);

    public async Task<Skill> CreateSkillAsync(Guid ownerId, CreateSkillRequest request, CancellationToken ct)
    {
        var skill = new Skill
        {
            OwnerId = ownerId,
            Name = request.Name.Trim(),
            Category = request.Category.Trim(),
            TargetHours = request.TargetHours
        };
        db.Skills.Add(skill);
        await db.SaveChangesAsync(ct);
        return skill;
    }

    public async Task<LearningSession> LogSessionAsync(
        Guid ownerId, Guid skillId, LogLearningSessionRequest request, CancellationToken ct)
    {
        var skill = await db.Skills.FirstOrDefaultAsync(s => s.Id == skillId && s.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Skill not found.");

        var occurredAt = request.OccurredAtUtc ?? DateTimeOffset.UtcNow;
        var session = new LearningSession
        {
            OwnerId = ownerId,
            SkillId = skill.Id,
            Topic = request.Topic.Trim(),
            DurationMinutes = request.DurationMinutes,
            OccurredAtUtc = occurredAt
        };
        db.LearningSessions.Add(session);

        skill.TotalMinutesLogged += request.DurationMinutes;
        skill.UpdatedAtUtc = DateTimeOffset.UtcNow;
        skill.Version++;

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        await activityService.UpsertAsync(new UpsertActivityCommand(
            OwnerId: ownerId,
            SourceModule: "learning",
            SourceType: "learning_session",
            SourceId: session.Id,
            OccurrenceId: null,
            SourceVersion: session.Version,
            ActivityKind: "learning_logged",
            LifeArea: "technical",
            Title: $"{skill.Name}: {session.Topic}",
            OccurredAtUtc: occurredAt,
            TimezoneId: tz,
            DurationSeconds: request.DurationMinutes * 60,
            Status: "completed",
            Links: [("skill", skill.Id)]), ct);

        await gamificationService.AwardXpAsync(
            ownerId, "learning", session.Id, $"learning:{session.Id}", 30, $"Learning: {skill.Name}", ct);

        await db.SaveChangesAsync(ct);
        return session;
    }
}
