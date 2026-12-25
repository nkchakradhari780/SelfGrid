using Backend.BuildingBlocks.Exceptions;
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

    public async Task<SkillDetailDto> GetSkillDetailAsync(Guid ownerId, Guid skillId, CancellationToken ct)
    {
        var skill = await db.Skills.FirstOrDefaultAsync(s => s.Id == skillId && s.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Skill not found.");

        var topics = await db.LearningTopics
            .Where(t => t.OwnerId == ownerId && t.SkillId == skillId)
            .OrderBy(t => t.OrderIndex)
            .ThenBy(t => t.CreatedAtUtc)
            .ToListAsync(ct);

        var sessions = await db.LearningSessions
            .Where(s => s.OwnerId == ownerId && s.SkillId == skillId)
            .OrderByDescending(s => s.OccurredAtUtc)
            .Take(50)
            .ToListAsync(ct);

        var assessments = await db.LearningAssessments
            .Where(a => a.OwnerId == ownerId && a.SkillId == skillId)
            .OrderByDescending(a => a.AssessedAtUtc)
            .ToListAsync(ct);

        return new SkillDetailDto(skill, topics, sessions, assessments);
    }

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

    public async Task<LearningTopic> AddTopicAsync(
        Guid ownerId, Guid skillId, CreateTopicRequest request, CancellationToken ct)
    {
        if (!await db.Skills.AnyAsync(s => s.Id == skillId && s.OwnerId == ownerId, ct))
            throw new KeyNotFoundException("Skill not found.");

        var topic = new LearningTopic
        {
            OwnerId = ownerId,
            SkillId = skillId,
            Title = request.Title.Trim(),
            OrderIndex = request.OrderIndex,
            Status = "pending"
        };
        db.LearningTopics.Add(topic);
        await db.SaveChangesAsync(ct);
        return topic;
    }

    public async Task<LearningTopic> UpdateTopicStatusAsync(
        Guid ownerId, Guid skillId, Guid topicId, UpdateTopicStatusRequest request, CancellationToken ct)
    {
        var status = request.Status.Trim().ToLowerInvariant();
        if (status is not ("pending" or "in_progress" or "practicing" or "mastered" or "revision"))
            throw new DomainException("Invalid topic mastery status.");

        var topic = await db.LearningTopics.FirstOrDefaultAsync(
                        t => t.Id == topicId && t.SkillId == skillId && t.OwnerId == ownerId, ct)
                    ?? throw new KeyNotFoundException("Topic not found.");

        topic.Status = status;
        topic.UpdatedAtUtc = DateTimeOffset.UtcNow;
        topic.Version++;
        await db.SaveChangesAsync(ct);
        return topic;
    }

    public async Task<LearningAssessment> AddAssessmentAsync(
        Guid ownerId, Guid skillId, CreateAssessmentRequest request, CancellationToken ct)
    {
        if (!await db.Skills.AnyAsync(s => s.Id == skillId && s.OwnerId == ownerId, ct))
            throw new KeyNotFoundException("Skill not found.");

        var assessment = new LearningAssessment
        {
            OwnerId = ownerId,
            SkillId = skillId,
            Title = request.Title.Trim(),
            ScorePercent = request.ScorePercent,
            AssessedAtUtc = DateTimeOffset.UtcNow
        };
        db.LearningAssessments.Add(assessment);
        await db.SaveChangesAsync(ct);
        return assessment;
    }
}
