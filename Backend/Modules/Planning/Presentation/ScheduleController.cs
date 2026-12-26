using Backend.BuildingBlocks.Security;
using Backend.Modules.Planning.Application;
using Backend.Modules.Planning.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Planning.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/schedule")]
public sealed class ScheduleController(ISchedulingService schedulingService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("weeks/{weekStart}")]
    public async Task<ActionResult<WeeklyScheduleDto>> GetWeek(
        DateOnly weekStart, [FromQuery] string? zone = null, CancellationToken ct = default) =>
        Ok(await schedulingService.GetWeeklyScheduleAsync(currentUser.GetRequiredUserId(), weekStart, zone, ct));

    [HttpGet("days/{date}")]
    public async Task<ActionResult<DailyScheduleDto>> GetDay(
        DateOnly date, [FromQuery] string? zone = null, CancellationToken ct = default) =>
        Ok(await schedulingService.GetDailyScheduleAsync(currentUser.GetRequiredUserId(), date, zone, ct));

    [HttpGet("templates")]
    public async Task<ActionResult<IReadOnlyList<ScheduleTemplateDetailDto>>> ListTemplates(
        [FromQuery] bool includeArchived = false, CancellationToken ct = default) =>
        Ok(await schedulingService.ListTemplatesAsync(currentUser.GetRequiredUserId(), includeArchived, ct));

    [HttpPost("templates")]
    public async Task<ActionResult<ScheduleTemplate>> CreateTemplate(
        [FromBody] CreateScheduleTemplateRequest request, CancellationToken ct) =>
        Ok(await schedulingService.CreateTemplateAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("templates/{templateId:guid}/rules")]
    public async Task<ActionResult<TemplateRule>> AddTemplateRule(
        Guid templateId, [FromBody] AddTemplateRuleRequest request, CancellationToken ct) =>
        Ok(await schedulingService.AddTemplateRuleAsync(currentUser.GetRequiredUserId(), templateId, request, ct));

    [HttpPatch("templates/{templateId:guid}/status")]
    public async Task<ActionResult<ScheduleTemplate>> SetTemplateStatus(
        Guid templateId, [FromQuery] string status, CancellationToken ct) =>
        Ok(await schedulingService.SetTemplateStatusAsync(currentUser.GetRequiredUserId(), templateId, status, ct));

    [HttpPost("overrides")]
    public async Task<ActionResult<ScheduleOverride>> UpsertOverride(
        [FromBody] CreateScheduleOverrideRequest request, CancellationToken ct) =>
        Ok(await schedulingService.UpsertOverrideAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("drafts")]
    public async Task<ActionResult<Plan>> CreateDraft(
        [FromBody] CreateScheduleDraftRequest request, CancellationToken ct) =>
        Ok(await schedulingService.CreateDraftAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("drafts/{planId:guid}/blocks")]
    public async Task<ActionResult<ScheduleBlock>> AddDraftBlock(
        Guid planId, [FromBody] UpsertDraftBlockRequest request, CancellationToken ct) =>
        Ok(await schedulingService.AddDraftBlockAsync(currentUser.GetRequiredUserId(), planId, request, ct));

    [HttpPatch("drafts/{planId:guid}/blocks/{blockId:guid}")]
    public async Task<ActionResult<ScheduleBlock>> UpdateDraftBlock(
        Guid planId, Guid blockId, [FromBody] UpsertDraftBlockRequest request, CancellationToken ct) =>
        Ok(await schedulingService.UpdateDraftBlockAsync(currentUser.GetRequiredUserId(), planId, blockId, request, ct));

    [HttpDelete("drafts/{planId:guid}/blocks/{blockId:guid}")]
    public async Task<IActionResult> DeleteDraftBlock(Guid planId, Guid blockId, CancellationToken ct)
    {
        await schedulingService.DeleteDraftBlockAsync(currentUser.GetRequiredUserId(), planId, blockId, ct);
        return NoContent();
    }

    [HttpPost("drafts/{planId:guid}/blocks/{blockId:guid}/split")]
    public async Task<ActionResult<IReadOnlyList<ScheduleBlock>>> SplitBlock(
        Guid planId, Guid blockId, [FromBody] SplitBlockRequest request, CancellationToken ct) =>
        Ok(await schedulingService.SplitBlockAsync(currentUser.GetRequiredUserId(), planId, blockId, request, ct));

    [HttpPost("drafts/{planId:guid}/preview")]
    public async Task<ActionResult<DraftPreviewDto>> PreviewDraft(Guid planId, CancellationToken ct) =>
        Ok(await schedulingService.PreviewDraftAsync(currentUser.GetRequiredUserId(), planId, ct));

    [HttpPost("drafts/{planId:guid}/publish")]
    public async Task<ActionResult<Plan>> PublishDraft(
        Guid planId, [FromBody] PublishDraftRequest request, CancellationToken ct) =>
        Ok(await schedulingService.PublishDraftAsync(currentUser.GetRequiredUserId(), planId, request, ct));

    [HttpPost("blocks/{blockId:guid}/outcome")]
    public async Task<ActionResult<ScheduleBlock>> SetBlockOutcome(
        Guid blockId, [FromBody] SetBlockOutcomeRequest request, CancellationToken ct) =>
        Ok(await schedulingService.SetBlockOutcomeAsync(currentUser.GetRequiredUserId(), blockId, request, ct));

    [HttpPost("blocks/{blockId:guid}/link-actual")]
    public async Task<ActionResult<BlockActualLink>> LinkActual(
        Guid blockId, [FromBody] LinkActualToBlockRequest request, CancellationToken ct) =>
        Ok(await schedulingService.LinkActualToBlockAsync(currentUser.GetRequiredUserId(), blockId, request, ct));

    [HttpPut("priorities/{date}")]
    public async Task<ActionResult<IReadOnlyList<DailyPriorityLink>>> SetDailyPriorities(
        DateOnly date, [FromBody] SetDailyPrioritiesRequest request, CancellationToken ct) =>
        Ok(await schedulingService.SetDailyPrioritiesAsync(currentUser.GetRequiredUserId(), date, request, ct));

    [HttpPost("replans")]
    public async Task<ActionResult<ReplanResultDto>> Replan(
        [FromBody] ReplanRequest request, CancellationToken ct) =>
        Ok(await schedulingService.ReplanAsync(currentUser.GetRequiredUserId(), request, ct));
}
