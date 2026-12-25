# Habits
Requirement: FR-07

## Functional scope
- Daily/weekly/custom recurrence
- numeric/duration/boolean logs
- streaks
- rest days
- heatmap
- pause

## Domain records
Habit, HabitSchedule, HabitLog.

## Business rules
One occurrence per scheduled slot; rest days excluded from adherence denominator.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Log a habit and verify streak across planned rest. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

## Integrated tracking extension
See [detailed Habits and routines requirements](../21-integrated-development/03-habits.md), mandatory for this module.

## Integrated tracking extension
See [detailed Consistency and discipline requirements](../21-integrated-development/06-discipline.md), mandatory for this module.
