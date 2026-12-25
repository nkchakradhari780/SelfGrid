# Learning
Requirement: FR-08

## Functional scope
- Skills
- roadmaps
- topics
- prerequisites
- resources
- exercises
- assessments
- revision
- session logs

## Domain records
Skill, Topic, LearningSession, Assessment, Revision.

## Business rules
Time spent is not mastery; mastery requires explicit evidence or confirmation.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Log session and assessment; show separate hours and mastery. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

## Integrated tracking extension
See [detailed Technical learning requirements](../21-integrated-development/01-technical.md), mandatory for this module.
