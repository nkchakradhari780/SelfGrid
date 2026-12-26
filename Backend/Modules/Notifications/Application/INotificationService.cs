using Backend.Modules.Notifications.Domain;

namespace Backend.Modules.Notifications.Application;

public sealed record UpdateNotificationPreferenceRequest(
    TimeOnly QuietHoursStart,
    TimeOnly QuietHoursEnd,
    bool InAppEnabled,
    bool EmailEnabled);

public sealed record ReminderDispatchResultDto(
    int DispatchedCount,
    bool SuppressedByQuietHours,
    IReadOnlyList<Notification> CreatedNotifications);

public interface INotificationService
{
    Task<IReadOnlyList<Notification>> ListAsync(Guid ownerId, bool unreadOnly, CancellationToken ct);
    Task<Notification> SendIdempotentAsync(Guid ownerId, string title, string body, string deduplicationKey, CancellationToken ct);
    Task<ReminderDispatchResultDto> CheckAndDispatchRemindersAsync(Guid ownerId, bool ignoreQuietHours, CancellationToken ct);
    Task MarkReadAsync(Guid ownerId, Guid notificationId, CancellationToken ct);
    Task MarkAllReadAsync(Guid ownerId, CancellationToken ct);
    Task<NotificationPreference> GetPreferencesAsync(Guid ownerId, CancellationToken ct);
    Task<NotificationPreference> UpdatePreferencesAsync(Guid ownerId, UpdateNotificationPreferenceRequest request, CancellationToken ct);
}
