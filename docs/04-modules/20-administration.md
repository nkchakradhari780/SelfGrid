# Administration
Requirement: FR-20

## Functional scope
- Account status
- feature flags
- health
- AI usage
- jobs
- privacy settings
- export/deletion

## Domain records
AuditLog, FeatureFlag, ExportRequest.

## Business rules
Least privilege; no unrestricted private records; audit admin actions.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Admin suspends account but cannot read journal. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.
