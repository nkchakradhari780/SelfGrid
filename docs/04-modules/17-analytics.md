# Analytics
Requirement: FR-17

## Functional scope
- Dashboard widgets
- daily to yearly reports
- trends
- heatmaps
- comparisons
- export

## Domain records
MetricSnapshot, DashboardLayout.

## Business rules
Missing differs from zero; explain denominators; no fabricated data.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Compare dashboard counts with source records. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.


## V4 contribution graph update

Own contribution graph projections and APIs; see ../23-contribution-graphs/.
