using Backend.BuildingBlocks.Security;
using Backend.Modules.Knowledge.Application;
using Backend.Modules.Knowledge.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Knowledge.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/knowledge")]
public sealed class KnowledgeController(IKnowledgeService knowledgeService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet("books")]
    public async Task<ActionResult<IReadOnlyList<Book>>> ListBooks(CancellationToken ct) =>
        Ok(await knowledgeService.ListBooksAsync(currentUser.GetRequiredUserId(), ct));

    [HttpPost("books")]
    public async Task<ActionResult<Book>> CreateBook([FromBody] CreateBookRequest request, CancellationToken ct) =>
        Ok(await knowledgeService.CreateBookAsync(currentUser.GetRequiredUserId(), request, ct));

    [HttpPost("books/{bookId:guid}/sessions")]
    public async Task<ActionResult<ReadingSession>> LogReading(
        Guid bookId, [FromBody] LogReadingRequest request, CancellationToken ct) =>
        Ok(await knowledgeService.LogReadingAsync(currentUser.GetRequiredUserId(), bookId, request, ct));

    [HttpGet("notes")]
    public async Task<ActionResult<IReadOnlyList<KnowledgeNote>>> SearchNotes([FromQuery] string? q, CancellationToken ct) =>
        Ok(await knowledgeService.SearchNotesAsync(currentUser.GetRequiredUserId(), q, ct));

    [HttpPost("notes")]
    public async Task<ActionResult<KnowledgeNote>> CreateNote([FromBody] CreateNoteRequest request, CancellationToken ct) =>
        Ok(await knowledgeService.CreateNoteAsync(currentUser.GetRequiredUserId(), request, ct));
}
