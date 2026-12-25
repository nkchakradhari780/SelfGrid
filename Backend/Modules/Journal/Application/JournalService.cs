using Backend.Data;
using Backend.Modules.Analytics.Application;
using Backend.Modules.Journal.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Journal.Application;

public sealed class JournalService(AppDbContext db, IActivityService activityService) : IJournalService
{
    public async Task<IReadOnlyList<JournalEntry>> ListAsync(Guid ownerId, CancellationToken ct) =>
        await db.JournalEntries
            .Where(j => j.OwnerId == ownerId)
            .OrderByDescending(j => j.LocalDate)
            .Take(50)
            .ToListAsync(ct);

    public async Task<JournalEntry> CreateAsync(Guid ownerId, CreateJournalEntryRequest request, CancellationToken ct)
    {
        var entry = new JournalEntry
        {
            OwnerId = ownerId,
            PeriodType = string.IsNullOrWhiteSpace(request.PeriodType) ? "daily" : request.PeriodType.Trim(),
            LocalDate = request.LocalDate,
            Content = request.Content,
            MoodScore = request.MoodScore,
            EnergyScore = request.EnergyScore,
            IsPrivate = request.IsPrivate
        };
        db.JournalEntries.Add(entry);

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        // Private entries are hidden from unified timeline (INT-11) and never expose body text
        await activityService.UpsertAsync(new UpsertActivityCommand(
            ownerId, "journal", "journal_entry", entry.Id, null, entry.Version,
            "journal_logged", "reflection", $"Journal ({entry.PeriodType})",
            DateTimeOffset.UtcNow, tz, null, "completed",
            Visibility: entry.IsPrivate ? "hidden" : "normal"), ct);

        await db.SaveChangesAsync(ct);
        return entry;
    }
}
