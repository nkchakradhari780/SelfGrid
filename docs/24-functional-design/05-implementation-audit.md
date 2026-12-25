# Apply to the existing application (do not rebuild)

## First perform repository audit
- Read existing AGENTS.md, architecture docs, V4 plus this directory. Find approved application brand and root(s). Inspect Angular routes, feature modules/components, shared UI, clients/interceptors, backend controllers/endpoints, DTOs, services, EF mappings and migrations; inspect tests and actual environment config without exposing secrets.
- Compare inventory CSV to existing UI. Add columns existing route/component, endpoint/handler, source entity, gap, status, evidence, owner. A tab/drawer equivalent counts. No new empty route just to match inventory.
- Run baseline builds/tests (using the repository's scripts) and document current errors; use safe dev user/fixtures. Never modify production data or hard-delete old project files to pass tests.
- Preserve existing business logic unless demonstrably incorrect. Reuse design tokens, components, typed API client, and architecture. Propose migrations only for demonstrated data gaps; additive migrations and rollback planning.

## Work order (recommended)
1. Shared UX and data interaction contract: sidebar, date selector, quick log, loading/error/empty states, source links.
2. Core data integrity: Identity/Profile, Goal/Planner/Tasks/Habits + Today. Fix real command/DTO mismatches and ownership.
3. Daily logging vertical slices: Learning, Projects, Communication, Focus, Health, Finance, Reading and Journal. Every log updates authoritative source and shared activity/metrics.
4. AI tool registry and approval diff: make agent use actual services and data, not simulated UI.
5. Analytics, contribution graphs, XP, period reviews and improvement actions. Reconcile with source fixtures; remove fabricated values.
6. Calendar, notifications, privacy/admin; system hardening and end-to-end regression.

## Per-page acceptance checklist
- Page reachable through intended navigation; header/actions clear and relevant.
- Backend read verified with real persisted development data. Filter, pagination, dates, timezone and empty state tested.
- Each visible action has an implementation, validation, owner policy and genuine success/error path; keyboard/touch usability.
- Mutations survive refresh, persist audited source, version/retry semantics appropriate; dependent views update without duplicate logs.
- Target/actual, progress and counts match documented formula and UI units. Missing/unobserved and actual zero distinct.
- If action touches a sensitive domain/AI, enforce backend permission and exact approval; no cross-user access.
- Responsive desktop/mobile-browser; screen-reader labels, contrast and status text, no clipped content. 
- Relevant unit/API/integration/Playwright tests run; record command, date, result, failures and screenshots where useful. Mark verified only after observed results.

## High-priority E2E suites
| Suite | Given/when/then |
|---|---|
| AUTH | Verified login, refresh and revoke session; unauthenticated/cross-user requests denied |
| PLAN | Onboarding capacity → AI plan diff → approve → Today and calendar same blocks; stale approval rejected |
| TRACK | Log project+Flutter actual, habit reading, expense, fitness, speaking; each source persists; unified history/weekly/monthly exact, no duplicate time |
| CONSISTENCY | Complete/miss/rest/unlogged cases; streak/adherence/coverage correct |
| XP | Completion retry and reopen reversal; XP ledger exact |
| GRAPH | Overall and per skill/area heatmap with day drilldown; edit date moves count, leap day, future/missing state |
| FINANCE | Income/expense/transfer/budget; decimal exact; project expense not double counted |
| REVIEWS | Finalize week, later correct source, original snapshot unchanged; action linked once |
| AI | Mock provider emits invalid tool/unauthorized ID/injection; server blocks; legitimate approved proposal executes once |
| FAILURE | Redis unavailable, AI unavailable, outbox delay, browser refresh; manual core still works, auth secure |
| ADMIN | Admin cannot read private record body; action audit and session revocation |
| UI | Desktop and narrow browser navigation, forms, keyboard contribution drilldown, no dead button/placeholder metric |

## Status discipline
Use Not assessed / Missing / In progress / Implemented / Verified / Blocked / Deferred. User says all 20 modules/pages are implemented; this package does not infer how they currently work. The initial CSV status is Not assessed. Report actual gaps and tests, not counts of generated pages. If backend SDK/provider credentials unavailable, state exact blocker and continue with testable slices. Do not push or deploy without authorization.

## Suggested handoff to coding agent
Inspect the existing repository; read docs/24-functional-design/00-START-HERE.md and all relevant module/page specs. Map each FDS page ID to existing components and APIs, report current gaps with evidence, then fix the existing implementation one end-to-end flow at a time. Preserve existing working code and brand. Follow V4 and FDS data/permission rules, use actual backend records, no placeholder values, no redundant screens. Update audit inventory and tests after each slice. Ask only for a material product conflict or required credentials. No desktop/mobile/wallpaper scope.
