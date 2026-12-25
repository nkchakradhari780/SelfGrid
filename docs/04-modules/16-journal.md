# Journal
Requirement: FR-16

## Functional scope
- Daily/weekly/monthly/yearly reflection
- mood
- energy
- gratitude
- private entries

## Domain records
JournalEntry, Reflection.

## Business rules
Explicit consent for AI retrieval; private from administrators.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Create private entry and deny unauthorized retrieval. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.

## Integrated tracking extension
See [detailed Reflection and personal improvement requirements](../21-integrated-development/10-reflection.md), mandatory for this module.
