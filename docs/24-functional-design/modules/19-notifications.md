# 19 — Notifications, reminders and reviews automation

Requirement anchor: FR-19 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Deliver helpful timely prompts without duplicate spam or pretending web reminders work without permission.

## Data ownership
Notification, NotificationPreference, ReminderRule, DeliveryAttempt, ScheduledReviewJob; owning task/plan/bill links.

## Domain rules
Idempotency by recipient/rule/occurrence/channel; scheduling timezone-aware, opt-in email/browser, quiet hours and snooze; background delivery uses durable jobs.

## Integration
Tasks/Habits/Calendar/Finance set reminders; review jobs create drafts not fictional journal text; SignalR unread badges.

## Page specifications

### FDS-19.01 — Notification inbox

**Suggested route:** `/notifications` (adapt to existing route if equivalent).

**Layout and widgets:** Unread/all tabs, grouped date, type icon, source title, timestamp, read state, bulk read and action link.

**On load / read contract:** GET notifications(cursor,unread,category) → id,category,safeText,sourceRef,createdAt,readAt,actionType; unread count.

**User actions → command and result:**
- MarkRead {id} or MarkAllRead up to boundary → update counter.
- Open source page with owner validation.
- Snooze {notificationId,until} if reminder → next delivery.
- Dismiss → hide not delete source.

**Validation and side effects:** No private journal text or financial amount in notifications unless explicit consent; idempotent mark read; missing linked record gracefully.

**Page states:** No unread; old expired link; failed snooze.

**Acceptance test:** Open task reminder, mark read, header counter correct in another tab.



### FDS-19.02 — Reminder rules

**Suggested route:** `/notifications/reminders` (adapt to existing route if equivalent).

**Layout and widgets:** List active task/habit/bill/custom reminders with schedule/timezone/channel/next run; create/edit/snooze, history.

**On load / read contract:** GET reminder rules and next occurrences, source refs, channel permission status.

**User actions → command and result:**
- CreateReminder {sourceRef,offsetOrLocalTime,recurrence,zone,channel} → rule.
- Edit/Pause/Delete rule → future occurrences updated.
- Snooze {occurrenceId,until} → unique future delivery.

**Validation and side effects:** No notifications on deleted sources; quiet hours policy explicit delay/suppress; no browser delivery if denied permission; no duplicate email or in-app rows.

**Page states:** Permission denied fallback in-app; expired schedule; next time unavailable.

**Acceptance test:** Retry due job and see one delivery per channel; snooze sends at selected time only.



### FDS-19.03 — Notification preferences and scheduled reviews

**Suggested route:** `/settings/notifications` (adapt to existing route if equivalent).

**Layout and widgets:** Category switches, channel preferences, daily morning/evening/weekly/monthly schedule, quiet hours, timezone, test notification.

**On load / read contract:** GET preferences + review schedules and channel capabilities, browser permission local state, next scheduled runs.

**User actions → command and result:**
- SavePreferences {categories,channels,quietStart,quietEnd,zone,reviewSchedules} → effective config.
- RequestBrowserPermission via user gesture.
- SendTest → clearly labeled test result.
- Open generated review draft.

**Validation and side effects:** No automatic browser permission request on load. Schedule user locale/DST; review generation uses actual data; background retry idempotent; no claim external email delivered without confirmation.

**Page states:** Channel not configured; denied; paused schedule; delivery failure status.

**Acceptance test:** Set 10 PM daily review local time; job generates one draft, notification respects quiet hours.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
