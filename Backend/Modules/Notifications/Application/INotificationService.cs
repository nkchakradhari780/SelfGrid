using Backend.Modules.Notifications.Domain;

namespace Backend.Modules.Notifications.Application;

public sealed record UpdateNotificationPreferenceRequest(
    TimeOnly QuietHoursStart,
    TimeOnly QuietHoursEnd,
    bool InAppEnabled,
    bool EmailEnabled);

public interface INotificationService
{
    Task<IReadOnlyList<Notification>> ListAsync(Guid ownerId, bool unreadOnly, CancellationToken ct);
    Task<Notification> SendIdempotentAsync(Guid ownerId, string title, string body, string deduplicationKey, CancellationToken ct);
    Task MarkReadAsync(Guid ownerId, Guid notificationId, CancellationToken ct);
    Task MarkAllReadAsync(Guid ownerId, CancellationToken ct);
    Task<NotificationPreference> GetPreferencesAsync(Guid ownerId, CancellationToken ct);
    Task<NotificationPreference> UpdatePreferencesAsync(Guid ownerId, UpdateNotificationPreferenceRequest request, CancellationToken ct);
}
