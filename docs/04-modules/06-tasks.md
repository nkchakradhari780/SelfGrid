# Tasks
Requirement: FR-06

## Functional scope
- CRUD
- subtasks
- checklist
- recurrence
- priority
- due dates
- board/list/calendar
- attachments
- time logs
- bulk actions

## Domain records
Task, Dependency, ChecklistItem, ActivityLog.

## Business rules
Completion is idempotent; reject cycles; preserve activity history.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Complete twice and award XP once. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.
