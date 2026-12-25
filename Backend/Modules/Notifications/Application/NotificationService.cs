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
}
