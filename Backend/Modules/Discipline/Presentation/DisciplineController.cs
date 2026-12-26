using Backend.BuildingBlocks.Security;
using Backend.Modules.Discipline.Application;
using Backend.Modules.Discipline.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Discipline.Presentation;

[ApiController]
[Authorize]
[Route("api/v1")]
public sealed class DisciplineController(IDisciplineService disciplineService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("discipline/today")]
    public async Task<ActionResult<DailyChecklistDto>> GetTodayChecklist(
        [FromQuery] DateOnly? date = null, CancellationToken ct = default) =>
        Ok(await disciplineService.GetDailyChecklistAsync(currentUser.GetRequiredUserId(), date, ct));

    [HttpGet("avoidance/rules")]
    public async Task<ActionResult<IReadOnlyList<AvoidanceRuleViewDto>>> ListRules(
        [FromQuery] bool includeArchived = false, CancellationToken ct = default) =>
        Ok(await disciplineService.ListRulesAsync(currentUser.GetRequiredUserId(), includeArchived, ct));

    [HttpPost("avoidance/rules")]
    public async Task<ActionResult<AvoidanceRule>> CreateRule(
        [FromBody] CreateAvoidanceRuleRequest request, CancellationToken ct) =>
        Ok(await disciplineService.CreateRuleAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPatch("avoidance/rules/{ruleId:guid}")]
    public async Task<ActionResult<AvoidanceRule>> UpdateRule(
        Guid ruleId, [FromBody] UpdateAvoidanceRuleRequest request, CancellationToken ct) =>
        Ok(await disciplineService.UpdateRuleAsync(currentUser.GetRequiredUserId(), ruleId, request, ct));

    [HttpGet("avoidance/occurrences")]
    public async Task<ActionResult<IReadOnlyList<AvoidanceOccurrence>>> GetOccurrences(
        [FromQuery] DateOnly from, [FromQuery] DateOnly to, [FromQuery] Guid? ruleId = null, CancellationToken ct = default) =>
        Ok(await disciplineService.GetOccurrencesAsync(currentUser.GetRequiredUserId(), from, to, ruleId, ct));

    [HttpPost("avoidance/occurrences/{occurrenceId:guid}/check-in")]
    public async Task<ActionResult<AvoidanceOccurrence>> CheckIn(
        Guid occurrenceId, [FromBody] CheckInAvoidanceRequest request, CancellationToken ct) =>
        Ok(await disciplineService.CheckInOccurrenceAsync(currentUser.GetRequiredUserId(), occurrenceId, request, ct));

    [HttpGet("impact/incidents")]
    public async Task<ActionResult<IReadOnlyList<DisruptionIncident>>> ListIncidents(
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery] string? classification = null,
        [FromQuery] string? category = null,
        [FromQuery] Guid? ruleId = null,
        [FromQuery] int limit = 50,
        CancellationToken ct = default) =>
        Ok(await disciplineService.ListIncidentsAsync(currentUser.GetRequiredUserId(), from, to, classification, category, ruleId, limit, ct));

    [HttpGet("impact/incidents/{incidentId:guid}")]
    public async Task<ActionResult<IncidentDetailDto>> GetIncidentDetail(Guid incidentId, CancellationToken ct) =>
        Ok(await disciplineService.GetIncidentDetailAsync(currentUser.GetRequiredUserId(), incidentId, ct));

    [HttpPost("impact/incidents")]
    public async Task<ActionResult<IncidentDetailDto>> CreateIncident(
        [FromBody] CreateDisruptionIncidentRequest request, CancellationToken ct) =>
        Ok(await disciplineService.CreateIncidentAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPatch("impact/incidents/{incidentId:guid}")]
    public async Task<ActionResult<IncidentDetailDto>> UpdateIncident(
        Guid incidentId, [FromBody] UpdateDisruptionIncidentRequest request, CancellationToken ct) =>
        Ok(await disciplineService.UpdateIncidentAsync(currentUser.GetRequiredUserId(), incidentId, request, ct));

    [HttpDelete("impact/incidents/{incidentId:guid}")]
    public async Task<IActionResult> VoidIncident(
        Guid incidentId, [FromQuery] int? expectedVersion = null, [FromQuery] string? reason = null, CancellationToken ct = default)
    {
        await disciplineService.VoidIncidentAsync(currentUser.GetRequiredUserId(), incidentId, expectedVersion, reason, ct);
        return NoContent();
    }

    [HttpPost("impact/incidents/{incidentId:guid}/links")]
    public async Task<ActionResult<IReadOnlyList<ImpactLink>>> AddLinks(
        Guid incidentId, [FromBody] IReadOnlyList<ImpactLinkInput> links, CancellationToken ct) =>
        Ok(await disciplineService.AddImpactLinksAsync(currentUser.GetRequiredUserId(), incidentId, links, ct));

    [HttpPost("impact/incidents/{incidentId:guid}/evaluate")]
    public async Task<ActionResult<EvaluateIncidentDto>> EvaluateIncident(Guid incidentId, CancellationToken ct) =>
        Ok(await disciplineService.EvaluateIncidentAsync(currentUser.GetRequiredUserId(), incidentId, ct));

    [HttpPost("impact/assessments/{assessmentId:guid}/confirm")]
    public async Task<ActionResult<ConfirmAssessmentResultDto>> ConfirmAssessment(
        Guid assessmentId, [FromBody] ConfirmBreachAssessmentRequest request, CancellationToken ct) =>
        Ok(await disciplineService.ConfirmAssessmentAsync(currentUser.GetRequiredUserId(), assessmentId, request, ct));

    [HttpPost("impact/assessments/{assessmentId:guid}/dismiss")]
    public async Task<ActionResult<BreachAssessment>> DismissAssessment(
        Guid assessmentId, [FromBody] DismissBreachAssessmentRequest request, CancellationToken ct) =>
        Ok(await disciplineService.DismissAssessmentAsync(currentUser.GetRequiredUserId(), assessmentId, request, ct));

    [HttpGet("impact/analytics")]
    public async Task<ActionResult<ImpactAnalyticsDto>> GetImpactAnalytics(
        [FromQuery] string period = "weekly",
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery] string? lifeArea = null,
        [FromQuery] Guid? ruleId = null,
        CancellationToken ct = default) =>
        Ok(await disciplineService.GetImpactAnalyticsAsync(currentUser.GetRequiredUserId(), period, from, to, lifeArea, ruleId, ct));
}
