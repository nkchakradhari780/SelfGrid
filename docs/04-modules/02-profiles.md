# Profiles
Requirement: FR-02

## Functional scope
- Conversational onboarding
- timezone
- currency
- work hours
- commute
- sleep
- available study time
- preferences
- life areas

## Domain records
Profile, Preference, Availability.

## Business rules
Optional sensitive fields may be skipped; changes do not silently rewrite plans.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Change work hours and preview affected schedule. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.
