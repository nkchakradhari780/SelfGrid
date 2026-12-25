# API contract baseline
Base /api/v1; JSON camelCase, ISO dates, cursor or bounded page pagination, RFC 9457 errors, correlation ID, If-Match/version for concurrent updates, Idempotency-Key for critical writes. Owner from principal, not request body.

| Resource | Operations |
|---|---|
| auth | POST register/login/refresh/logout/reset; GET sessions; DELETE session |
| users/me | GET/PATCH |
| goals, missions, plans, tasks, habits | GET/POST; GET/PATCH/DELETE by id |
| tasks/{id}/complete | POST |
| habits/{id}/logs | GET/POST |
| learning/skills, learning/sessions, projects | GET/POST/PATCH |
| finance/accounts, transactions, budgets, transfers | GET/POST/PATCH as appropriate |
| health/workouts, sleep, meals | GET/POST |
| focus/sessions, knowledge/notes, books, journal | GET/POST/PATCH |
| analytics/dashboard, analytics/reports, gamification/experience | GET |
| calendar/events, notifications | GET/POST/PATCH |
| ai/conversations | GET/POST |
| ai/conversations/{id}/messages | GET/POST (stream) |
| ai/actions/{id}/approve or reject | POST |

Example create task: title, description, goalId?, dueDate?, estimatedMinutes?, priority; response id,status,version. 201 with Location; 400 invalid; 401 unauthenticated; 403 forbidden; 404 inaccessible resource; 409 conflict; 429 limit. Full OpenAPI schemas to be generated and reviewed per implemented slice; this is not a complete machine-readable contract.

## Integrated API additions
See 21-integrated-development/15-api-and-ui-extension.md for activity, period analytics, reviews, targets and improvement action contracts.


Project endpoint extensions: see 22-personal-projects/05-technical-contracts-and-acceptance.md.


## V4 contribution graph update

Add GET /api/v1/analytics/contributions and GET /api/v1/analytics/contributions/{date}/activities; contract in 23-contribution-graphs/02-data-and-api.md.
