# 20 — Settings, privacy and platform administration

Requirement anchor: FR-20 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Manage system operations and user privacy while maintaining strict separation from private user content.

## Data ownership
AdminAudit, FeatureFlag, SystemConfig, OperationalMetric, Export/DeletionRequest; Identity owns accounts/session status, AIAgent owns usage records.

## Domain rules
Admin authorization server-side; least privilege; no unrestricted financial, health, journal, conversation or attachment access. Audit every material action, redact secrets.

## Integration
Admin account status affects Identity authorization; feature flags affect navigation/capability not data access; privacy export/revocation across all modules.

## Page specifications

### FDS-20.01 — Settings home and privacy controls

**Suggested route:** `/settings` (adapt to existing route if equivalent).

**Layout and widgets:** Grouped cards Account/Security/Profile/Availability/Life areas/AI/Notifications/Theme/Privacy/Export; show consent statuses and data access options.

**On load / read contract:** GET settings capabilities, profile preferences, consent flags, export status; role-based available routes.

**User actions → command and result:**
- Open existing feature settings (do not duplicate forms).
- Change privacy {scope,allowed,version} → effective policy, cleanup where required.
- Request export/deletion → Identity workflow.

**Validation and side effects:** Hide unavailable capabilities with truthful status; settings changes do not alter historical data except privacy deletion.

**Page states:** Unsupported feature, save error, pending export; no admin UI for regular user.

**Acceptance test:** Toggle AI retrieval for finance off; agent cannot access finance tools/context under denied scope.



### FDS-20.02 — Admin overview

**Suggested route:** `/admin` (adapt to existing route if equivalent).

**Layout and widgets:** Operational dashboard users active/suspended counts, API/DB/Redis/job health, error trends, AI usage aggregate; no personal content.

**On load / read contract:** GET admin overview with aggregate counts, readiness status, job lag, error/latency metrics by time range, provider health.

**User actions → command and result:**
- Filter date range, open operational drilldowns, refresh health; no direct mutation from metric cards.

**Validation and side effects:** Require admin policy; aggregate/minimal identifiers, no logging secrets. Do not display raw SQL/log payloads with PII.

**Page states:** No metrics configured shows unavailable; cache/down degraded; forbidden route.

**Acceptance test:** Regular user denied endpoint even direct URL; admin sees status and aggregate counts only.



### FDS-20.03 — Admin users and account actions

**Suggested route:** `/admin/users` (adapt to existing route if equivalent).

**Layout and widgets:** Paginated users table minimal fields (id, display/email masked if not necessary, status, created,lastAuth), search/status filter; detail, suspend/reactivate with reason.

**On load / read contract:** GET admin/users(cursor,status,query) → safe identity metadata only, no journal/tasks/financial data.

**User actions → command and result:**
- SuspendUser {id,reason,version} → revoke sessions and audit.
- ReactivateUser {id,reason,version} → status.
- View security/operational account audit limited policy.

**Validation and side effects:** Avoid self-lockout/last admin removal; step-up and confirmation; no impersonation default. No permanent deletion except documented privacy workflow.

**Page states:** Forbidden, user not found, stale status, action outcome.

**Acceptance test:** Suspend user, subsequent protected requests fail; admin cannot read their journal via UI/API.



### FDS-20.04 — Admin feature flags and AI operations

**Suggested route:** `/admin/configuration` (adapt to existing route if equivalent).

**Layout and widgets:** Feature flag list (name, scope,state,version), provider health/model capabilities, quotas, environment configuration indicators (masked); audit history.

**On load / read contract:** GET feature flags, AI registry status, rate/usage aggregate and versions; secrets never returned.

**User actions → command and result:**
- UpdateFlag {id,enabled,scope,reason,version} → config + audit.
- Update allowed operational cap/model registry fields via validated command.
- Test provider health → safe status.

**Validation and side effects:** No secret editing in ordinary UI, use authorized deployment secret store; disable feature blocks use server side; no silent insecure fallback.

**Page states:** Invalid config, rollback/version conflict, provider unavailable.

**Acceptance test:** Disable AI feature, manual productivity works, agent endpoint denied according to flag.



### FDS-20.05 — Jobs, system health and audit

**Suggested route:** `/admin/operations` (adapt to existing route if equivalent).

**Layout and widgets:** Readiness checks, durable job table status/attempt/safe error code, outbox lag, audit filters actor/action/date; retry allowed failed jobs.

**On load / read contract:** GET safe health, backgroundJobs(cursor,state), audit logs with redacted details, projection checkpoint.

**User actions → command and result:**
- RetryAllowedJob {jobId,reason} → request existing idempotent workflow.
- View run details; export redacted audit.
- Request authorized maintenance/rebuild if supported with confirmation.

**Validation and side effects:** No unrestricted shell/SQL, no raw payloads or secrets. Retry only safe job types; authorization and audit enforced.

**Page states:** Unavailable monitoring, no failed jobs, retry pending, denied action.

**Acceptance test:** Retry failed projection job once; no duplicate activity/XP; audit contains actor/reason/status.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
