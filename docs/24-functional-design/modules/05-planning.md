# 05 — Hierarchical planning and missions

Requirement anchor: FR-05 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Turn life vision and goals into feasible yearly/monthly/weekly/daily commitments with schedule and explicit capacity.

## Data ownership
Mission, MissionPhase, Plan, PlanVersion, PlanObjective, ScheduleBlock, ObjectiveLink, TargetVersion reference; actual logs owned by activity modules.

## Domain rules
A plan is an intent, not actual activity. Preserve completed past plan; new versions apply prospectively and show diff. Validate time overlaps with fixed commitments and dependencies.

## Integration
Goals→objectives→tasks/habits/sessions→Calendar/Today; AI proposes through same planning service; analysis reads actuals and plan versions.

## Page specifications

### FDS-05.01 — Planning hub

**Suggested route:** `/planner` (adapt to existing route if equivalent).

**Layout and widgets:** Horizon tabs Year/Quarter/Month/Week/Day; date navigator and tree of linked objectives; capacity and progress summary, Create/AI plan; list draft/active/archived.

**On load / read contract:** GET plans(horizon,periodDate,status) → id, title, date range, version,status,objectiveCount,plannedMinutes,actualMinutes,conflicts.

**User actions → command and result:**
- Select horizon/date updates scoped data.
- Create plan {horizon,start,end,title} → draft editor.
- Duplicate previous plan → draft with new dates, no copied completions.
- Generate with AI → review proposal.

**Validation and side effects:** Date ranges local, no overlapping active equivalent plan per declared scope unless intentionally supported; validate hierarchy links.

**Page states:** No plan: create/manual or AI; pending draft; conflict count preview.

**Acceptance test:** Switch week to month, view correct objective aggregation and no duplicate tasks.



### FDS-05.02 — Plan editor and objective detail

**Suggested route:** `/planner/:planId` (adapt to existing route if equivalent).

**Layout and widgets:** Top breadcrumbs and version label; left objectives hierarchy, middle prioritized backlog and task editor, right capacity and conflict list. Period-specific target fields.

**On load / read contract:** GET plan version, objectives with parent/goal links, linked tasks/habits, capacity, fixed blocks, conflicts.

**User actions → command and result:**
- AddObjective {title,targetMetric,targetValue,dueDate,parentId,goalId} → draft objective.
- Link/create task {taskId or typed draft} → draft mapping; avoid task creation until publish if draft-only.
- Move priority/order and time estimate → revalidate.
- Publish {planVersion,expectedVersion} → activate validated version, persist approved tasks/schedules atomically or tracked saga.

**Validation and side effects:** Dates within horizon, dependency ordering, capacity warnings; publish cannot silently change completed activities; distinguish draft from active.

**Page states:** Unsaved changes, conflict diff, capacity exceeded, stale edit merge/reload.

**Acceptance test:** Create monthly milestone→weekly objective→daily task; publish and see single task on Today.



### FDS-05.03 — Daily planner / Today plan

**Suggested route:** `/planner/daily` (adapt to existing route if equivalent).

**Layout and widgets:** Date header, time-block timeline with fixed commitments shaded, top priorities, unscheduled tasks drawer, planned vs actual, quick log; evening review CTA.

**On load / read contract:** GET day plan(date) → zone, blocks {id,start,end,kind,sourceRef,status}, tasks, habits, actual sessions, capacity and overlaps.

**User actions → command and result:**
- Drag block or edit time {blockId,start,end,version} → conflict preview/save.
- Schedule existing task {taskId,start,end} → block linked to task.
- Mark done → owning task/habit action; Log actual → source form/focus.
- Reschedule unfinished → explicit proposal to future day.

**Validation and side effects:** Protect fixed/sleep blocks; time spent from actual logs, never planned duration; past dates allow corrections not silent replan.

**Page states:** No plan day, conflict, overbooking, projection lag; show unscheduled separately.

**Acceptance test:** Schedule and complete task, calendar updates; actual duration only after logged work.



### FDS-05.04 — Mission list and mission builder

**Suggested route:** `/missions` (adapt to existing route if equivalent).

**Layout and widgets:** Active mission card with progress/phase, upcoming/past list; create wizard duration,start,areas,goals,phases,weekly expectations. Mission 90 template optional.

**On load / read contract:** GET missions / templates and available goals, date intervals and linked plans.

**User actions → command and result:**
- CreateMission {name,startDate,durationDays,phaseDefinitions,goalIds,targetVersions} → draft mission.
- Activate {id,version} → schedule proposal.
- Pause/resume/archive with confirmation → version/status history.

**Validation and side effects:** Duration positive; phases cover selected mission interval without overlaps; pause behavior explicitly chosen (date duration vs extend); never hardcode current day.

**Page states:** No missions template; conflict with active mission capacity; paused historical view.

**Acceptance test:** Create custom 90-day mission with 3 phases and link goals; day and phase computed from selected local date.



### FDS-05.05 — Mission detail and review

**Suggested route:** `/missions/:missionId` (adapt to existing route if equivalent).

**Layout and widgets:** Mission header date/day/phase, phase roadmap, goal cards, target attainment, contribution graph scoped to mission, daily/weekly commitments and review history.

**On load / read contract:** GET mission detail, phase dates, objectives, linked task/goal IDs, activity/metrics by period, reviews.

**User actions → command and result:**
- Switch phase/day filter.
- Adjust future phase targets → proposal with diff.
- Finalize mission review {reflection,metricsVersion} → snapshot; create improvement action.
- Open linked tasks and logs.

**Validation and side effects:** Elapsed day distinct from performance progress; completed activities retained after pause; review compares actual goal results, not date elapsed.

**Page states:** Not started/future, paused, ended, missing data; no fake progress.

**Acceptance test:** Advance selected date across phase boundary, verify graph only mission-linked activity and exact daily rollup.



### FDS-05.06 — Version comparison / replan

**Suggested route:** `/planner/:planId/versions` (adapt to existing route if equivalent).

**Layout and widgets:** Two-column before/after timeline or diff by date, added/moved/removed tasks, expected capacity impact, conflicts, approve/reject; list previous versions.

**On load / read contract:** GET versions and proposal diff with base version, links, risk, expiry and impact on active tasks.

**User actions → command and result:**
- RequestReplan {planId,reason,scope,preferences,baseVersion} → draft diff.
- Approve approved proposal or Publish version → new active version.
- Reject → no changes.

**Validation and side effects:** No overwrite of past actual logs; revalidate current plan before commit; changed task definitions create history. Do not silently erase unscheduled tasks.

**Page states:** Stale proposal, conflict, no changes, AI outage manual edit.

**Acceptance test:** Two competing changes: first succeeds, second revalidation fails; history still shows previous schedule.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
