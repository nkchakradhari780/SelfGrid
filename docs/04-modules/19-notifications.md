# Notifications
Requirement: FR-19

## Functional scope
- In-app/email/browser reminders
- quiet hours
- snooze
- daily/weekly/monthly reviews

## Domain records
Notification, Preference, Delivery.

## Business rules
Idempotent delivery; opt-in channels; timezone-aware jobs.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Retry job without duplicate notification. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.
