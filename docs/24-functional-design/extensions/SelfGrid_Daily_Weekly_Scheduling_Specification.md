# SelfGrid — Daily and Weekly Scheduling
## Detailed functional design and engineering specification

**Revision:** 1.0  
**Requirement IDs:** SCH-01–SCH-18  
**Suggested file location:** `docs/24-functional-design/extensions/daily-weekly-scheduling.md`  
**Scope:** Existing Angular web app, ASP.NET Core .NET 10, PostgreSQL, Redis, modular monolith. Desktop, mobile apps and wallpaper remain deferred.

## 1. Product objective and compatibility

SelfGrid already has plans, goals, missions, tasks, habits, calendar, focus sessions and time management. A plan defines **what** the user wants to achieve; a schedule defines **when** the user intends to carry it out. The new scheduling workspace turns weekly objectives into daily commitments, reserves realistic time and makes execution simple.

The user must be able to prepare a whole week, define a reusable weekly routine, plan a particular day in detail, adjust today's schedule when circumstances change, record actual outcomes and review what worked. All modules must see the same schedule.

This is an additive extension to V4 FR-02/04/05/06/07/13/17/18/19, INT-05/11/12/13, PP-03/04, FDS-05/13/17/18/19 and TM-01–18 from the prior Time Management specification. Do not introduce a second calendar or independent task/actual-time database. Planning owns planned blocks, calendar merges them, Focus/TimeTracking and domain modules own actual logs, Tasks/Habits own outcomes, and Profiles owns availability.

The companion Avoidance and Impact specification adds non-punitive disruption reporting and optional, bounded XP deductions. Scheduling consumes its impact links; it does not itself create deduction ledger entries.

## 2. Functional requirements

| ID | Requirement | Acceptance intent |
|---|---|---|
| SCH-01 | Weekly schedule workspace | View seven local days, all planned blocks, weekly goals, budgets and capacity |
| SCH-02 | Daily schedule workspace | Ordered timeline, priorities, unscheduled tasks, actual overlay and check-in |
| SCH-03 | Weekly templates | Reusable routines with selected weekdays, windows, recurrence and version history |
| SCH-04 | Availability | Fixed work, commute, rest, chores and exceptions constrain scheduling |
| SCH-05 | Time budgets | Allocate weekly objectives over realistic daily capacity |
| SCH-06 | Schedule editor | Create/edit/move/resize/split blocks, drag/drop and accessible alternatives |
| SCH-07 | Task/habit/goal linking | Schedule canonical existing records, no duplicate tasks or occurrences |
| SCH-08 | Recurrence and overrides | Single occurrence, future series or weekly template change |
| SCH-09 | Conflict detection | Hard conflicts prevent activation; soft warnings explain choices |
| SCH-10 | AI-generated schedules | Capacity-validated draft, review, approve and persist |
| SCH-11 | Draft/publish/versioning | Before/after diff, concurrency, preserved original commitment history |
| SCH-12 | Daily execution | Start focus, complete tasks, log actual, partial/missed/excused with evidence |
| SCH-13 | Disruption and replan | Record cause/impact, choose rescheduling or scope change, protect history |
| SCH-14 | Carryover | Explicit preview of incomplete work, remaining effort and next capacity |
| SCH-15 | Reminders | Local-time activity and weekly planning reminders, quiet hours |
| SCH-16 | Reviews and metrics | Plan attainment, punctuality, completion, coverage and period trends |
| SCH-17 | Shared data integrity | Owner isolation, timezone, idempotency, source links, cache and event updates |
| SCH-18 | UI and testing | Responsive accessible views and verified end-to-end behavior |

## 3. Key concepts

| Concept | Meaning / owner |
|---|---|
| Weekly objective | Outcome for a selected week, linked to goal/mission; Planning |
| Daily priority | A canonical task or objective selected for a local date; Planning link, Tasks source |
| Weekly template | Reusable intended routine; not actual work or automatically active weekly plan |
| Weekly schedule | Published or draft plan covering a configured seven-day local interval |
| Daily schedule | Day view/override of the same published weekly plan; not a duplicate copy |
| Fixed block | Protected intended interval, e.g., work, appointment, commute, sleep window |
| Flexible block | Intended learning, project, reading, exercise or personal activity that can be moved |
| Buffer | Explicit unallocated or protected slack; not a task requiring XP |
| All-day item | Deadline/event on date without reserved duration unless scheduled separately |
| Occurrence | Stable instance generated from a recurring definition and local occurrence identity |
| Actual log | Canonical observed/recorded work interval or duration-only log, not plan |
| Outcome | Task completion, habit result, event attended or other owner-authorized result |
| Disruption | Recorded unexpected event or deviation with linked schedule impact; neutral unless companion avoidance criteria are met |

Week starts Monday by default but follows user preference. A date belongs to exactly one week under the effective week-start/timezone policy. Use date-local start inclusive/end exclusive ranges for general schedule API. A week is seven calendar days, not necessarily 168 elapsed hours around daylight-saving changes. A day may contain 23, 24 or 25 elapsed hours. Use UTC instants plus zone and original local occurrence identity. Never hardcode the current date or Mission 90 day.

A user may create a daily plan without a weekly plan; internally it remains a canonical daily scoped plan linked to the appropriate weekly objective when later adopted. Publishing a weekly plan must not overwrite already published daily commitments without explicit diff/approval. Choose one effective schedule block version per logical identity/time. A day override replaces a specific weekly occurrence, not adds a second block. Deletion of a planned block does not delete actual logs or the linked task.

## 4. Page-level functional specifications and layout

Use the current app shell. Add **Schedule** navigation inside Planner or as the user's main scheduling destination, with Week | Day | Templates | Review tabs. Reuse Calendar, Time Management, AI, Tasks and Habits components. Suggested routes are logical, not mandatory renames; equivalent existing screens satisfy these specs.

### SCH-P01 — Weekly schedule

**Route:** `/planner/schedule/weekly` or existing weekly calendar/planner tab.

**Purpose:** Plan the seven-day distribution of all commitments and visualize capacity before accepting them.

```text
Weekly Schedule              [Previous] [This week] [Next]
28 Dec – 3 Jan             [Use template] [Generate with AI] [Edit]
[Weekly objectives] [Budget vs planned] [Available time] [Conflicts]
        Mon    Tue    Wed    Thu    Fri    Sat    Sun
07:00   Fit    Fit    Fit    Fit    Fit    Rest   Rest
08:00   Learn  Learn  Learn  Learn  Learn  Project Read
10:00   Work   Work   Work   Work   Work   ...    ...
19:00   Commute/meal/routine, separate where applicable
20:30   Project Review ... 
[Unscheduled tasks / habits] [Capacity warnings]
[Save draft] [Review changes] [Publish]
```

The grid is illustrative only, not an actual schedule. Fixed commitments use clear differentiated styling; unfinished flexible blocks show status. On wide screens columns represent seven days, with date, day capacity, actual/planned minutes and priorities. On mobile browser use day tabs plus agenda list. Provide a weekly outline/list view as accessible alternative.

**Read contract:** GetWeeklySchedule(weekStartDate, zone, planVersion?, filters) returns range, active/draft versions, objectives with goal links, day summaries, fixed/flexible/recurring/all-day blocks, linked tasks/habit occurrence refs, capacity, budget targets, unscheduled demand, conflicts, commitments/actual metrics, edit permissions and projection timestamp.

**Actions:** previous/next/this week, click date to daily detail, filter area/project/mission, drag existing task from backlog to slot, resize/move via editor, add block, copy template, generate proposed schedule, save draft, preview diff and publish. Select matching period. Print/export current authorized schedule optionally via Calendar iCalendar or PDF export (not external live sync).

**Validation:** calculate capacity server-side; do not permit hard conflicts at publish. Work/rest/cooking/commute are not spare time. No copying completed outcomes or actual logs to new week. Display differences between budget and planned time, and remaining unscheduled demand.

**States:** no weekly plan → template/manual/AI options; draft/published; over capacity; loading; version conflict; partial observations; projection stale; provider unavailable → manual editor.

**Acceptance:** plan week with fixed work and learning; publish, click Wed, see same block IDs and tasks in daily schedule, calendar and Today. Copy to following week without copying completion or XP.

### SCH-P02 — Daily execution schedule

**Route:** `/planner/schedule/daily?date=YYYY-MM-DD` (reuse /planner/daily/Today).

**Purpose:** Show what to do next, when, how long and what really happened.

```text
Daily Schedule     [Today / date]      [Quick add] [Adjust remaining]
Mission phase | Daily priority 1 / 2 / 3 | Remaining flexible capacity
Time      Plan                          Actual / status
07:00     Fitness 30 min                30 min completed
08:00     AI/ML practice 60 min         45 min partial
10:00     Work (fixed)                  actual if provided
20:00     SelfGrid project 45 min       upcoming
21:30     Reading 15 min                upcoming
[Do next] [Unscheduled tasks] [Avoidance commitments] [Log disruption]
[End-of-day review]
```

**Read:** date-local effective blocks ordered by start, current/next block computed from time, actual intervals and untimed reports separately, status and linked outcomes, priority tasks, active timer, explicit unknown/future states, relevant avoidance rules (companion document), time budget and capacity.

**Actions:**
- Add existing task/habit/activity into unscheduled or timed position; selecting task uses canonical task ref.
- Start focus from block: opens existing timer with schedule block, task/project/skill refs.
- Log actual (known interval or duration-only per Time Management); start/end may differ from plan.
- Mark completed using owning task/habit command; mark partial/missed/skipped/excused with reason, preserve evidence. Fixed commitments may be acknowledged or observed, not automatically completed by elapsed clock.
- Record disruption or "something I should avoid" from block context; create proposed impact links.
- Move future block, adjust remaining time, add break or buffer; preview conflict. Replanning past requires separate correction.
- Review and finalize day; carry pending work with preview.

**Rules:** time elapsed ≠ task completed. A timer finishing ≠ task completed. Absent actual logs remain unobserved, not automatically failed. Planned rest/excused commitments excluded from applicable adherence denominator. Future day may show plan only; no actual log in future.

**States:** no plan, all done, planned rest, current/overdue/unobserved, partial, active timer, conflict, pending projection, offline failure preserves unsaved form.

**Acceptance:** 60 min planned, 45 min recorded; show difference, task remains partial until explicit outcome; no duplicate record when switching to Time Management.

### SCH-P03 — Weekly template library and editor

**Route:** `/planner/schedule/templates`.

**Purpose:** Establish regular routines without recreating them each week.

**Layout:** templates list ("Work from office", "Weekend", "Work from home", custom), template detail seven-day preview, form for fixed/flexible type, day(s), local start/end or flexible window, duration, area/source, date-effective recurrence, reminder. Create/edit/archive and select default per effective interval.

**Read:** template definitions/versions, local recurrence, exceptions, profile availability, conflicts against preview week.

**Actions:** create, duplicate, add routine blocks, edit selected weekdays, preview dates, apply template to selected week as draft, choose merge with existing commitments, modify future template only. Archive keeps historical schedule versions.

**Rules:** recurrence materialized by stable occurrence key, unique owner/template block/version occurrence identity with replacement lineage; retries cannot duplicate. Fixed commitments from Profile linked instead of re-created; template links to existing recurring habit/task definitions, not copying completed instances. If changing source habit schedule, delegate to Habits. Rule change prospective; exceptions override only selected occurrence. Do not auto-publish unless user explicitly authorizes that narrowly defined routine and all validations pass; default manual publish.

**Acceptance:** learning Mon/Wed/Fri 08:00 recurring windows; edit Wed only for next week, prior weeks unchanged; retry application creates same canonical draft occurrences.

### SCH-P04 — Week setup and time budget allocation

**Route:** `/planner/schedule/weekly/setup` (wizard or drawer, reuse Time Management budgets).

**Layout:** goals/mission objectives, recurring commitments, available flexible time per day, budgets (hours/week and desired days), estimates/priority/deadline, rest/commute/household exceptions, unmet demand list.

**Read:** availability rules, fixed calendar blocks, time budget versions, active goals/missions/tasks, recurring habit occurrences, project targets and existing commitments.

**Actions:** choose week, set weekly priorities, adjust prospective availability/budget by owning service, choose templates, assign goal/task time per day, split longer work, select rest days, leave buffer, propose schedule with AI or manual slots.

**Rules:** calculate gross local interval and union fixed reservations; subtract nonoverlap buffer, respect flexible capacity cap. Weekly target 10h learning can be allocated unevenly across days. Declared weekly target is not automatically feasible; expose shortfall. Task estimates demand not booked time until block created. Scheduled task may have multiple blocks; do not duplicate task or reward. No pressure to fill all free minutes.

**Acceptance:** 8h weekly flexible capacity cannot fit 12h priorities; show 4h unallocated demand and actionable adjustment, not a misleading feasible plan.

### SCH-P05 — Block editor and conflict resolution

**Route:** shared scheduling drawer from week/day/Calendar.

**Layout:** title, source type, link selector, category, local date/start/end, timezone, duration, fixed/flexible, task goal/mission/project, recurrence and scope, reminders, protected buffer, conflict preview and alternative slots.

**Read:** existing source metadata/version, allowed transitions, eligible references and overlapping blocks. If new block source is a task/habit, load canonical IDs with permission.

**Actions:** CreateBlock, MoveBlock, ResizeBlock, SplitBlock, LinkBlock, CancelBlock; drag/drop equivalent plus keyboard move dialog. For recurring items choose this occurrence, future occurrences or template edit. Remove block leaves linked task unscheduled unless user separately cancels task. Conflict preview shows affected dates/items and available alternatives; choose explicit resolution.

**Rules:** end > start; within selected scope unless explicit cross-day supported; DST invalid/ambiguous wall times resolve explicitly. Hard conflict with protected interval blocks publication; soft warnings require acknowledgement. All-day markers do not consume time unless they have separate actual timed blocks. Timed actuals are never moved by planning editor. If source task deleted/archived, show invalid link and resolution.

**Acceptance:** attempt overlapping fixed work; reject or leave draft, move to free slot, then publish; keyboard control same behavior as drag/drop.

### SCH-P06 — AI schedule generation and approval

**Route:** AI assistant proposal card plus schedule review drawer.

**Layout:** proposed schedule by date, weekly objectives, capacity summary, assumptions, unscheduled tasks, warnings, exact before/after changes, approval actions. Show provider status and actual server validation results.

**Read:** agent uses minimal authorized Profile, Calendar/Planning, Tasks, Habits, Goals, Learning, Projects, Time Management budgets and prior reviews; optional confirmed disruption patterns with consent.

**Actions:** generate draft for selected week/day, user supplies constraints, edit proposed blocks and targets, approve/reject, request alternate. When approved revalidate latest versions/availability; show stale proposal if conflicts changed.

**Rules:** LLM output is untrusted JSON suggestion, server computes actual capacity/conflicts and canonical resource links. Model cannot declare feasible against incorrect arithmetic. No DB writes from raw response, significant schedule changes require approval. Preserve protected/actual history and unplaced items. Recurring template and negative XP policy changes are separate approvals.

**Acceptance:** ask to fit 3h learning plus project into 2h free; agent shows trade-off, backend rejects impossible proposal; accepted revised plan persists once.

### SCH-P07 — Replanning, disruptions and carryover

**Route:** `/planner/schedule/replan` (drawer from day/week).

**Layout:** affected block list, original schedule, recorded actual/disruption link, remaining estimated duration, future slots, change choices ("Move", "Split", "Defer", "Leave unscheduled", "Cancel with reason", "Excuse"), impact summary. Show cause as reported, not assumed.

**Read:** current published plan/version, incomplete and blocked tasks, target/date restrictions, impact incident links, remaining availability/capacity, actual progress.

**Actions:** report unexpected event → optional companion disruption record; choose remaining work, preview new times and conflicts; move only remaining effort, do not erase prior block/outcome; record carryover lineage; manual or AI proposal; confirm; view before/after versions. User can decide something is no longer relevant, cancel via owning Task command.

**Rules:** never infer avoidable violation from a missed/partial block. External emergency, illness/rest, approved changes and unknown reasons neutral in XP. Carryover is not copied task; prior block records partial/missed/excused/rescheduled as appropriate. Repeated moving of a task does not generate duplicate XP or penalties. Mark original plan and revised commitment metrics separately so replanning does not erase deviations from initial commitments. Significant future changes approval required.

**Acceptance:** commute delay cuts a planned 60-minute block to 30, record 30 actual, schedule remaining 30 tomorrow if feasible; task one identity, history shows both blocks, disruption neutral by default.

### SCH-P08 — Schedule version history and daily/weekly review

**Route:** reuse `/planner/:planId/versions` and `/reviews`.

**Layout:** original published vs current revised plan, change diff, dated/versioned snapshots, actual outcomes, planned/matched/unknown/excused, task/habit completion, punctuality, time budget attainment, disruption impact and optional XP deduction summary, wins/challenges/next actions.

**Read:** published plan versions with stable logical block identity, actual source references, eligible denominators and coverage, companion interruption summaries, report snapshot and comparison period.

**Actions:** compare versions, open source log, finalize day/week review, choose carryover and next-week priorities, create improvement action, revise finalized review after underlying correction without replacing history.

**Rules:** no arbitrary score. A plan being revised is not itself negative performance. Use original plan comparison and current-plan measurement clearly labeled. Reviews may remain incomplete with missing data and user notes. Review notifications use local time. Prior period review unchanged when a target changes prospectively.

**Acceptance:** finalize week, correct actual minutes later, dashboard refreshes; original review stays available, revised version explains source correction.

## 5. Scheduling lifecycle and state machine

### 5.1 Plan lifecycle

```mermaid
flowchart LR
 A[No plan / template] --> B[Draft]
 B --> C[Validate capacity + conflicts]
 C --> D[Review exact diff]
 D --> E[Publish]
 C --> B
 D --> B
 E --> F[Execute and log actuals]
 F --> G[Propose future revision]
 G --> C
 F --> H[Finalize review snapshot]
 H --> I[Carryover preview / next week]
```

Drafts may be freely edited; existing active plan untouched until publish. Publishing atomically sets a new effective version and creates/links approved canonical items, or uses an explicitly tracked recoverable workflow if current architecture crosses transaction boundaries. Revalidate on publish. Preserve original version, audit timestamp, predecessor, change reason and source. Updating date selection does not mutate.

### 5.2 Block state and outcome

Separate schedule lifecycle from execution assessment:
- Lifecycle: Draft, Scheduled, Rescheduled/Superseded, Cancelled, Archived.
- Execution/outcome: Upcoming, InProgress, Completed, Partial, Missed (confirmed/policy-defined), Skipped, Excused, Rest, Unobserved.
- Actual duration is independently optional; completion can be user-confirmed even if duration unknown.
- Rescheduled block retains original commitment and reason; linked successor stable identity/lineage; past observed actual stays on original.
- A planned event "office work" is not a task requiring points. Protected sleep/rest are availability constraints, not punitive checklist items.

Status transition validation occurs in owning services (Planning, Tasks, Habits, independent Calendar). Dashboard shows status based on real persisted state. Recurring occurrences generated idempotently by background worker or on-demand bounded materialization according to existing architecture.

## 6. Recurrence, date boundaries and overrides

- Reusable routine rules: weekday set, local start/end or flexible window + duration, effective dates, end condition, zone; one-off exception dates and optional pause. Use existing recurrence engine / RRULE if available; do not introduce incompatible parser.
- Stable occurrence identity: source definition + original local date/time slot or stable sequence key. A moved occurrence retains original identity, effective timing changes; uniqueness per owner.
- Template application creates draft blocks linked to recurrence/occurrence sources; no duplicate occurrence across scheduler and habit generation. If a daily override exists, show it and allow explicit keep/replace preview.
- Editing future series changes applicable future rule version and occurrences; historical actuals never rewritten. Single occurrence override only that instance. All-time rule editing is not retroactive deletion.
- Timezone local weekday recurrence follows configured effective zone, with explicit DST policy: invalid wall time require resolution/skip with record; ambiguous time explicit offset selection. Cross-midnight blocks clip/split for UI and daily totals while preserving one source identity.
- Daylight savings tests include 23/25-hour days even if primary user's India zone has no DST. Week start changes effective prospectively; previous snapshot retains range.
- Reminders use local time with next-fire UTC, unique occurrence/channel/type key. Delay/suppress according to quiet hours, cancel stale reminders on move/cancel. Browser permission only via user gesture; no claim native background monitoring.

## 7. Scheduling logic and calculations

Use deterministic scheduling/constraint validation (backend), AI proposes priorities and candidate slots. No need optimize every minute. Initial heuristic:
1. Load effective planning interval, fixed commitments, availability exceptions and existing immutable/accepted blocks. Normalize to UTC intervals while retaining local labels.
2. Compute free intervals by subtracting union of protected intervals and non-overlapping buffer from available windows.
3. Rank eligible unscheduled items using explicit user priority, deadline, dependency readiness, goal importance and declared remaining estimate. Respect preferred weekday/window and weekly target; show rationale.
4. Place candidate blocks within compatible free slots; split only if task supports splitting and minimum block size. Do not silently move existing commitments or shrink capacity-critical rest.
5. Unplaced work remains visible with reason (capacity, dependency, no compatible slot, deadline impossible). Offer options and user choice.
6. Validate complete draft against all current constraints and source versions; return conflicts plus alternatives. On approval revalidate server side; don't trust frontend or LLM.

Metric contract (same semantics as Time Management):
| Metric | Definition |
|---|---|
| Net flexible capacity | Planning period elapsed length/available windows minus union of protected commitments and buffer, bounded by user cap; do not double subtract overlaps |
| Planned flexible time | Union/disjoint primary allocation of flexible scheduled blocks |
| Unallocated capacity | Net flexible - planned flexible; negative = overbooked |
| Remaining task effort | User-confirmed remaining estimate, or max(initial/current estimate - eligible linked actual,0) when explicitly used as estimate, not proof of completion |
| Planned-vs-actual | Matched canonical actual minutes - planned minutes; duration-only report distinguished |
| Plan fulfillment | Matched minutes capped per block / eligible planned minutes; overshoot separate; observed coverage displayed |
| Schedule completion | Completed eligible due commitments / eligible due commitments; unobserved separated, excused/rest/cancelled excluded per policy |
| Punctuality | Observed start within configured tolerance / observed scheduled starts |
| Carryover | Count distinct eligible deferred/incomplete task identities, plus confirmed remaining minutes |
| Adherence | V4/TM definitions; not based only on elapsed time |
| Disruption impact | Union of confirmed impacted time intervals or documented distinct affected commitments; no extrapolation from schedule gaps |

Comparison to original version vs latest version should be deliberately selectable. A weekly total sums raw numerator/denominator across eligible dates, not arithmetic mean of daily rates. Unknown data and no denominator = N/A. Display actual date, zone, source version, as-of, partial period and coverage.

### 7.1 Example Mission 90 weekly scheduling (sample only)

User's actual availability may differ. Assume next Monday 28 December 2026 with working hours 10:00–19:00. Commute, meals, household, sleep and rest must be provided/confirmed; don't infer an exact routine. Suppose the user has a feasible flexible time budget of 14h for the week after essentials and buffer. Proposed allocation:
- Technical learning: 8h, rotating skills (Playwright, AI/ML, system design, Flutter, DSA).
- Personal projects: 3h.
- Communication: 1h.
- Reading/reflection: 1h.
- Fitness: 1h reserved as part of flexible plan only in this example; adjust to actual goal/capacity and protect recovery. If user wants 30 minutes per day, propose a different allocation and do not pretend this meets that goal.
Total 14h, with no remaining flexible allocation beyond already protected buffer. If aspiring 3h daily learning plus 30min fitness, show mismatch and let user revise. No forced makeup on rest days.

Example Monday flexible blocks within confirmed free slots: 08:00–09:00 Playwright; 20:30–21:15 SelfGrid project; 21:15–21:30 communication; 21:30–21:45 reading. These total 135 min. Fixed work/commute and other essentials remain separately represented. On execution if AI/ML is done instead of Playwright, actual source skill reflects AI/ML; either mark planned block substitution explicitly or leave original mismatched. Do not falsify planned history or credit both skills automatically.

## 8. Integration and canonical ownership

| Module | Integration |
|---|---|
| Identity | owner scope and authorized access to schedule/approval |
| Profiles | availability, timezone, routines, exceptions |
| Goals/Missions | weekly objectives, target dates, phase and daily priorities |
| Tasks | canonical task definitions, priorities, estimates, completion, dependencies |
| Habits/Discipline | scheduled occurrences, rest/skip/excuse, avoidance links |
| Learning | topic/session assignment and actual practice source |
| Projects | project work budget, milestone, linked tasks and actual logs |
| Focus/Time Management | actual timer/intervals, daily audit, capacity/metrics |
| Health/Lifestyle | protected sleep/rest and user-defined fitness/household slots; actual records separate |
| Finance | bill deadlines, budget review scheduling (not actual payments) |
| Communication/Reading | practice/read session links and logs |
| Journal/Reviews | daily/weekly review, reflection and follow-up |
| Analytics | period metrics, contribution heatmap and actual vs plan |
| Calendar | one projection of canonical blocks, independent events and conflicts |
| Notifications | scheduled reminders and review prompts |
| Gamification | existing outcome events only; schedule creation no reward; impact policy companion owns deductions |
| AI | proposes plans, exact changes and improvement, no approval bypass |
| Administration | aggregate job health; no private schedule inspection by default |

Flow: UI/manual or approved AI → Planning command → validate owner, dates, dependencies, conflicts, expected versions → PostgreSQL source + outbox transaction → projections and user-scoped cache invalidation/SignalR → Today, Calendar, Time Management, review update. Worker retries idempotent. Actual logging calls actual source service, not schedule block copy.

## 9. Backend and frontend design baseline

Inspect repository first. Reuse existing Plan, PlanVersion, Objective, ScheduleBlock, CalendarEvent, HabitOccurrence, Task, Availability, TargetVersion, FocusSession, activity projection and Review. Add only missing semantic fields.

| Logical record | Fields / constraints |
|---|---|
| ScheduleTemplate | id, ownerId, name, status, version, effective range |
| TemplateRule | stable ruleId, template/version, weekday/window, duration, fixed/flexible, sourceRef, zone, reminder rule |
| Weekly/Daily schedule | reuse Plan + PlanVersion, owner, scope/week start/dates, draft/active/status, predecessor, publishedAt, expected base version |
| ScheduleBlock | stable logical block ID, version, owner, plan version, origin template/occurrence key, task/habit/event/sourceRef, category/goal/mission, local labels+zone+UTC start/end, fixed/flexible/type, planned duration/estimate, status |
| ScheduleOverride | occurrence key, replacement block/version, reason, effective scope, original link |
| DailyPriorityLink | date, task/objective ref, rank, user owner |
| BlockActualLink | block + canonical actual activity/segment ref, allocated seconds/method, outcome link, owner; no copy of actual records |
| ScheduleChange | revision ID, before/after source refs, reason, carryover lineage, approved proposal ref, audit |
| Review snapshot | existing Review, period and plan version references, metric version/as-of, actual coverage |

Use relational FK/unique constraints and owner checks, index owner/start/end + source identity + plan version, overlap queries (not just start date), unique occurrence/active scope semantics, optimistic concurrency. Prevent duplicate publish and recurring generation with unique idempotency keys and consistent lock/transaction policy. Never add overlapping effective block instances silently.

Suggested folder organization (adapt to repository):
```text
apps/api/src/Modules/Planning/
  Domain/ (Schedule aggregates, validation rules)
  Application/Features/
    GetWeeklySchedule/
    GetDailySchedule/
    ApplyScheduleTemplate/
    PreviewSchedule/
    PublishSchedule/
    ReplanSchedule/
    LinkActualToBlock/
  Infrastructure/Persistence, EventHandlers
  Presentation/Endpoints, Contracts
apps/web/src/app/features/planner/
  pages/schedule-week/, schedule-day/, schedule-templates/
  components/schedule-grid/, block-editor/, conflict-preview/
  data-access/, models/, state/
  planner.routes.ts
```

Calendar and Focus reuse existing feature-specific services and UI components. No generic duplicate task list/store. Feature state holds selected date, filters and draft; authoritative server responses and versions. Accessible keyboard navigation, text labels not color alone, no dead buttons, graceful loading/empty/error/conflict state.

## 10. API and cache design

Logical API examples under /api/v1; map to current OpenAPI naming and implemented endpoints. Owner from authenticated principal, request and response typed; CSRF/authorization as existing; expected version and idempotency for mutations; RFC 9457 Problem Details per V4.

| Method/path | Inputs and response |
|---|---|
| GET /schedule/weeks/{weekStart} | zone, filters; weekly blocks, objectives, day capacity, versions, conflict info |
| GET /schedule/days/{date} | planVersion?, zone; effective blocks, actual refs, states, priorities, avoidance links if authorized |
| GET /schedule/templates | cursor/status; definitions and versions |
| POST /schedule/templates | name, rules, effectiveFrom, version; persisted template |
| POST /schedule/drafts | range, templateId?, existingPlanRef?, selected objective/task refs |
| POST /schedule/drafts/{id}/blocks | typed block/source link; validate, return draft version/conflicts |
| PATCH /schedule/drafts/{id}/blocks/{blockId} | local start/end or source changes, scope, expectedVersion |
| POST /schedule/drafts/{id}/preview | compute capacity, conflicts, unplaced demand and diff/hash |
| POST /schedule/drafts/{id}/publish | expected version, approval ID if needed, idempotency key; published version and source IDs |
| POST /schedule/replans | target scope, reason, selected remaining task/block IDs; proposal |
| POST /schedule/blocks/{id}/link-actual | canonical actualRef/allocated segment, version; result |
| GET /schedule/reviews | period, anchor, version selection; actual metrics/coverage and links |
| GET /calendar/events | existing source projection |
| POST /focus/sessions | existing timer linked scheduleBlockId |
| POST /tasks/{id}/complete | existing authoritative completion; optional block ref |

Example draft block input (illustrative):
```json
{
  "sourceType": "Task",
  "sourceId": "task-42",
  "localDate": "2026-12-28",
  "startLocal": "08:00",
  "endLocal": "09:00",
  "timezone": "Asia/Kolkata",
  "categoryId": "technical-learning",
  "kind": "Flexible",
  "clientRequestId": "block-action-001",
  "expectedDraftVersion": 3
}
```
Server resolves UTC and returns source/block id, start/end, duration, new draft version, conflicts. Draft not counted in active schedule. Preview returns hard/soft conflicts, free slots, target shortfall, changes and hash. Publish requires exact version; 409 stale, 422 invalid transition/conflict per API conventions. No private information in error logs.

Cache schedule views with user-specific key e.g. `selfgrid:{env}:cache:user:{id}:schedule:{from}:{to}:{effectiveVersion}:{projectionVersion}` (starting TTL 5 minutes + jitter). PostgreSQL authoritative, Redis fallback for noncritical reads, no bypass auth. On source/availability/recurrence/plan change invalidate impacted dates including old and new ranges, update projection checkpoints, SignalR user-group refetch. Avoid cache-only scheduler locks; DB uniqueness/idempotency. Outbox durable, retries and notification generation deduped.

## 11. AI tools and automation

Logical authorized tools: GetWeeklySchedule, GetDailySchedule, GetAvailableSlots, GetFixedCommitments, GetGoalsAndTasks, GetTimeBudget, GetPreviousReview, ProposeWeeklySchedule, ProposeDailySchedule, ProposeReplan, ProposeTemplate, PreviewScheduleDiff. Mutations use owning application commands after explicit approval for significant changes. Read disruption summaries only with consent. No automatic negative XP judgments from AI suggestions, no fabricated completion or actual usage.

Examples:
- "Make a weekly schedule around my office work and commute." Retrieve real profile, ask missing constraints as necessary, propose feasible blocks, show tradeoffs.
- "Tomorrow I need to travel unexpectedly." Add availability exception and exact proposed moves; protect fixed needs, approval.
- "I studied for only 30 minutes instead of an hour." Actual log only with provided evidence/time; preserve planned block, propose remaining effort.
- "Move everything pending this week to next week." Show task identities, deadlines and capacity; allow some to remain unscheduled; approval.
- "Every Sunday remind me to plan next week." Save user-requested reminder through Notifications; quiet hours and timezone, no duplicate jobs.

Notifications: optional morning briefing, upcoming block reminder, timer-end reminder, evening schedule review, weekly planning (e.g. Sunday at user-selected time). Scheduled job prepares draft/summary, not fabricated diary/actuals. Manual core works without AI provider.

## 12. Delivery and acceptance tests

Retrofit order: audit existing planner/calendar/time management, implement weekly template and date-safe occurrence model, daily/weekly views and versioned drafts, conflict/approval flow, actual links and review, reminders, test. Add SCH entries to traceability and page inventory with real routes/components/endpoints/test evidence. No destructive migration without permission.

| Test ID | Case / required outcome |
|---|---|
| SCH-T01 | Seven local days, configurable week start, correct day navigation |
| SCH-T02 | Weekly and daily views share IDs; calendar move updates both |
| SCH-T03 | Apply template twice idempotently; no copied completed state |
| SCH-T04 | Single occurrence override does not alter future template |
| SCH-T05 | Future recurrence version leaves past and actual history intact |
| SCH-T06 | Protected work/commute and buffer respected; overbooking surfaced |
| SCH-T07 | All-day deadline consumes no minutes unless scheduled block |
| SCH-T08 | Split task into two blocks; one task, no duplicate rewards |
| SCH-T09 | AI proposes infeasible schedule rejected by server |
| SCH-T10 | Publish stale draft returns conflict; retry once only |
| SCH-T11 | Actual 45/60 shows partial/variance; timer not auto-completion |
| SCH-T12 | Future, unobserved, rest, missed and excused distinct |
| SCH-T13 | Cross-midnight and DST, recurrence zone/offset and reminder validity |
| SCH-T14 | Disruption replan preserves original history, carryover only remaining work |
| SCH-T15 | Source correction and report revision reconcile periods |
| SCH-T16 | Anonymous/cross-user access blocked, Redis/AI outage safe |
| SCH-T17 | Notification retries/snooze/move do not duplicate delivery |
| SCH-T18 | Keyboard/touch editor and daily/weekly charts drill down; no static data |

**Completion:** all required surfaces use real canonical data, schedule persists, capacity/actuals reconcile, version/recurrence/approval validated, and unit, integration, Playwright tests recorded. Do not mark verified without actual test results. No implementation or runtime verification was performed in this document; exact current source structure and route mappings remain to be assessed.
