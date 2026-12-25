# Health
Requirement: FR-10

## Functional scope
- Workout plans/logs
- sets/reps
- sleep
- meals
- water
- groceries
- cooking
- chores
- recovery

## Domain records
Workout, SleepLog, MealLog, WaterLog.

## Business rules
Wellness only; no diagnosis; rest and privacy supported.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Log overnight sleep and show correct duration. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

## Integrated tracking extension
See [detailed Fitness and lifestyle requirements](../21-integrated-development/07-health.md), mandatory for this module.
