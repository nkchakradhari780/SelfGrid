namespace Backend.Modules.Notifications.Domain;

public sealed class Notification
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public string Title { get; set; } = string.Empty;
    public string Body { get; set; } = string.Empty;
    public string Channel { get; set; } = "in_app";
    public string DeduplicationKey { get; set; } = string.Empty;
    public bool IsRead { get; set; }
    public DateTimeOffset? ReadAtUtc { get; set; }
    public DateTimeOffset CreatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}

public sealed class NotificationPreference
{
    public Guid Id { get; set; } = Guid.NewGuid();
    public Guid OwnerId { get; set; }
    public TimeOnly QuietHoursStart { get; set; } = new(22, 30);
    public TimeOnly QuietHoursEnd { get; set; } = new(7, 0);
    public bool InAppEnabled { get; set; } = true;
    public bool EmailEnabled { get; set; } = false;
    public DateTimeOffset UpdatedAtUtc { get; set; } = DateTimeOffset.UtcNow;
}
