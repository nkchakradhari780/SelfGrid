using Backend.BuildingBlocks.Security;
using Backend.Modules.Notifications.Application;
using Backend.Modules.Notifications.Domain;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace Backend.Modules.Notifications.Presentation;

[ApiController]
[Authorize]
[Route("api/v1/notifications")]
public sealed class NotificationsController(INotificationService notificationService, ICurrentUser currentUser) : ControllerBase
{
    [HttpGet]
    public async Task<ActionResult<IReadOnlyList<Notification>>> List([FromQuery] bool unreadOnly = false, CancellationToken ct = default) =>
        Ok(await notificationService.ListAsync(currentUser.GetRequiredUserId(), unreadOnly, ct));

    [HttpPost("{notificationId:guid}/read")]
    public async Task<IActionResult> MarkRead(Guid notificationId, CancellationToken ct)
    {
        await notificationService.MarkReadAsync(currentUser.GetRequiredUserId(), notificationId, ct);
        return NoContent();
    }

    [HttpPost("read-all")]
    public async Task<IActionResult> MarkAllRead(CancellationToken ct)
    {
        await notificationService.MarkAllReadAsync(currentUser.GetRequiredUserId(), ct);
        return NoContent();
    }

    [HttpPost("check-reminders")]
    public async Task<ActionResult<ReminderDispatchResultDto>> CheckReminders(
        [FromQuery] bool ignoreQuietHours = false, CancellationToken ct = default) =>
        Ok(await notificationService.CheckAndDispatchRemindersAsync(currentUser.GetRequiredUserId(), ignoreQuietHours, ct));

    [HttpGet("preferences")]
    public async Task<ActionResult<NotificationPreference>> GetPreferences(CancellationToken ct) =>
        Ok(await notificationService.GetPreferencesAsync(currentUser.GetRequiredUserId(), ct));

    [HttpPatch("preferences")]
    public async Task<ActionResult<NotificationPreference>> UpdatePreferences(
        [FromBody] UpdateNotificationPreferenceRequest request, CancellationToken ct) =>
        Ok(await notificationService.UpdatePreferencesAsync(currentUser.GetRequiredUserId(), request, ct));
}
