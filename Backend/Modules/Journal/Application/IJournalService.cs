using System.ComponentModel.DataAnnotations;
using Backend.Modules.Journal.Domain;

namespace Backend.Modules.Journal.Application;

public sealed record CreateJournalEntryRequest(
    [MaxLength(32)] string PeriodType,
    DateOnly LocalDate,
    [Required, MaxLength(20000)] string Content,
    [Range(1, 5)] int? MoodScore = null,
    [Range(1, 5)] int? EnergyScore = null,
    bool IsPrivate = true);

public interface IJournalService
{
    Task<IReadOnlyList<JournalEntry>> ListAsync(
        Guid ownerId,
        DateOnly? from,
        DateOnly? to,
        string? query,
        string? periodType,
        CancellationToken ct);
    Task<JournalEntry> CreateAsync(Guid ownerId, CreateJournalEntryRequest request, CancellationToken ct);
}
