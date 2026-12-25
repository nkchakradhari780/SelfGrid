# Gamification
Requirement: FR-12

## Functional scope
- XP ledger
- levels
- badges
- challenges
- milestones
- personal bests
- streaks

## Domain records
XpEntry, Level, Achievement, UserAchievement.

## Business rules
Unique source event; reversals append ledger entries; no rewards for toggling.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Retry completion and reverse it; verify ledger balance. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.
