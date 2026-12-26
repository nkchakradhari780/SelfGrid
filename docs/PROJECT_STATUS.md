# Status
All 8 backend phases (all 20 modules FR-01–FR-20, INT-01–15, PP-01–08, CG-01–10, and `/health` + `/ready` endpoints) are implemented in `Backend/` and verified with `dotnet build Backend/Backend.csproj --no-restore` (0 warnings, 0 errors). EF Core migrations `Phase1And2` through `Phase8Administration` have been applied to PostgreSQL. Integration tests and Angular frontend implementation are next.

## Original baseline
Pre-development baseline drafted. All 20 modules planned; no implementation or runtime tests. Detailed ERD/DDL, full OpenAPI, wireframes, provider selection and hosting budget remain open. Next: foundation slice and finalize its contracts before coding.
Decisions requiring later input: production hosting budget, email/AI credentials, retention policy and branding. No blocker to local development.

## Version 2
Expanded integrated life-area tracking, unified activity projection, period reviews, improvement actions, metrics, API/UI baseline and Mission 90 acceptance scenario. All INT requirements planned; no code or runtime tests. Full DDL/OpenAPI/wireframes remain pending.


Version 3 project specifications added; all PP requirements planned, no implementation or application tests performed.


## V4 contribution graph update

V4: contribution graph specifications drafted; implementation and testing pending.

## Implementation Updates (2026-12-25)
- **Frontend & Module Parity (Phases A–D)**: Built Angular SPA workspaces across all 20 modules, calendar Month view, Tasks/Goals hierarchy, GitHub-style Contribution Heatmap (`AvailableYears` from account creation year, top month headers, hover breakdown tooltips, and `count`/`duration`/`focus_minutes`/`audits`/`screen_limit`/`xp` metrics).
- **Time Management Extension (`TM-01`–`TM-18`, Phases 1–4)**:
  - Migration `20261225152222_TimeManagementPhase1` applied to PostgreSQL (`focus_segments`, `time_categories`, `time_budget_versions`, `time_logs`, `distraction_logs`, `screen_time_logs`, extended `focus_sessions`).
  - Backend APIs under `/api/v1/focus/sessions/*` and `/api/v1/time/*` (24-hour interval-union overview, day audit with unknown gaps & overlap detection, period analytics, categories, versioned budgets & capacity, manual `Interval`/`DurationOnly` logs, distractions & screen time).
  - Angular workspace at `/time-management` (`Overview`, `Day Audit`, `Time Budgets`, `Priorities`, `Logs`, `Distractions`, `Analytics`, `Categories`, integrated `Focus Timer`).
  - AI Time Assistant context retrieval (`AiTimeContext`) and approval-gated proposals (`LogActualTime`, `ProposeTimeBudget`, `ProposeTimeSavingExperiment`, `ScheduleBlock`).
  - Verified: `dotnet build Backend/Backend.csproj --no-restore --configuration Release` (0 warnings, 0 errors), live PostgreSQL API smoke verification (`PASS: cats=14 accounted=30m untimed=15m invariant=1440/1440 gaps=2 aiProposal=executed`), `npm run build` (0 errors), and `npx ng test --watch=false` (5 test files, 6 passed tests).

## Scheduling & Impact Updates (2026-12-26)
- **Scheduling Phase 1 (`SCH-01`–`SCH-18` Backend Core)**:
  - Extended `planning.plans` (`Status`, `PredecessorPlanId`, `PublishedAtUtc`) and `planning.schedule_blocks` (`LogicalBlockId`, `IsDraft`, `BlockKind`, `Status`, `StatusReason`, `PlannedDurationMinutes`, `TimezoneId`, entity/goal links, `OriginTemplateRuleId`, `OccurrenceKey`, `RescheduledFromBlockId`) and added `schedule_templates`, `template_rules`, `schedule_overrides`, `block_actual_links`, and `daily_priority_links`.
  - Applied migration `20261226084616_SchedulingPhase1` cleanly to PostgreSQL with legacy row backfill.
  - Updated existing `CalendarService`, `AnalyticsService`, `TimeAnalyticsService`, and `PlanningService` queries to exclude draft, `Cancelled`, and `Rescheduled` blocks.
  - Implemented `ISchedulingService`, `SchedulingService`, and `/api/v1/schedule/*` endpoints (weekly/daily views, templates & rules, overrides, draft materialization/editing/splitting, preview/diff/publish with hard conflict & version guards, outcomes, actual-time linking, daily priorities, and carryover replanning).
  - Verified: `dotnet build Backend/Backend.csproj --no-restore --configuration Release` (0 warnings, 0 errors) and live PostgreSQL API smoke run (`SCHEDULING_PHASE1_PASS templates=1 split=2 weekPlanned=240 mondayPub=2 moved=1`).
- **Avoidance, Disruption & Signed Impact XP Phase 2 (`AIP-01`–`AIP-22` Backend Core)**:
  - Created `discipline` module (`avoidance_rules`, `avoidance_occurrences`, `disruption_incidents`, `impact_links`, `breach_assessments`) with protected health/sleep/diet penalty guards, untimed-vs-interval window verification, canonical evidence grouping, and interval-union impact analytics.
  - Extended `gamification` (`xp_entries` typed ledger + `AttributedLocalDate`, `xp_impact_policy_versions`, `daily_impact_reconciliations`) with opt-in versioned policy caps (`max 40 XP/day`, `30%` same-day positive cap, `20 XP/group` default) and deterministic append-only daily reconciliation (`Earned`, `EarnedReversal`, `ImpactDeduction`, `ImpactAdjustment`).
  - Added `impact` and `net_xp` metrics to `/api/v1/analytics/contributions` while preserving positive activity graphs.
  - Applied migration `20261226093856_AvoidanceImpactPhase2` to PostgreSQL with legacy `xp_entries` backfill.
  - Verified: `dotnet build Backend/Backend.csproj --no-restore --configuration Release` (0 warnings, 0 errors) and live PostgreSQL E2E verification (`AIP_PHASE2_PASS gross=75 applied=5 net=70 unionMins=30 ledgerCount=9 graphs=impact+net_xp`).
- **Frontend Scheduling & Avoidance/Impact Workspaces (Phase 3)**:
  - Implemented `SchedulingService` and full Planner workspace (`/planning` weekly schedule grid with draft materialization, diff/conflict preview, publish, outcome tracking, carryover move, unscheduled task slotting; `/planning/day/:date` daily capacity & top priorities; `/planning/templates` recurring schedule templates & weekday rules).
  - Implemented `DisciplineService` and `/discipline/*` suite (`/discipline/today` TO DO vs TO AVOID dual checklist + Gross/Applied/Net XP banner; `/discipline/avoid-list` observe-only-default rule library & health-scope guard; `/discipline/incidents` disruption reporting, evaluate preview & explicit Breach Confirm/Dismiss/Void; `/discipline/impact-analytics` coverage & union-deduped impact minutes; `/discipline/xp-impact` prospective policy & filterable signed XP ledger).
  - Added `net_xp` and `impact` (amber palette) modes to `ContributionHeatmapComponent` and wired navigation links across `AppShellComponent` and `DashboardPage`.
  - Verified: `npm run build` (0 errors) and `npx ng test --watch=false` (5 test files, 6 passed tests).
- **AI Scheduling & Avoidance Proposals + Quiet-Hours Reminders (Phase 4)**:
  - Extended `AiAgentService` & `IAiProvider` with owner-scoped `AiScheduleImpactContext`, prompt-injection/autonomous-XP-debit refusal guardrails, and approval-gated `ProposeScheduleDraft`, `ProposeReplan`, `ProposeAvoidanceRule` (observe-only default), and `ProposeIncidentDraft` (distinguishing neutral unavoidable disruptions from uncertain events).
  - Extended `NotificationService` & `NotificationsController` (`POST /api/v1/notifications/check-reminders`) + Frontend `NotificationsPage` (`Check Reminders` control) with idempotent schedule, avoidance check-in, and weekly review reminders respecting user timezone and overnight quiet hours.
  - Verified: `dotnet build Backend/Backend.csproj --no-restore --configuration Release` (0 warnings, 0 errors), live PostgreSQL AI & notification verification (`PHASE4_PASS rules=1 incidents=2 reminders=2 deduped=0`), and `npm run build` (0 errors).
- **Integrated Acceptance, Security/Isolation & Final Regression (Phase 5)**:
  - Added Frontend unit specs ([planning.page.spec.ts](file:///d:/Projects/SelfGrid/Frontend/src/app/features/planning/pages/planning.page.spec.ts), [discipline-today.page.spec.ts](file:///d:/Projects/SelfGrid/Frontend/src/app/features/discipline/pages/discipline-today.page.spec.ts)).
  - Verified full combined workflow + cross-user tenant isolation live against PostgreSQL (`PHASE5_E2E_PASS gross=150 applied=40 net=110 isolated404s=3`: scheduling template/draft/publish, 150 XP earned with 40 XP cap, single-charge-group incident + neutral external incident + second breach reaching 110 net XP, plus cross-user 404 isolation checks).
  - Final full regression verified after last edit: `dotnet build Backend/Backend.csproj --no-restore --configuration Release` (0 warnings, 0 errors), `npm run build` (0 errors), and `npx ng test --watch=false` (7 test files, 8 passed tests).






