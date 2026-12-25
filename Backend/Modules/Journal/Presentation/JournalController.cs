using Backend.BuildingBlocks.Security;
using Backend.Modules.Journal.Application;
using Backend.Modules.Journal.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Journal.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/journal/entries")]
public sealed class JournalController(IJournalService journalService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<JournalEntry>>> List(
        [FromQuery] DateOnly? from = null,
        [FromQuery] DateOnly? to = null,
        [FromQuery] string? q = null,
        [FromQuery] string? periodType = null,
        CancellationToken ct = default) =>
        Ok(await journalService.ListAsync(currentUser.GetRequiredUserId(), from, to, q, periodType, ct));

    [HttpPost]
    public async Task<ActionResult<JournalEntry>> Create([FromBody] CreateJournalEntryRequest request, CancellationToken ct) =>
        Ok(await journalService.CreateAsync(currentUser.GetRequiredUserId(), request, ct));
}
