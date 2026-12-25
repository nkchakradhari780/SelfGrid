# Projects
Requirement: FR-09

## Functional scope
- Personal projects
- phases
- milestones
- backlog
- Kanban
- repository links
- notes
- deadlines

## Domain records
Project, ProjectPhase, ProjectMilestone.

## Business rules
Reuse task records; do not duplicate time or XP.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Link task to project and learning goal without double counting. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

## Integrated tracking extension
See [detailed Personal projects and career requirements](../21-integrated-development/09-projects.md), mandatory for this module.


## Expanded specification
See [personal project lifecycle](../22-personal-projects/01-project-lifecycle.md) and all five documents in that directory; PP-01–08 are normative.
