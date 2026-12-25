# Planning
Requirement: FR-05

## Functional scope
- Yearly
- quarterly
- monthly
- weekly
- daily plans; custom missions
- phases
- time blocks
- versioning
- rescheduling

## Domain records
Mission, Plan, PlanVersion, ScheduleBlock.

## Business rules
Respect availability, sleep and dependencies; preserve completed history.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Preview schedule conflicts and approve a new version. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.
