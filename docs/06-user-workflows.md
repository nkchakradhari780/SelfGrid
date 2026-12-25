# User workflows
## Onboarding
Register → verify → login → profile → availability → goals → AI proposal → approval → daily dashboard.
## Daily execution
Review plan → start focus → complete task → persist activity → award XP once → invalidate dashboard → review.
## AI replanning
Retrieve authorized context → identify conflicts → propose diff → approve with version check → commit → audit.
## Finance
Select account/category → enter decimal amount/date → validate → commit transaction → update summary. Transfers debit/credit atomically.
## Recovery
On conflict show latest version; on provider failure preserve draft and allow manual editing; on session expiry refresh once or request login.
```mermaid
sequenceDiagram
 User->>API: Approve proposal
 API->>DB: Validate owner and version, commit
 DB-->>API: Success
 API->>Redis: Invalidate cache
 API-->>User: Updated plan
```
