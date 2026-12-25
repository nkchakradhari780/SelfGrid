using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Knowledge.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Knowledge.Application;

public sealed class KnowledgeService(AppDbContext db, IActivityService activityService) : IKnowledgeService
{
    public async Task<IReadOnlyList<Book>> ListBooksAsync(Guid ownerId, CancellationToken ct) =>
        await db.Books.Where(b => b.OwnerId == ownerId).OrderByDescending(b => b.UpdatedAtUtc).ToListAsync(ct);

    public async Task<Book> CreateBookAsync(Guid ownerId, CreateBookRequest request, CancellationToken ct)
    {
        var book = new Book
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            Author = request.Author?.Trim(),
            TotalPages = request.TotalPages
        };
        db.Books.Add(book);
        await db.SaveChangesAsync(ct);
        return book;
    }

    public async Task<ReadingSession> LogReadingAsync(Guid ownerId, Guid bookId, LogReadingRequest request, CancellationToken ct)
    {
        var book = await db.Books.FirstOrDefaultAsync(b => b.Id == bookId && b.OwnerId == ownerId, ct)
                   ?? throw new KeyNotFoundException("Book not found.");

        var occurredAt = request.OccurredAtUtc ?? DateTimeOffset.UtcNow;
        var session = new ReadingSession
        {
            OwnerId = ownerId,
            BookId = book.Id,
            PagesRead = request.PagesRead,
            DurationMinutes = request.DurationMinutes,
            OccurredAtUtc = occurredAt
        };
        db.ReadingSessions.Add(session);

        book.PagesRead = Math.Min(book.TotalPages, book.PagesRead + request.PagesRead);
        if (book.PagesRead >= book.TotalPages) book.Status = "completed";
        book.UpdatedAtUtc = DateTimeOffset.UtcNow;
        book.Version++;

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        await activityService.UpsertAsync(new UpsertActivityCommand(
            ownerId, "knowledge", "reading_session", session.Id, null, session.Version,
            "reading_logged", "reading", $"Read {book.Title} ({request.PagesRead} pages)",
            occurredAt, tz, request.DurationMinutes * 60, "completed"), ct);

        await db.SaveChangesAsync(ct);
        return session;
    }

    public async Task<IReadOnlyList<KnowledgeNote>> SearchNotesAsync(Guid ownerId, string? query, CancellationToken ct)
    {
        var q = db.KnowledgeNotes.Where(n => n.OwnerId == ownerId);
        if (!string.IsNullOrWhiteSpace(query))
        {
            var term = query.Trim().ToLowerInvariant();
            q = q.Where(n => n.Title.ToLower().Contains(term) || n.Content.ToLower().Contains(term));
        }
        return await q.OrderByDescending(n => n.UpdatedAtUtc).Take(50).ToListAsync(ct);
    }

    public async Task<KnowledgeNote> CreateNoteAsync(Guid ownerId, CreateNoteRequest request, CancellationToken ct)
    {
        var note = new KnowledgeNote
        {
            OwnerId = ownerId,
            Title = request.Title.Trim(),
            Content = request.Content,
            TagsCsv = request.TagsCsv?.Trim() ?? string.Empty
        };
        db.KnowledgeNotes.Add(note);
        await db.SaveChangesAsync(ct);
        return note;
    }
}
