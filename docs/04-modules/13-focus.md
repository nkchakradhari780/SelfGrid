# Focus
Requirement: FR-13

## Functional scope
- Time blocks
- Pomodoro
- pause/resume
- manual time logs
- distraction and screen-time records

## Domain records
FocusSession, TimeLog.

## Business rules
No OS-wide tracking in web; prevent overlapping counted sessions.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Pause timer and verify actual active duration. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

## Integrated tracking extension
See [detailed Productivity and time requirements](../21-integrated-development/05-productivity.md), mandatory for this module.
