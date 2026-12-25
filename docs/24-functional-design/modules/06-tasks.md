# 06 — Task management

Requirement anchor: FR-06 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
A single actionable task system across goals, project work, learning and everyday activities.

## Data ownership
Task, TaskDependency, TaskChecklistItem, TaskOccurrence, TaskActivity, AttachmentRef; Planning owns schedule blocks, Focus owns sessions.

## Domain rules
State machine New/NotStarted → Scheduled/InProgress/Blocked/Deferred → Completed or Skipped/Cancelled, with explicit reopen/correction. Recurrence creates unique occurrences. Parent/subtask/checklist evidence rules; no duplicate XP.

## Integration
Every feature links canonical task; completing publishes source event, refreshes Today, goals/projects, analytics and XP; task link does not duplicate duration.

## Page specifications

### FDS-06.01 — Task inbox and Today list

**Suggested route:** `/tasks` (adapt to existing route if equivalent).

**Layout and widgets:** Search, list/board/calendar switch, filters due/area/goal/project/status/priority, group Today/Upcoming/Overdue/No date; quick add, checkbox, bulk selection.

**On load / read contract:** GET tasks(cursor,filters,sort) → id,title,status,priority,dueDate,scheduledAt,estimatedMinutes,goal/project refs,subtask progress,version.

**User actions → command and result:**
- QuickAdd {title,areaId?,dueDate?} → new task.
- Complete {id,version,idempotencyKey} → task status, activity/XP receipt or pending.
- Bulk move/archive with preview results.
- Select row → detail drawer.

**Validation and side effects:** Overdue = active and due passed in local zone; completion validates mandatory checklist and unresolved dependencies; explicit blocked override if allowed.

**Page states:** Empty today vs no tasks; optimistic checkbox rollback on failure; pending XP; bulk partial errors per row.

**Acceptance test:** Create via inbox, complete via Today, list and board match, duplicate click awards once.



### FDS-06.02 — Task editor and detail

**Suggested route:** `/tasks/:taskId` (adapt to existing route if equivalent).

**Layout and widgets:** Drawer or full page title/status/priority, description, links, due and scheduled times, estimate, checklist/subtasks, dependencies, recurrence, attachments, history and timer button.

**On load / read contract:** GET task detail, version, dependency status, checklist/subtasks, source logs and eligible links.

**User actions → command and result:**
- SaveTask {changedFields,version} → updated task.
- Add/ToggleChecklist {taskId,itemId,text,isDone} → progress.
- AddSubtask {title,parentId} or dependency {dependsOnId}.
- StartFocus {taskId} → timer.
- Complete/reopen/skip/defer {reason,version} → state transition and event.

**Validation and side effects:** No self/cyclic dependencies; completed history preserved, reopening creates XP reversal if completion invalidated; task cancellation not physical deletion; attachments authorized.

**Page states:** Concurrent edit, validation errors, dependency blocked, deleted linked item unavailable.

**Acceptance test:** Block on dependency, finish dependency, complete; reopen reverses credit; checklist and history reflect.



### FDS-06.03 — Task board

**Suggested route:** `/tasks/board` (adapt to existing route if equivalent).

**Layout and widgets:** Kanban columns by status, compact cards with deadline/priority/area, drag/drop, filters, accessible move menu.

**On load / read contract:** GET tasks grouped by status with cursor per column and counts.

**User actions → command and result:**
- MoveCard {id,targetStatus,position,version} → validate transition.
- Move to Completed invokes CompleteTask, not simple field update.
- Create in column opens task form.

**Validation and side effects:** Drag/drop uses same backend transitions and version checks; no bypass XP or checklist requirements. Do not load infinite list.

**Page states:** Empty column; invalid move reverts; refresh on change from other view.

**Acceptance test:** Drag blocked task to complete rejected; keyboard menu performs valid move.



### FDS-06.04 — Recurring tasks and templates

**Suggested route:** `/tasks/recurring` (adapt to existing route if equivalent).

**Layout and widgets:** Template list; rule editor frequency/days/end/timezone, next occurrences preview, active/pause status.

**On load / read contract:** GET recurrence templates and next generated occurrences; rule history.

**User actions → command and result:**
- CreateRecurrence {template,rule,timezone,start,end?} → preview then save.
- Edit future series or single occurrence → choose scope.
- Pause/resume → future generation adjusted.

**Validation and side effects:** Unique template+occurrence local key; background retries idempotent; do not generate ancient unlimited backlog; edits preserve completed past occurrences.

**Page states:** Invalid rule; no future dates; pending job status.

**Acceptance test:** Weekly Mon/Wed template generates intended dates once; edit only future retains old completions.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
