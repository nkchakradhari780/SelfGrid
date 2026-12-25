# Identity
Requirement: FR-01

## Functional scope
- Register
- verify email
- login
- logout
- reset/change password
- remember me
- list/revoke devices
- account deletion/export

## Domain records
User, Session, RefreshToken.

## Business rules
Only verified active accounts authenticate; rotate tokens atomically; administrator cannot read private content.

## Workflow
Owner opens feature, loads authorized records, submits validated change, service commits transaction, emits relevant event, invalidates cache and refreshes UI. AI mutations use the same service with approval where required.

## Acceptance
Register then login; revoke session and reject subsequent protected requests. Also test empty state, invalid input, cross-user access, concurrent updates and dependency failure where applicable.
