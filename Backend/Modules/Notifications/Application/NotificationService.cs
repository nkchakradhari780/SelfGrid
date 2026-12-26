using Backend.Data;
using Backend.Modules.Notifications.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Modules.Notifications.Application;

public sealed class NotificationService(AppDbContext db) : INotificationService
{
    public async Task<IReadOnlyList<Notification>> ListAsync(Guid ownerId, bool unreadOnly, CancellationToken ct)
    {
        var query = db.Notifications.Where(n => n.OwnerId == ownerId);
        if (unreadOnly) query = query.Where(n => !n.IsRead);
        return await query.OrderByDescending(n => n.CreatedAtUtc).Take(50).ToListAsync(ct);
    }

    public async Task<Notification> SendIdempotentAsync(
        Guid ownerId, string title, string body, string deduplicationKey, CancellationToken ct)
    {
        var existing = await db.Notifications.FirstOrDefaultAsync(
            n => n.OwnerId == ownerId && n.DeduplicationKey == deduplicationKey, ct);
        if (existing is not null) return existing;

        var notification = new Notification
        {
            OwnerId = ownerId,
            Title = title.Trim(),
            Body = body.Trim(),
            DeduplicationKey = deduplicationKey
        };
        db.Notifications.Add(notification);
        await db.SaveChangesAsync(ct);
        return notification;
    }

    public async Task<ReminderDispatchResultDto> CheckAndDispatchRemindersAsync(
        Guid ownerId, bool ignoreQuietHours, CancellationToken ct)
    {
        var pref = await GetPreferencesAsync(ownerId, ct);
        if (!pref.InAppEnabled)
        {
            return new ReminderDispatchResultDto(0, true, []);
        }

        var tz = await db.UserProfiles
            .Where(p => p.UserId == ownerId)
            .Select(p => p.TimezoneId)
            .FirstOrDefaultAsync(ct) ?? "Asia/Kolkata";

        var localNow = ConvertUtcToLocal(DateTimeOffset.UtcNow, tz);
        var today = DateOnly.FromDateTime(localNow.DateTime);
        var localTime = TimeOnly.FromDateTime(localNow.DateTime);

        if (!ignoreQuietHours && IsWithinQuietHours(localTime, pref.QuietHoursStart, pref.QuietHoursEnd))
        {
            return new ReminderDispatchResultDto(0, true, []);
        }

        var created = new List<Notification>();

        // 1. Schedule reminder if blocks remain Scheduled today
        var openBlocksToday = await db.ScheduleBlocks
            .CountAsync(b => b.OwnerId == ownerId && !b.IsDraft && b.Date == today && b.Status == "Scheduled", ct);
        if (openBlocksToday > 0)
        {
            var n = await AddIfMissingAsync(
                ownerId,
                "Schedule check-in",
                $"You have {openBlocksToday} scheduled time block(s) planned for {today}. Adjust or mark outcomes as your day unfolds.",
                $"sched_open:{today:yyyy-MM-dd}",
                ct);
            if (n is not null) created.Add(n);
        }

        // 2. Avoidance check-in reminder (non-shaming neutral prompt)
        var pendingAvoidance = await db.AvoidanceOccurrences
            .CountAsync(o => o.OwnerId == ownerId && o.LocalDate == today && o.Status == "Pending", ct);
        if (pendingAvoidance > 0)
        {
            var n = await AddIfMissingAsync(
                ownerId,
                "Evening avoidance check-in",
                $"You have {pendingAvoidance} active boundary check-in(s) for {today}. Log Avoided, Within Limit, Unknown, or Excused.",
                $"avoid_checkin:{today:yyyy-MM-dd}",
                ct);
            if (n is not null) created.Add(n);
        }

        // 3. Weekly review reminder when week has incidents or completed/partial blocks
        var dow = today.DayOfWeek == DayOfWeek.Sunday ? 7 : (int)today.DayOfWeek;
        var weekStart = today.AddDays(-(dow - 1));
        var weekEnd = weekStart.AddDays(6);
        var hasWeeklyActivity = await db.DisruptionIncidents.AnyAsync(
            i => i.OwnerId == ownerId && i.LocalDate >= weekStart && i.LocalDate <= weekEnd && i.ReviewStatus != "Voided", ct)
            || await db.ScheduleBlocks.AnyAsync(
                b => b.OwnerId == ownerId && !b.IsDraft && b.Date >= weekStart && b.Date <= weekEnd && (b.Status == "Completed" || b.Status == "Partial"), ct);

        if (hasWeeklyActivity)
        {
            var n = await AddIfMissingAsync(
                ownerId,
                "Weekly schedule & impact review ready",
                $"Review your schedule adherence, disruptions, and recovery actions for {weekStart:MMM dd}–{weekEnd:MMM dd}.",
                $"weekly_impact_digest:{weekStart:yyyy-MM-dd}",
                ct);
            if (n is not null) created.Add(n);
        }

        if (created.Count > 0)
        {
            await db.SaveChangesAsync(ct);
        }

        return new ReminderDispatchResultDto(created.Count, false, created);
    }

    public async Task MarkReadAsync(Guid ownerId, Guid notificationId, CancellationToken ct)
    {
        var notification = await db.Notifications.FirstOrDefaultAsync(
            n => n.Id == notificationId && n.OwnerId == ownerId, ct)
            ?? throw new KeyNotFoundException("Notification not found.");

        if (!notification.IsRead)
        {
            notification.IsRead = true;
            notification.ReadAtUtc = DateTimeOffset.UtcNow;
            await db.SaveChangesAsync(ct);
        }
    }

    public async Task MarkAllReadAsync(Guid ownerId, CancellationToken ct)
    {
        var unread = await db.Notifications
            .Where(n => n.OwnerId == ownerId && !n.IsRead)
            .ToListAsync(ct);

        if (unread.Count == 0) return;

        var now = DateTimeOffset.UtcNow;
        foreach (var n in unread)
        {
            n.IsRead = true;
            n.ReadAtUtc = now;
        }
        await db.SaveChangesAsync(ct);
    }

    public async Task<NotificationPreference> GetPreferencesAsync(Guid ownerId, CancellationToken ct)
    {
        var pref = await db.NotificationPreferences.FirstOrDefaultAsync(p => p.OwnerId == ownerId, ct);
        if (pref is not null) return pref;

        pref = new NotificationPreference { OwnerId = ownerId };
        db.NotificationPreferences.Add(pref);
        await db.SaveChangesAsync(ct);
        return pref;
    }

    public async Task<NotificationPreference> UpdatePreferencesAsync(
        Guid ownerId, UpdateNotificationPreferenceRequest request, CancellationToken ct)
    {
        var pref = await db.NotificationPreferences.FirstOrDefaultAsync(p => p.OwnerId == ownerId, ct);
        if (pref is null)
        {
            pref = new NotificationPreference { OwnerId = ownerId };
            db.NotificationPreferences.Add(pref);
        }

        pref.QuietHoursStart = request.QuietHoursStart;
        pref.QuietHoursEnd = request.QuietHoursEnd;
        pref.InAppEnabled = request.InAppEnabled;
        pref.EmailEnabled = request.EmailEnabled;
        pref.UpdatedAtUtc = DateTimeOffset.UtcNow;

        await db.SaveChangesAsync(ct);
        return pref;
    }

    private async Task<Notification?> AddIfMissingAsync(
        Guid ownerId, string title, string body, string deduplicationKey, CancellationToken ct)
    {
        var exists = await db.Notifications.AnyAsync(
            n => n.OwnerId == ownerId && n.DeduplicationKey == deduplicationKey, ct);
        if (exists) return null;

        var item = new Notification
        {
            OwnerId = ownerId,
            Title = title,
            Body = body,
            DeduplicationKey = deduplicationKey
        };
        db.Notifications.Add(item);
        return item;
    }

    private static bool IsWithinQuietHours(TimeOnly current, TimeOnly start, TimeOnly end)
    {
        if (start == end) return false;
        return start < end
            ? current >= start && current <= end
            : current >= start || current <= end;
    }

    private static DateTimeOffset ConvertUtcToLocal(DateTimeOffset utc, string timezoneId)
    {
        try
        {
            var tz = TimeZoneInfo.FindSystemTimeZoneById(timezoneId);
            return TimeZoneInfo.ConvertTime(utc, tz);
        }
        catch
        {
            return utc;
        }
    }
}
