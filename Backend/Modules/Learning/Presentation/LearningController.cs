using Backend.BuildingBlocks.Security;
using Backend.Modules.Learning.Application;
using Backend.Modules.Learning.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Learning.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/learning")]
public sealed class LearningController(ILearningService learningService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("skills")]
    public async Task<ActionResult<IReadOnlyList<Skill>>> ListSkills(CancellationToken ct) =>
        Ok(await learningService.ListSkillsAsync(currentUser.GetRequiredUserId(), ct));

    [HttpGet("skills/{skillId:guid}")]
    public async Task<ActionResult<SkillDetailDto>> GetSkillDetail(Guid skillId, CancellationToken ct) =>
        Ok(await learningService.GetSkillDetailAsync(currentUser.GetRequiredUserId(), skillId, ct));

    [HttpPost("skills")]
    public async Task<ActionResult<Skill>> CreateSkill([FromBody] CreateSkillRequest request, CancellationToken ct) =>
        Ok(await learningService.CreateSkillAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("skills/{skillId:guid}/sessions")]
    public async Task<ActionResult<LearningSession>> LogSession(
        Guid skillId, [FromBody] LogLearningSessionRequest request, CancellationToken ct) =>
        Ok(await learningService.LogSessionAsync(currentUser.GetRequiredUserId(), skillId, request, ct));

    [HttpPost("skills/{skillId:guid}/topics")]
    public async Task<ActionResult<LearningTopic>> AddTopic(
        Guid skillId, [FromBody] CreateTopicRequest request, CancellationToken ct) =>
        Ok(await learningService.AddTopicAsync(currentUser.GetRequiredUserId(), skillId, request, ct));

    [HttpPatch("skills/{skillId:guid}/topics/{topicId:guid}")]
    public async Task<ActionResult<LearningTopic>> UpdateTopicStatus(
        Guid skillId, Guid topicId, [FromBody] UpdateTopicStatusRequest request, CancellationToken ct) =>
        Ok(await learningService.UpdateTopicStatusAsync(currentUser.GetRequiredUserId(), skillId, topicId, request, ct));

    [HttpPost("skills/{skillId:guid}/assessments")]
    public async Task<ActionResult<LearningAssessment>> AddAssessment(
        Guid skillId, [FromBody] CreateAssessmentRequest request, CancellationToken ct) =>
        Ok(await learningService.AddAssessmentAsync(currentUser.GetRequiredUserId(), skillId, request, ct));
}
