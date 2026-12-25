# Professional Development
Requirement: FR-14

## Functional scope
- English
- vocabulary
- speaking prompts
- writing feedback
- mock interviews
- networking goals

## Domain records
Exercise, PracticeSession.

## Business rules
Voice deferred; feedback not fabricated assessment.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Save practice and show history. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

## Integrated tracking extension
See [detailed Communication and professional growth requirements](../21-integrated-development/02-communication.md), mandatory for this module.
