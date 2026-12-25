# Data contracts and system interactions

## Design mapping (not a new API implementation)
The per-page GET labels and command names are logical contracts. Match to current OpenAPI/routes/DTOs. Add endpoint only if missing equivalent behavior. Angular communicates with ASP.NET API through typed feature data-access. Owner comes from JWT/session principal, never UI-supplied userId. PostgreSQL authoritative; Redis cache-aside for read acceleration/session state per V4; no direct browser-to-database or Redis access. Use cancellation tokens, validation, resource authorization, audit and transaction boundaries.

| Operation | Request | Response / result |
|---|---|---|
| List | filters, range, cursor, limit (bounded), sort | items, nextCursor, optional total, asOfUtc |
| Single read | resource ID & version if conditional | detail + version + source refs |
| Create | typed DTO, idempotency key if retry-sensitive | 201 id, persisted fields, version, links |
| Update | changed fields, If-Match or expected version | updated persisted representation/version |
| Domain action | resource id, expectedVersion, action-specific evidence | new state, source refs, activity/result receipt |
| Projection read | owner implicit, local range/dimension, filters | values, numerator/denominator, target/version, coverage, asOfUtc |
| Background/export | source/range/format | 202 job id, status endpoint and authorized download after ready |

Use RFC 9457 Problem Details (existing format if equivalent). Example: 409 conflict for optimistic concurrency with safe current version; 400 malformed/validation; 422 domain transition when convention supports; 401 unauthorized, 403 policy denial, 404 non-owned/unavailable ID, 429 rate limit; no 200 for failed mutation. Use opaque ID types matching existing DB. UTC ISO date-time instants, YYYY-MM-DD local date, IANA zone. Periods generally start inclusive/end exclusive; contribution endpoint follows V4 inclusive from/to. Currency code + decimal string in JS boundary where precision matters. Backend uses fixed precision.

## Owner map
| Data | Authoritative writer | Consumers |
|---|---|---|
| Credentials, sessions | Identity | all authenticated features |
| Availability/targets/life areas | Profiles/Planning as mapped | calendar, AI, analytics |
| Goal/milestone/progress | Goals | planner, dashboard |
| Plan, schedule block, mission | Planning | calendar, tasks, Today |
| Task lifecycle | Tasks | projects, Today, goals, XP |
| Habit occurrence/outcome | Habits | discipline, Today, analytics |
| Learning session/topic mastery | Learning | skills, goals, project attribution |
| Project work/deliverable | Projects | goals, technical links, analytics |
| Focus segments/time | Focus | project/learning/work attribution |
| Finance transaction | Finance | project cost, dashboard, report |
| Workout/meal/sleep | Health | habits and analytics |
| Practice session | Professional development | learning/communication summaries |
| Reading/note | Knowledge | reading habits/learning/project |
| Reflections | Journal | reviews; consented AI only |
| XP award | Gamification ledger | dashboard/graphs |
| Notification delivery | Notifications | app inbox/admin health |
| Aggregates/heatmap | Analytics read model | all dashboards and reports |

## Source activity and deduplication
Source entities retain semantic detail. Canonical Activity ID identifies a contribution and underlying work; attribution links connect dimensions without multiplying time. A task completion may be a separate eligible activity from work performed; do not automatically count both as separate reward if same reward policy. SourceID/eventID/client idempotency key are distinct. A correction emits updated source version, old/new dates and affected dims. Do not update analytics first. Show explicit pending aggregation rather than fabricated immediate consistency.

```mermaid
sequenceDiagram
 participant U as User/UI or approved AI
 participant S as Owning application service
 participant P as PostgreSQL
 participant W as Outbox worker
 participant R as Redis
 participant V as Dashboard/feature views
 U->>S: Validated command, key, version
 S->>P: Transaction source record + event
 P-->>S: Commit
 S-->>U: Saved result + source ID
 W->>P: Process event once; update projection/ledger
 W->>R: Invalidate/version affected user cache
 W-->>V: User-scoped SignalR refresh signal
 V->>S: Refetch authoritative view
```

If event processing fails, source remains saved, projection pending with observed timestamp; retry idempotently. Reconciliation/rebuild from source records. For strict consistency within one source aggregate use transaction; for cross-module eventual projection report lag. Never broadcast private data to all clients. A client reconnects and refetches current view.

## Concrete contract examples (illustrative IDs, not live endpoints)
Task completion (existing endpoint or equivalent):
```http
POST /api/v1/tasks/task-101/complete
Idempotency-Key: client-action-001
Content-Type: application/json

{"expectedVersion":3,"completedAt":"2026-12-25T14:00:00Z","notes":"Implemented first test."}
```
```json
{"id":"task-101","status":"Completed","version":4,"activityId":"act-task-101","xpStatus":"pending","completedAt":"2026-12-25T14:00:00Z"}
```
The UI displays completed from response; XP updates when ledger event processed (or returned verified actual award). Retry same key returns same logical outcome. If base version stale unexpectedly, show conflict, not second reward.

Learning session linked to existing project work:
```json
{"skillId":"flutter","topicId":"state-management","projectWorkRef":"work-21","method":"ProjectPractice","notes":"Implemented a provider","evidenceRef":null,"clientId":"learning-link-21"}
```
Response has link to work-21's canonical activity; do not invent another hour. If user logs independent session, require actual time interval/duration, timezone and optional source refs.

Metric example:
```json
{"metricId":"learning.minutes","areaId":"technical","periodStart":"2026-12-25","periodEndExclusive":"2026-12-26","actual":60,"target":180,"unit":"minutes","numerator":60,"denominator":180,"coverage":1,"status":"observed","targetVersion":"target-2","formulaVersion":"v1","asOfUtc":"2026-12-25T14:05:00Z","drillDownFilters":{"area":"technical","date":"2026-12-25"}}
```
Coverage here means observed data as defined by metric, not that full day is over. For missing metric use null, coverage zero/unknown according to documented policy, status missing, never substitute 0. For an in-progress day status/period partial may be separate field.

## Frontend integration checklist
Every button maps to command, every chart to metric definition + drill-down, every form to DTO validation, every route to allowed auth policy, every result to state refresh. Shared key builders and versioned invalidation; global auth state only, feature-local data state. For actual repository inspect network requests and DB in development using safe fixtures. Never add mock data fallback in production. No new auth/token scheme, new API client, store or folder architecture without existing code review.
