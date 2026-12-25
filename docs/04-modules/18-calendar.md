# Calendar
Requirement: FR-18

## Functional scope
- Day/week/month/agenda
- drag/drop
- recurrence
- filters
- conflict detection
- iCalendar export

## Domain records
CalendarEvent, Recurrence.

## Business rules
Reference source tasks rather than duplicate; timezone-aware.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Move event and update linked schedule. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.
