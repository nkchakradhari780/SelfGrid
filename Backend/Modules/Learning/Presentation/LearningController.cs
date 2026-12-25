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

    [HttpPost("skills")]
    public async Task<ActionResult<Skill>> CreateSkill([FromBody] CreateSkillRequest request, CancellationToken ct) =>
        Ok(await learningService.CreateSkillAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("skills/{skillId:guid}/sessions")]
    public async Task<ActionResult<LearningSession>> LogSession(
        Guid skillId, [FromBody] LogLearningSessionRequest request, CancellationToken ct) =>
        Ok(await learningService.LogSessionAsync(currentUser.GetRequiredUserId(), skillId, request, ct));
}
