# Unified activity log and cross-module integration
Requirement INT-11. Every feature owns its authoritative records. The activity timeline is a rebuildable read model, not a second editable source of truth.

## Record contract
ActivityProjection: id, owner_id, source_module, source_type, source_id, occurrence_id (if applicable), source_version, activity_kind, title, occurred_at_utc, local_date, timezone_at_occurrence, duration_seconds (nullable), status, visibility, created_at, updated_at. Unique (owner_id, source_module, source_type, source_id, occurrence_id) with null-safe uniqueness. ActivityLink: activity_id, target_type, target_id; validate ownership. Store private content only in its source module; timeline uses safe labels and authorization.

## Flow
```mermaid
flowchart LR
 A[Feature UI or AI tool] --> B[Authorized application command]
 B --> C[Source record and outbox in transaction]
 C --> D[Idempotent projection consumer]
 D --> E[Unified timeline]
 D --> F[Period metrics]
 D --> G[XP ledger if eligible]
 D --> H[Cache invalidation and SignalR]
```
Consumers deduplicate by event ID and ignore stale source versions. Edits, reversals and deletion emit events; recompute affected periods and invalidate cache. Use durable checkpoints, retry and dead-letter review; expose last refresh time and pending state. Never claim immediate consistency across asynchronous projections. Reconciliation compares projections to source records.

## Views
Today timeline ordered by actual occurrence; filter by life area, feature, goal, status, source and date. Separate planned items from actual activity. Feature history uses the same source links. All-activity view supports cursor pagination and export. Detail opens source record. Private entries can be hidden entirely from unified views. Financial transactions show only user-authorized summaries. Search is owner scoped.

## Deduplication
A Playwright session linked to a task, learning goal and mission appears once in overall time totals. Task completion and session may appear as distinct events but only the session contributes duration. Overlapping intervals are unioned for total time; per-area attribution uses a primary area or explicit split. XP rules identify a canonical reward source and use unique reward keys; corrections use reversal entries. Financial transfers are not expenses.

## Acceptance
Log a 60-minute session linked to task and mission, complete task, retry both commands, verify one hour of overall time and configured nonduplicated XP. Edit duration to 45 minutes; both feature and overall reports converge. Delete or restrict source; projection follows privacy and retention rules. Rebuild projection and compare results.


## V4 contribution graph update

Contribution graph consumes canonical activity records; see ../23-contribution-graphs/.
