using System.ComponentModel.DataAnnotations;
using Backend.Modules.Knowledge.Domain;

namespace Backend.Modules.Knowledge.Application;

public sealed record CreateBookRequest(
    [Required, MaxLength(200)] string Title,
    [MaxLength(120)] string? Author,
    [Range(1, 10000)] int TotalPages);

public sealed record LogReadingRequest(
    [Range(1, 2000)] int PagesRead,
    [Range(1, 1440)] int DurationMinutes,
    DateTimeOffset? OccurredAtUtc = null);

public sealed record CreateNoteRequest(
    [Required, MaxLength(200)] string Title,
    [Required, MaxLength(20000)] string Content,
    [MaxLength(300)] string? TagsCsv = null);

public interface IKnowledgeService
{
    Task<IReadOnlyList<Book>> ListBooksAsync(Guid ownerId, CancellationToken ct);
    Task<Book> CreateBookAsync(Guid ownerId, CreateBookRequest request, CancellationToken ct);
    Task<ReadingSession> LogReadingAsync(Guid ownerId, Guid bookId, LogReadingRequest request, CancellationToken ct);
    Task<IReadOnlyList<KnowledgeNote>> SearchNotesAsync(Guid ownerId, string? query, CancellationToken ct);
    Task<KnowledgeNote> CreateNoteAsync(Guid ownerId, CreateNoteRequest request, CancellationToken ct);
}
