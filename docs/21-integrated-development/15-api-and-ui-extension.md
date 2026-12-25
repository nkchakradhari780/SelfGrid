# Integrated tracking API and UI contracts (design baseline)
Requirement INT-15. All endpoints authenticated, owner derived from principal, ISO local dates, IANA timezone, versioned REST, Problem Details errors.

| Method and path under /api/v1 | Purpose |
|---|---|
| GET /activities | cursor, limit, from, to, area, source, status; unified timeline |
| GET /analytics/periods | period, anchorDate, timezone; unified and area metrics |
| GET /analytics/areas/{id} | period-specific drill-down |
| GET /analytics/consistency | adherence, streak, recovery, coverage |
| GET /reviews | period and status filters |
| POST /reviews | create draft for period |
| PATCH /reviews/{id} | version-checked reflection edits |
| POST /reviews/{id}/finalize | freeze snapshot idempotently |
| POST /reviews/{id}/revise | create corrected version |
| POST /improvement-actions | create from review |
| PATCH /improvement-actions/{id} | update status/outcome |
| GET /targets | effective-dated target history |
| POST /targets | create prospective target version |

Metric response: metricId, areaId, periodStart, periodEndExclusive, numerator, denominator, actual, target, unit, coverage, status, formulaVersion, targetVersion, asOfUtc, drillDownFilters. Nullable values for unavailable data. Activity response includes safe title, source reference, local date, duration, links, version; no private body by default. Mutations accept idempotency key and expected version as appropriate; 409 for conflict, 422 for invalid domain transition.

UI: Today (schedule, quick log, timeline, evening review); each area (overview, plan, log, history, analytics); overall progress (period selector, area cards, comparison, drill-down); review center (draft/final/revised, improvement backlog); AI assistant (contextual recommendations and approval preview). Mobile browser responsive; no native app. Quick log routes to owning feature command. Loading/empty/error/stale states, keyboard navigation, accessible charts with table alternatives. Full OpenAPI and wireframes remain implementation prerequisites.
