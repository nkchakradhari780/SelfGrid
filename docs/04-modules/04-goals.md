# Goals
Requirement: FR-04

## Functional scope
- Life vision
- long-term and annual goals
- SMART targets
- milestones
- dependencies
- progress logs
- pause/archive

## Domain records
Goal, Milestone, ProgressLog.

## Business rules
Progress from measurable outcomes; reject dependency cycles.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Complete a milestone and verify goal progress. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.
