# SelfGrid — Time Management
## Functional design specification and implementation extension

**Revision:** 1.0  
**Status:** Proposed functional specification; existing implementation must be inspected  
**Requirement IDs:** TM-01–TM-18  
**Recommended repository location:** `docs/24-functional-design/extensions/time-management.md`  
**Scope:** Existing responsive web application, Angular + ASP.NET Core + PostgreSQL + Redis.

## 1. Product decision and relationship to existing modules

Time management is a first-class workspace in SelfGrid. It must answer four questions:

1. **Where is my time going?** See actual use of a day, week, month or year, backed by real logs.
2. **Where do I want my time to go?** Allocate realistic time budgets to work, learning, personal projects, relationships, recovery and other priorities.
3. **Am I following my plan?** Compare intended blocks and targets against actual time, completion, interruptions and outcomes.
4. **How can I improve?** Identify patterns, choose a realistic improvement action and measure its result in subsequent periods.

This document extends V4 FR-05 (Planning), FR-13 (Focus), FR-17 (Analytics), FR-18 (Calendar), INT-05/06/11–13, PP-03/04, CG-01–10 and FDS modules 05, 13, 17 and 18. It does **not** require a separate duplicate time-tracking database or new timer implementation. The existing Focus / Time Tracking module owns actual time records; Planning owns intended blocks; Profiles owns fixed commitments and availability; every other module owns its domain-specific records.

Add a **Time Management** main navigation destination (or rename/expand existing Focus navigation if appropriate). The existing focus timer, logs and distraction screens remain accessible through this workspace. Keep existing code, routes and API names where equivalent. Suggested routes, entity names and DTOs below are logical design contracts rather than instructions to rename a working repository.

Web-only: no native desktop/mobile process monitoring, wallpaper, keylogging, surveillance, automatic Instagram tracking or access to device-wide usage. All actual time is user-entered or recorded by a user-initiated timer. Any later integrations require supported APIs and permission.

## 2. Core functional requirements

| ID | Requirement | Expected outcome |
|---|---|---|
| TM-01 | Daily time overview | Show available, planned, recorded, unknown and future time; actual versus planned by category |
| TM-02 | Time categories | Custom hierarchical categories with primary allocation and optional secondary attribution |
| TM-03 | Daily time audit | Reconstruct day from timestamped intervals and untimed reported durations, correct gaps and review |
| TM-04 | Time budgets | Allocate daily/weekly/monthly targets or limits across categories, with versioned history and capacity checks |
| TM-05 | Availability and routines | Reuse work, commute, sleep, household and other fixed or flexible commitments |
| TM-06 | Time blocking | Schedule tasks, habits, learning, projects, rest and personal commitments; detect conflicts |
| TM-07 | Priorities and batching | Prioritize by importance/urgency, estimate task effort, batch compatible tasks; avoid unrealistic scheduling |
| TM-08 | Focus timer and breaks | Start, pause, resume, finish and recover session with persisted segments |
| TM-09 | Manual time tracking | Log actual intervals or duration-only records, edit/correct with version and history |
| TM-10 | Planned vs actual | Match actual work to intended blocks/tasks; show variance, overruns, unscheduled work and missed blocks |
| TM-11 | Distractions and digital discipline | Manual screen-time observations, interruptions, triggers, configurable limits and recovery actions |
| TM-12 | Time savings and improvement experiments | Record baseline, intervention, measured comparison and evidenced time savings; no fictional saved-time counter |
| TM-13 | Period analytics | Daily, weekly, monthly, quarterly, yearly and custom reports with category breakdown and drill-down |
| TM-14 | Integrated contributions and XP | Link canonical work to all relevant areas without double-counting time or rewards |
| TM-15 | AI time-management assistant | Read actual data, propose feasible schedule and budget changes, explain evidence, request approval |
| TM-16 | Reviews and reminders | Daily time audit, weekly/monthly planning and improvement actions, configurable reminder schedule |
| TM-17 | Reliability and security | Owner isolation, concurrency, idempotency, date/time handling, cache refresh and graceful failures |
| TM-18 | Accessibility and UX | Clear data states, useful visualizations, responsive layout, keyboard-accessible controls and genuine backend actions |

## 3. Time taxonomy and planning concepts

### 3.1 Default time categories

All categories are user-configurable. Preserve stable category IDs so an edit to the display name does not change historical classification silently.

| Category | Example activities |
|---|---|
| Essential commitments | Employment, college/work obligations, appointments |
| Commute | Office travel, errands travel |
| Technical learning | Playwright, AI/ML, system design, Flutter, DSA |
| Personal projects | Research, coding, testing, maintenance |
| Communication and career | Speaking practice, mock interviews, networking |
| Fitness and wellness | Exercise, walking, user-defined activities |
| Sleep and recovery | Sleep, rest, intentional recovery |
| Food and personal care | Meals, cooking, hygiene |
| Household responsibilities | Cleaning, shopping, chores |
| Reading and reflection | Books, notes, journal, daily review |
| Money management | Expense logging, budget review, financial planning |
| Relationships and leisure | Family, friends, hobbies, planned recreation |
| Digital activity | Social media and other manually observed usage |
| Other / unclassified | Actual logged activities not yet categorized |

Distinguish **planned rest/leisure** from unwanted distraction. The application must not implicitly classify sleep, meals, family time or leisure as wasted time. Unclassified logged time is not the same as unknown/unlogged time.

Each canonical actual interval has one primary time category or explicitly allocated nonoverlapping slices. A work session can have additional tags or attribution links (e.g., Flutter skill + project + mission). Attributed views may overlap; the overall 24-hour accounting never adds the same minute twice. Summed primary category allocation should reconcile with the actual covered time. A screen-time observation can be an overlapping measurement (e.g., Instagram usage during the commute); do not add it on top of already logged intervals.

### 3.2 Time concepts (must be kept separate in UI and data)

- **Capacity**: elapsed local calendar period less reserved commitments and intentional buffer, optionally capped by user-defined flexible capacity.
- **Fixed commitment**: protected schedule constraint (work shift, scheduled appointment, user-selected sleep window). Planned, not observed actual.
- **Time budget**: preferred target or maximum for a category over a period, independent of calendar placement.
- **Time block**: planned start/end for an activity. May link to a task, habit, project, learning topic or event.
- **Task estimate**: expected effort required; does not reserve time by itself.
- **Actual interval**: observed/reported start and end with valid active segments. Only actual intervals can cover the day on a timeline.
- **Duration-only log**: reported minutes without known start/end. Show as untimed, not an invented interval.
- **Focus session**: tracked active work with pause/resume segments; breaks not counted as focus.
- **Distraction**: recorded interruption or unwanted activity as defined by the user.
- **Outcome**: what was completed, learned or delivered. Time alone is not evidence of mastery or effectiveness.
- **Audit/review**: user interpretation and a snapshot of metrics; not a source of invented time records.

## 4. User experience and page-level design

Use the existing app shell, tokens, reusable components, date range picker, contribution heatmap, form drawer and source links. Suggested main sub-navigation: **Overview | Day Timeline | Time Budgets | Schedule | Focus | Logs | Distractions | Analytics | Reviews**. Category/settings controls may be under a settings tab. Avoid duplicate pages: reuse current Focus, Planner, Calendar, Review Center and Activity views when they already implement equivalent behavior.

### TM-P01 — Time Management overview
**Suggested route:** `/time-management`

**Purpose:** A quick answer to how the day is allocated and how much is actually accounted for.

**Desktop layout:**

```text
Time Management                     [Today ▾] [Add log] [Start focus]
Today | Week | Month | Year
┌────────────────┬────────────────┬────────────────┬────────────────┐
│ Day length     │ Recorded time  │ Unknown elapsed│ Future time    │
│ 24h            │ 14h 30m        │ 1h 30m         │ 8h             │
└────────────────┴────────────────┴────────────────┴────────────────┘
┌───────────────────────────────┬────────────────────────────────────┐
│ Planned vs actual timeline    │ Time by category                   │
│ Planned | Actual              │ Work / commute / learning / ...   │
│ Pending and gaps marked       │ Unknown separate; untimed separate │
└───────────────────────────────┴────────────────────────────────────┘
┌───────────────────────────────┬────────────────────────────────────┐
│ Today's priorities & next     │ Time targets and limits            │
│ scheduled blocks              │ Learning: actual / target           │
└───────────────────────────────┴────────────────────────────────────┘
Contribution heatmap | Weekly time allocation | Review / recommendations
```

The numbers above are illustrative (14h30m + 1h30m + 8h = 24h). Never use demo values for a real account.

**Read contract:** `GetTimeOverview(date, zone)`: elapsed day length, elapsed minutes, future minutes, timestamped accounted minutes, unknown elapsed minutes, untimed reported minutes, planned minutes, actual allocation per category, fixed/flexible capacity, current timer, next blocks, budget attainment, contribution summary, coverage and projection timestamp.

**Actions:** select date/period; quick-log actual interval; open existing focus timer; click category to filtered history; open unknown interval in audit; open existing planner for scheduling; generate AI review based on actual data. Add controls to hide private categories or sensitive details.

**States:** no logs = accounting unknown, not zero productive time; future date shows plans and no actuals; loading/error per section; active timer provisional; background projection stale indicator.

**Acceptance:** a logged 60-minute project session linked to Flutter appears once in recorded time, both attributed detail views, and appropriate budget/report. Refresh persists it. Day accounted + unknown elapsed + future equals length.

### TM-P02 — Daily timeline and time audit
**Suggested route:** `/time-management/day/:date`

**Purpose:** Reconstruct a day's actual usage without requiring every minute to be logged.

**Layout:** date navigation, two aligned vertical tracks (planned schedule and actual intervals), sticky hour labels; current time line; activity colors/labels; unknown past intervals outlined, future shaded; untimed-duration list; gap inspector; summary coverage and audit status.

**Read:** `GetDayAudit(date, zone)` returns planned block source links, actual canonical interval segments clipped to local day, primary category, tags, status, linked task/habit, overlap warnings, gap intervals, active timer, untimed reports, audit version and source refresh time.

**Actions:**
- Click empty past gap → manual log form prefilled with start/end; edit bounds before saving.
- Click recorded block → open authoritative source; edit category or interval only through permitted source command. Do not silently modify underlying workout/sleep/learning outcome.
- Drag a planned block → Planning conflict preview. Drag an actual interval only in explicit correction mode.
- Log a forgotten activity with duration only if time unknown; keep it out of exact timeline.
- Mark intentionally recorded rest/leisure with actual interval; leave unremembered time unknown.
- Resolve overlaps with explicit keep-one, adjust boundaries, or primary allocation.
- Finalize daily audit: save review plus coverage/source version; correction after finalization makes new review version.

**Validation:** prevent future actual time; check local timestamp/offset; end after start; clip intervals for reports, not stored source; reject impossible active duration; handle cross-midnight and DST. An unfinished timer contributes provisional display and can be corrected after stop.

**Acceptance:** log 08:00–09:00 study, 09:30–10:00 commute; gap 09:00–09:30 remains unknown unless logged. A duration-only 15-minute reading report does not manufacture a 09:00 interval.

### TM-P03 — Time budgets and capacity
**Suggested route:** `/time-management/budgets`

**Purpose:** Decide how to distribute available time before committing to tasks.

**Layout:** day/week/month selector, fixed vs flexible capacity summary, editable category budget rows (target or maximum, unit, period, reserved/planned/actual, remaining/delta), stack/bar chart, feasibility warning and previous version.

**Read:** `GetTimeBudget(period, anchor)`: available flexible minutes, reserved commitments, buffer, user capacity cap, versioned targets/limits, actual minutes, planned allocated minutes, unmatched estimate demand, warnings. Keep gross category budgets separate from flexible budget: a whole-day budget includes fixed categories; flexible budget excludes those reserved commitments. Secondary attribution may count separately in a skill target but never consumes capacity twice.

**Actions:** create/edit target; set upper limit (e.g., discretionary screen time); copy prior week's budget into draft; distribute weekly target over selected days; link goal/mission; set effective date; preview oversubscription; save version; ask agent to suggest a more realistic allocation.

**Rules:** distinguish target (desired minimum or exact reference) and limit (maximum). Time budget is not schedule. For flexible budgets, feasible allocation sum across disjoint primary categories must not exceed net capacity unless draft specifically marked overallocated and not published as feasible. Do not sum child and parent categories twice. Weekly/monthly budgets do not automatically equal daily target × number of days unless explicitly configured. Targets may change prospectively; preserve historical version and selected active/rest days. Do not convert user aspirations into mandatory obligations.

**Acceptance:** 300 available flexible minutes, 180 learning + 60 project + 20 communication + 30 fitness = 290, leaving 10 unallocated. Adding more 30-minute commitment causes overcapacity preview. Save feasible revised targets without changing previous week.

### TM-P04 — Scheduling, time blocks and routines
**Suggested route:** reuse `/planner/daily`, `/calendar` and linked `/time-management/schedule` view.

**Purpose:** Move values from time budgets and task estimates into realistic schedule slots.

**Layout:** day/week grid, fixed commitment shading, backlog of unscheduled tasks with estimate, priority and dependency; budget/capacity side panel; conflict list, routine templates, flexible buffer.

**Read:** Planning/Calendar schedule blocks, fixed commitments from Profile, task backlog and estimates, budget remaining, active missions and primary priorities, actual planned slots and conflict severity.

**Actions:** drag task to free slot; split longer task across blocks; schedule breaks, commute and household responsibilities; recurring routine template; mark fixed/flexible; choose earliest available recommended slot; reschedule incomplete work with explicit choice; reserve buffer; publish draft plan version.

**Rules:** hard conflicts prevent publication; soft conflict warnings require user decision. Overlapping fixed commitments count union in capacity. No moving protected blocks or completed past schedule automatically. A block can be marked completed from actual evidence but a timer alone never marks task complete. A task may consume multiple time blocks; no duplicate task. Allow unscheduled tasks, blocked tasks and dependencies. Distinguish duration estimate from deadline.

**Acceptance:** schedule a 60-minute practice block that overlaps work → show conflict; choose valid slot → Calendar and Today reflect same block once. Record actual 45 min, planned remains 60.

### TM-P05 — Priority and effort workspace
**Suggested route:** `/time-management/priorities` or Tasks tab.

**Purpose:** Decide what is worth available time instead of trying to fit every task into one day.

**Layout:** top priorities (configurable e.g. 3), optional importance/urgency matrix, ordered backlog, planned effort vs capacity, tasks grouped by project/area, estimated-to-actual historical stats and batching suggestions.

**Read:** canonical Tasks list (importance, urgency or priority, due date, dependencies, estimatedMinutes, remaining effort, status, project/goal), planner slots, actual time links and historic estimates.

**Actions:** set priority using existing Task command; estimate/re-estimate effort with reason; select today's priorities; group related tasks (e.g., email batch); delegate/defer only as an organizational label if supported; schedule selected tasks; ask AI for priority recommendation with reason.

**Rules:** no independent priority/task table duplicating canonical tasks. Urgency determined by user/deadline context, not solely AI. Historical initial estimate preserved separately from revised estimate. Compare actual effort by comparable task type; no automatic estimate if insufficient sample.

**Acceptance:** blocked task is not automatically scheduled before prerequisite; current day selection updates planner; revised estimate retains original and history.

### TM-P06 — Focus, stopwatch and Pomodoro
**Suggested route:** reuse `/focus` (linked as Time Management > Focus).

**Purpose:** Capture reliable actual focused work while allowing interruptions and intentional breaks.

**Layout:** timer mode Stopwatch/Countdown/Pomodoro, configurable focus/break duration and cycles, task/project/skill links, active category, start/pause/resume/finish/discard, notes/outcome form; mini active timer in global header if useful.

**Read:** existing active session state, persisted segments and server timestamp, current task and planned block, prior settings. Anchor elapsed display to server time; recover from reload or tab reconnect.

**Actions:** StartFocus, PauseFocus, ResumeFocus, FinishFocus, DiscardFocus, LogInterruption; finish opens confirm/edit outcome with actual active minutes, whether task completed (separate action), linked evidence. Start next break or cycle only via configured behavior/permission.

**Rules:** maintain at most one active counted session across tabs/devices; server is authority. Persist UTC boundaries for active segments; pause/break excluded. Background tab throttling must not affect measured duration. If timer was left running, show long-session confirmation and correction, not silently assume entire interval was productive. Offline state is uncertain; do not fabricate logs or claim stop saved without acknowledgment. Countdown completion not necessarily task completion. Avoid reward for merely running timer.

**Acceptance:** 25 min focus + 5 min break + 15 min focus yields 40 min active, total wall-clock 45; duplicate Start returns current session or conflict; refresh shows correct state; stop retry produces one log.

### TM-P07 — Time log history and correction
**Suggested route:** reuse `/focus/logs`.

**Layout:** log table with date, start/end (or untimed badge), elapsed/active duration, primary category, links, evidence/outcome, source (manual/timer/module), status and edit. Calendar filters, search, category group, source-type filters, CSV export.

**Read:** paginated actual source log or projection with canonical ID/version, interval segments, local date, timezone, duration, category, attribution, linked task/habit/project/skill/goal/mission, source detail permission, created/updated. Show whether interval is in daily accounting.

**Actions:** add manual log (interval or duration-only), edit/correct/deletion according to source retention, assign primary category, add/remove secondary links, resolve duplicates/overlap, open source, export. Manual entry can choose date, start/end or duration, area, optional task/goal/project/topic, notes/outcome.

**Rules:** duration-only logs excluded from exact elapsed coverage unless user places an actual interval; report untimed minutes separately. If linked to a canonical project/focus/learning session, create attribution/reference rather than duplicate duration. Edits use expected version; correction triggers projections old/new dates; source deletion removes/reconciles downstream metrics, XP according to policy. No editing read-model rows directly.

**Acceptance:** correct 60 minutes to 45 through owning source, weekly totals/heatmap/Today update; duplicate client key yields same source; date move updates both days.

### TM-P08 — Distractions, screen time and time-saving experiments
**Suggested route:** reuse `/focus/distractions` and add experiment tab.

**Purpose:** Identify user-selected sources of unwanted interruption and make measurable improvements without surveillance.

**Layout:** manual observations by app/category/date, limit vs actual and coverage, interruption reasons linked to focus sessions, trend comparison, improvement experiment cards with baseline, target, follow-up.

**Read:** ScreenTimeLog records, DistractionLog entries, target versions, linked focus sessions, optional experiment baseline/outcome, comparable periods.

**Actions:** log manually entered screen time (minutes, app/category, date, source, optional interval); record trigger/interruption and duration if known; set limit; categorize intentional vs unwanted usage; create improvement experiment (e.g., disable a distracting app's notification manually, choose a reading replacement); record follow-up observed metrics.

**Rules:** browser app cannot read other apps' screen time or device OS automatically. Label manual or explicitly supported import. No inferred usage from absence of logs. Observational screen time may overlap actual work/commute; show independently, only primary interval allocation contributes to day. For a recorded interruption, do not subtract duration twice if timer already paused. Distinguish time **saved** from less reported usage: require comparable baseline, same unit/scope, actual coverage and evidence; signed delta, not assumed productive time gained. No claims a specific intervention caused improvement solely because values changed.

**Acceptance:** manual 60 min social-media baseline and comparable observed 35 min follow-up = reported reduction of 25 min; no automatic addition to focus minutes or XP. Missing follow-up means unavailable.

### TM-P09 — Planned versus actual and time analytics
**Suggested route:** `/time-management/analytics` or expand `/focus/analytics`.

**Layout:** day/week/month/quarter/year/custom period tabs, filters area/category/project/skill/mission, actual primary allocation stacked bars, planned/actual grouped comparison, estimated vs actual task effort, focus and distraction trend, heatmap and drill-down source history. Use linked metrics for relevant module, not arbitrary life score.

**Read:** `GetTimeAnalytics(from,to,zone,dimension)`: raw units, observed coverage, booked flexible capacity, planned and actual matched/unmatched, primary allocation, attributed dimension time, untimed reported minutes, focus minutes, estimated/actual task effort, task completion, screen observation stats, budget targets/remaining, trend, period comparisons, contribution view and source references.

**Actions:** period and dimension filter, compare preceding equivalent period, select chart cell/point → exact log list, export authorized report, create improvement action based on observed variance, open plan version.

**Rules:** primary allocation and overlapping attribution are labeled differently; avoid summing dimension times. Partial today/week compares equal elapsed scope or marked partial. Report actual/plan by block/task match, not merely equal time spent elsewhere. Zero denominator or incomplete observation = N/A where appropriate; show missing and coverage. Time tracking not a productivity quality score.

**Acceptance:** two completed blocks and one unknown show separate states, not three completed; weekly category totals match source interval union; chart click filters actual records correctly.

### TM-P10 — Daily/weekly/monthly time review
**Suggested route:** reuse `/reviews` with time-management section.

**Layout:** metric snapshot, planned vs actual, top time categories, estimated overruns, unknown gaps, interruption patterns, user reflection (what went well, why deviation, what to adjust), 1–3 follow-up actions. Review status draft/final/revised.

**Read:** compiled time metrics from period, previous comparable period, unmatched blocks, target versions, coverage, existing review version and improvement actions.

**Actions:** complete audit, save reflection, request AI review, accept/edit/reject suggested action, link to task/habit or schedule, set follow-up date, finalize review, generate new version after source correction.

**Rules:** user narrative optional; agent cannot invent reasons for unknown time. Finalized snapshots immutable until explicit revised version. Review of week/month aggregates underlying source values, not average of invalid percentages. Schedule reminders via Notifications local timezone and quiet hours. No notification spam.

**Acceptance:** weekly review suggests realistic adjustment, user accepts one change, future plan updated only after approval, follow-up metric records observed improvement or lack thereof.

### TM-P11 — Time categories and tracking settings
**Suggested route:** `/settings/time-management`.

**Layout:** category tree, active/archive, primary/secondary distinction, color label, timer defaults, week start/timezone link, buffer setting, time reporting preferences, privacy and review reminders.

**Read:** current categorization rules/version, built-in/custom category metadata, timer prefs, profile zone/availability, reminder settings. 

**Actions:** add/rename/reorder/archive category, map life area, set default category and timer behavior, set buffer/capacity preference, opt in/out of sensitive time data available to AI, use existing Settings/Notifications commands.

**Rules:** category archive does not erase logs; no cyclic hierarchy; maintain previous mapping/target version when needed for historical reports. Respect global privacy and consent. Do not conflate theme/color with data.

**Acceptance:** create custom category and log; archived category remains selectable in historical filters; unauthorized user cannot mutate it.

## 5. Calculations and reporting rules

### 5.1 Local time boundaries

Use the profile IANA timezone and user-configured week start. Store every instant in UTC and enough zone/offset information to reconstruct the originally logged local date. Use local-period boundaries converted to UTC; days can be 23 or 25 hours around daylight-saving changes. In IST a normal local day is 1,440 minutes. Use inclusive start/exclusive end intervals. Changing preferred timezone applies to future entries by policy; historical migration/rebucketing must be explicit and preserve source instants.

For a selected day:
- **dayLength:** actual elapsed minutes between local midnight and next local midnight.
- **elapsedDay:** clamp elapsed minutes from local midnight to now between 0 and dayLength.
- **future:** dayLength - elapsedDay.
- **accountedElapsed:** length of union of valid actual timestamped accountable intervals intersected with elapsed portion of day. Include intentionally recorded work, rest, sleep, etc.; do not include forecast/plan. Active session provisional values may be shown separately; reconcile when committed.
- **unknownElapsed:** elapsedDay - accountedElapsed.
- **coverage:** accountedElapsed / elapsedDay if elapsedDay > 0, otherwise N/A.
- **untimedReported:** sum de-duplicated valid duration-only records for that date, not an addition to timestamped coverage or a reduction of unknown gaps. Until reconciled, possible overlap is unknown.

Invariant: accountedElapsed + unknownElapsed + future = dayLength. Sum primary category allocated timestamped intervals = accountedElapsed once conflicts resolved. Keep underlying duration and exact seconds internally; round only for presentation and adjust display rounding explicitly if needed. Do not label unlogged time as leisure/distraction/idle. If a timer is running, mark figures provisional and distinguish finalized data used in reports.

For weekly/monthly/quarterly/yearly allocation, clip each interval to reporting boundary, union overlaps, group primary allocation by local day and category and sum raw minutes. Split multi-day actual intervals across dates in time-accounting analytics. Source-specific sleep history may still attribute the single sleep session to wake date (FR-10), and canonical contribution graph counts follow source occurrence-date semantics (V4); clearly label the distinction. A 23:00–07:00 sleep interval accounts for one hour on first day and seven on next, but the wellness session belongs to wake date and does not create two source logs.

### 5.2 Capacity and budget metrics

| Metric | Definition |
|---|---|
| Gross period length | Sum elapsed local-day lengths in target planning period, including future dates |
| Reserved time | Union duration of fixed commitments and other protected blocks |
| Net flexible capacity | Gross period length - reserved time - nonoverlapping buffer, bounded by user configured cap; never negative |
| Planned flexible | Union or disjoint allocation of planned flexible blocks within capacity |
| Unallocated flexible | Net flexible capacity - planned flexible (negative denotes overbooking, not actual time) |
| Budget remaining (target) | target - actual credited minutes; negative actual over target is separate overage |
| Budget limit remaining | maximum - observed actual minutes; if observation missing, remaining unknown |
| Allocation ratio | Primary category timestamped duration / accounted timestamped minutes, if denominator positive |
| Time budget variance | actual credited minutes - configured budget for same period/dimension, mark provisional or missing |
| Target attainment | actual / target for positive target; show raw proportion, display capped progress with overage separately |
| Limit attainment | observed actual <= configured limit; missing observation unknown |

Targets may accept valid duration-only reported work if the specific target's metric declares that policy. A budget's underlying actual metric must state whether it is interval-based accounting or reported session minutes and how overlaps/attribution are handled. Do not add unplaced durations to a whole-day time pie chart. Never sum learning and project secondary attribution as if both are distinct minutes. Reconcile overlaps before reporting a single combined figure; present known minutes plus unplaced reported minutes separately and flag uncertain totals.

### 5.3 Plan adherence and outcomes

| Metric | Rules |
|---|---|
| Planned minutes | Scheduled block duration; only includes selected eligible block types and date range |
| Actual matched minutes | Canonical actual duration explicitly linked/confirmed against intended block/task |
| Planned-vs-actual variance | actual matched - planned minutes, using same block/task set; unknown actual remains unknown |
| Planned time fulfilled | Count matched minutes up to planned duration of each eligible block / sum planned duration; overshoot tracked separately |
| Schedule punctuality | Observed starts within configured tolerance / observed scheduled starts |
| Plan completion | Completed eligible planned activities / eligible due activities; pending, canceled and excused as per V4 |
| Unscheduled actual time | Actual intervals not matched to a plan block, not necessarily bad |
| Estimate accuracy | Compare initial task estimate and actual linked work for completed comparable tasks; signed difference and absolute error separately |
| Focus minutes | Union/credited active Focus segments, exclude pauses/breaks; no sleep/leisure inside focus unless genuinely logged as different category |
| Interruption count | Distinct recorded distraction events; use observed intervals for interruption duration |
| Screen limit adherence | Observed actual under/equal limit for selected period; unlogged unknown |
| Time savings (reported) | Comparable observed baseline - observed follow-up; positive reduction, negative increase; same scope/unit and coverage |
| Overall contribution time | Unique canonical eligible duration per requested dimension, per V4 allocation policy |

When matching one actual interval to multiple planned blocks, allocate non-overlapping segments or fractions with a documented rule; don't credit one minute to multiple blocks in plan fulfillment. If planned and actual happen at different times but same task, display linked work attainment and punctuality separately. For unknown actual, show remaining planned effort only if actual observation context is clear. A "missed" block is user-confirmed or policy-defined after reporting window, not assumed just because data absent. Distinguish cancelled, excused, rest, unknown and future.

### 5.4 Worked example: Mission 90 and work schedule (illustrative only)

Use actual profile/availability; user previously indicated a 10:00–19:00 job, aspirations of three hours technical learning and separate 30-minute fitness, and future independent living. The schedule below assumes a hypothetical ordinary workday in IST, with a one-hour total commute and household requirements; not a claim of actual routine.

| Planned category | Duration |
|---|---:|
| Sleep | 8h |
| Work (including in-shift breaks if categorized as work) | 9h |
| Commute | 1h |
| Meals, cooking, household work and personal care | 2h |
| Technical development | 2h |
| Personal project work | 45m |
| Fitness | 30m |
| Communication | 15m |
| Reading/reflection | 15m |
| Unallocated buffer or intentional leisure | 15m |
| **Total** | **24h** |

Here the learning aspiration of 3h does not fit in addition to all other demands. The agent should show the shortfall, offer a weekly rotation, combine technical practice with a linked project when appropriate or propose reducing flexible commitments; it must not silently remove rest, commute or meals, nor pretend there's enough time. If 45 minutes of project work develops Flutter, both attributed skill and project views can credit it, but total physical time remains 45 minutes. Use user approval before changing schedule or targets.

Example completed day with timestamped actual logs: assume 8h sleep, 9h work, 1h commute, 1h household/personal, 1h technical learning, 45m project, 30m fitness, 15m communication and 30m intentional leisure (total 22h). Remaining 2h are unknown until the user records evidence. A reading session reported as 15 minutes with no timestamp remains an untimed report; day coverage stays 22/24 = 91.67%. The daily audit can ask if the user remembers the interval, never assign a fabricated one.

## 6. Cross-module data flow and ownership

| Existing module | Time Management integration |
|---|---|
| Authentication | Scope every read/write, timer, report and cache to current authenticated owner |
| Profile | Timezone, work/office schedule, commute, household needs, weekly availability |
| AI Agent | Read time audit, budgets, free slots, logs; propose feasible changes with approval |
| Goals | Allocate time toward outcome metrics; time is input, not proof goal achieved |
| Planner / missions | Canonical planned blocks, effective plan versions, activity targets, Mission 90 |
| Tasks | Canonical priority, deadlines, effort estimates, completion state; time links |
| Habits | Eligible occurrence and actual commitment outcome linked to same log when applicable |
| Learning | Sessions and topic/skill evidence, technical learning targets, time attribution |
| Projects | Planned effort, milestone tasks, actual work logs, project time budgets |
| Health | Sleep/workout/wellness actual intervals with privacy; no duplicate time |
| Finance | Track time spent managing finances, not transaction amount as time; expense is not duration unless separately logged |
| Gamification | Existing eligible XP ledger and achievement rules; no second reward engine |
| Focus | Authoritative focus timers and actual duration; reuse segments and corrections |
| Communication | Practice time and actual session linked to time budget |
| Knowledge/Reading | Reading minutes tagged to canonical session and habit where eligible |
| Journal | Time audit narrative + review snapshots, improvement actions |
| Analytics | Rebuildable time allocation, target, consistency and contribution projections |
| Calendar | Same planned blocks, conflict and recurrence rules, actual overlay optional |
| Notifications | Opt-in reminders for timed blocks, focus ends, unclosed timers and reviews |
| Administration | Safe operational metrics and job status; no viewing private individual time details by default |

### Canonical example

1. User sets weekly commitment of 5 hours on SelfGrid.
2. Planner allocates a 60-minute slot to task T.
3. User starts FocusSession F linked to T, Project P, skill S.
4. Focus records segments and finalizes actual 45 minutes. Projects/Learning link WorkSession/evidence to F using a canonical activity reference, not duplicate duration.
5. Backend saves authoritative source + outbox event. Projection consumers update the personal project 45-minute attributable view, skill view, time budget, Today, overall daily timeline, contribution graph and eligible XP.
6. User explicitly completes T if actually done. Task state is separate; no duplicate XP if configured reward source overlaps. V4 may count separate genuine task completion event, but actual work duration still 45 minutes.
7. AI reads the result and suggests a new estimate for similar tasks. User may approve change prospectively.
8. User corrects actual to 40 minutes; original source updated, old/new period recomputed, reward/reversal only according to ledger rules.

```mermaid
flowchart LR
 UI[Web UI or approved AI tool] --> S[Owning command handler]
 S --> DB[(PostgreSQL source + outbox)]
 DB --> W[Idempotent event consumer]
 W --> A[Time and activity projections]
 W --> X[Eligible XP ledger]
 A --> C[Contribution and period analytics]
 W --> R[Redis invalidation]
 W --> N[User-scoped SignalR]
 N --> UI
```

Source write response must distinguish saved record from pending derived summaries. All views refetch/reconcile after successful changes; never assume worker committed because animation completed.

## 7. AI Time Management assistant

The AI agent should help manage time, not simply provide motivational text.

### Read tools (authorized, minimal context)
- GetTimeOverview(date)
- GetAvailability(range), GetFreeSlots(range, minimumMinutes)
- GetTimeBudget(period), GetTimeLogs(range, dimension)
- GetCurrentPlan, GetTasks, GetPriorityTasks
- GetPlannedActualVariance(range), GetTaskEstimateHistory
- GetFocusSummary, GetDistractionSummary, GetScreenTimeObservations
- GetTimeReview, GetContributionSummary

### Proposals and authorized writes
- ProposeTimeBudget: draft allocation, capacity and warnings.
- ProposeDailySchedule / ProposeWeeklySchedule: show fixed commitments unchanged, proposed blocks, conflicts, remaining buffer, target tradeoffs and links.
- ProposeReschedule: show exact before/after dates, affected tasks and scope; preserve historical completion.
- ProposeTaskEstimate / PriorityChange: state evidence and uncertainty.
- LogActualTime: only with explicit user intent and sufficient provided date/duration; when interval unknown, create duration-only report rather than guess. Ask for missing source context when necessary.
- ProposeTimeSavingExperiment: define baseline, action, metric and follow-up. 
- GenerateTimeReview: use actual metrics, labels for missing coverage and actionable improvements.
- Approve or reject significant changes via existing AI proposal system; no assistant-side approval bypass.

### Example conversations

| User request | Required agent behavior |
|---|---|
| "I worked on SelfGrid for 1 hour today." | Clarify timestamp only if relevant and unknown; accept untimed log if user confirms; link project, persist via authorized command, show saved ID/result |
| "I have only 2 hours free after work." | Retrieve constraints and priorities, propose capacity-constrained plan; do not allocate 3h learning + other tasks into 2h |
| "Where did my time go last week?" | Retrieve primary allocation and coverage; show categories, untimed reports, unknown gaps; compare actual vs targets, don't fabricate reasons |
| "Move unfinished work to tomorrow." | Read existing plan and tomorrow's capacity, preview diff/conflicts, obtain approval for significant reschedule |
| "I spent less time on Instagram this week." | Compare comparable observed manual data with coverage, state actual reduction only if evidence exists, don't claim freed time was focused work |
| "Make me more productive." | Ask/select desired outcome, read actual work and task completion, propose one or two measurable changes and follow-up rather than arbitrary productivity score |

Enforce owner/consent at tool layer; provider outage must not prevent manual tracking, scheduling or analytics. AI must not directly access DB, edit Redis, run arbitrary OS processes or assert successful tool action without server confirmation.

## 8. Backend architecture and storage baseline

Inspect existing ASP.NET application, EF entities/migrations and contracts first. Add only missing data fields, projections or aggregates. Do not introduce microservices or a new parallel TimeEntry/FocusSession entity if canonical records exist. Following industry-standard Modular Monolith / Clean Architecture and feature-first style:

```text
apps/api/src/Modules/
  Focus/ (or existing TimeTracking)
    Domain/Entities, ValueObjects, Rules
    Application/Features/
      GetTimeOverview/
      GetDayAudit/
      SetTimeBudget/
      LogTime/
      CorrectTimeLog/
      ResolveOverlap/
      ReviewTimeAllocation/
    Infrastructure/Persistence, Caching, EventHandlers
    Presentation/Endpoints, Contracts
  Planning/     # calendar blocks and availability contracts
  Analytics/    # projections, period reports, heatmaps

apps/web/src/app/features/
  time-management/
    pages/overview/, day-audit/, budgets/, analytics/
    components/time-allocation-chart/, timeline/, time-log-drawer/
    data-access/
    state/
    models/
    time-management.routes.ts
  focus/        # reuse existing timer/logs/distractions
  planner/      # reuse scheduling
  reviews/      # reuse review center
```

Folders are proposed logical structure; use current solution naming and component style. Keep domain independent, application services authorize and validate, infrastructure implements persistence/caching, presentation maps DTOs. Angular feature routes lazy-loaded where consistent; reusable time components should not duplicate existing components.

### Logical records / fields
These are desired semantics, not a complete migration plan.

| Record | Key fields / responsibility |
|---|---|
| TimeCategory | id, ownerId, parentId?, name, areaId?, displayColor, isActive, version; hierarchy acyclic |
| TimeBudgetVersion | id, ownerId, category or scope, period type, target/limit, minutes, effectiveFrom/To, active days/strategy, unit/metric, version |
| ActualTimeRecord or existing TimeLog | canonicalActivityId, ownerId, sourceType/sourceId, startUtc/endUtc nullable for untimed, localDate, timezoneAtOccurrence, duration/activeSeconds, primaryCategoryId, status, source, precisionMode (interval/untimed), revision, notes |
| TimeSegment | parent source ID, startUtc/endUtc, type (active, break, paused, rest as applicable); don't duplicate persisted FocusSegments |
| TimeAttribution | source/activityId, ownerId, dimensionType/id (task, skill, goal, mission, project…), attribution mode, optional allocation slices; unique reference |
| ScheduleBlock | existing Planning source, title, start/end, zone, type, fixed/flexible, category, estimate/task refs, planVersion, status |
| EstimateRevision | existing task estimate history: initial/current estimated minutes, reason, effective change, source task/version |
| Distraction and ScreenTimeLog | source ID, owner, observation date, actual (nullable if unknown), app/category, optional interval/focus ref, source manual/import, notes |
| TimeSavingExperiment | improvement-action link, baseline range/metric/source, target, intervention, evaluation range, observed result, coverage, status; reuse ImprovementAction if equivalent |
| DayAudit/TimeReview | review period, local zone, metric snapshot, coverage, narrative, finalization/version, improvement links; reuse Review |
| TimeAllocationProjection | owner/local date/category/source version, eligible accounted interval or aggregate, projection checkpoint; rebuildable from sources |

Use UUID/existing identifiers, owner-scoped relations, UTC timestamps, optimistic version, explicit audit/correction policy, appropriate numeric types (duration integral seconds), checks for valid interval/order and nonnegative duration, unique source identity/client idempotency. Add indexes for actual interval start/end and owner/date, category/date, source/owner, active session uniqueness, budget effective ranges. Query cross-midnight intervals by overlap condition, not only start date. Validate subtype and reference ownership in application. Do not store only a precomputed total disconnected from source evidence.

### Redis and real-time

Use existing cache abstraction and PostgreSQL source of truth. Proposed keys:

```text
selfgrid:{env}:cache:user:{id}:time:overview:{localDate}:{projectionVersion}
selfgrid:{env}:cache:user:{id}:time:period:{from}:{to}:{dim}:{metricVersion}:{projectionVersion}
selfgrid:{env}:cache:user:{id}:time:budget:{version}:{period}
```

TTL starting proposal 5 minutes, jitter and stampede protection. Never store sensitive full log text in broadly shared cache. Persist active session and timer segments durably; Redis may accelerate lookup but cannot be sole source. Use event-driven invalidation/versioning after commit for all affected date ranges/areas, including old date and new date on correction. SignalR user-scoped change notice triggers refetch; no private record broadcast or timer tick event per second. Redis failure falls back to DB for noncritical data; auth follows existing secure failure rules. Outbox handling idempotent; projection lag disclosed.

### Canonical API design baseline

Map these logical routes to current API. Use typed DTOs and OpenAPI for implemented slices, authenticated owner from principal, pagination, validation Problem Details, idempotency and concurrency versions.

| Method / logical path under /api/v1 | Purpose / inputs |
|---|---|
| GET /time/overview | date, zone; daily summary and coverage |
| GET /time/day/{date} | timeline, planned vs actual, intervals, gaps, untimed reports |
| GET /time/categories | active/archived metadata |
| POST/PATCH /time/categories | name, parent/area, version; archive policy |
| GET /time/budgets | period, anchorDate |
| POST /time/budgets | category/scope, periodType, targetMinutes, kind, start, metric, expectedVersion |
| GET /time/logs | from, to, category/project/skill/task, source, cursor, limit |
| POST /time/logs | typed manual interval or duration-only log; reuse existing Focus/TimeLog create |
| PATCH /time/logs/{id} | expectedVersion, changed fields; forward linked source correction |
| POST /time/logs/{id}/resolve-overlap | explicit resolution and affected source versions |
| GET /focus/sessions/active | existing active session state |
| POST /focus/sessions | existing StartFocus |
| POST /focus/sessions/{id}/pause, resume, stop | existing transitions, version and request key |
| GET /time/analytics | from/to, period, dimension, zone; raw metrics and drilldown |
| GET /time/availability | call Planning/Profiles capacity contract, never duplicate source |
| POST /time/audits | create/save/finalize through Reviews contract |
| GET/POST /improvement-actions | existing experiment/action tracker |
| GET /analytics/contributions | existing V4 heatmap filtered by time/category/area/goal |

Example valid manual interval input (illustrative IDs):
```json
{
  "precisionMode": "Interval",
  "startUtc": "2026-12-25T14:30:00Z",
  "endUtc": "2026-12-25T15:30:00Z",
  "timezone": "Asia/Kolkata",
  "primaryCategoryId": "personal-projects",
  "projectId": "selfgrid",
  "taskId": "task-123",
  "skillIds": ["angular"],
  "notes": "Implemented dashboard filter",
  "clientId": "unique-action-key"
}
```
For this example backend calculates 60 minutes; client cannot override actual duration inconsistent with interval/segments. If source already exists, submit attribution to existing canonicalActivityId rather than another manual log. For an untimed log send precisionMode=DurationOnly, localDate, durationMinutes, category and refs; do not send invented start/end.

Example overview response (not actual user data):
```json
{
  "date": "2026-12-25",
  "timezone": "Asia/Kolkata",
  "minuteUnit": "minutes",
  "dayLength": 1440,
  "elapsedDay": 960,
  "accountedElapsed": 870,
  "unknownElapsed": 90,
  "future": 480,
  "untimedReported": 15,
  "coverage": 0.90625,
  "primaryAllocation": [
    {"categoryId": "sleep", "minutes": 480},
    {"categoryId": "work", "minutes": 360},
    {"categoryId": "other", "minutes": 30}
  ],
  "targets": [
    {"categoryId": "learning", "target": 180, "actual": null, "status": "missing"}
  ],
  "isProvisional": false,
  "projectionAsOfUtc": "2026-12-25T10:30:00Z"
}
```
Actual API naming follows project conventions. Return explicit null/missing status where no observation, not inferred zero. UI renders measured minute units, source link, as-of and coverage. Consent/private fields scoped.

## 9. Contribution graph, discipline and gamification

Keep existing overall and per-area V4 contribution heatmap. Add Time Management-specific graph metrics and filter controls:

- Daily eligible actual time in selected category/dimension.
- Actual focus minutes.
- Eligible completed planned commitments / plan adherence (only where defined; show unknown).
- Days with completed time audits (distinct qualifying finalized review activity).
- Existing contribution count and XP views, not a new arbitrary reward score.
- Optional lower-is-better screen limit attainment in a discipline view, observed days only.

Click any date to open actual timeline with filtered sources. Provide meaningful, stable metric-specific intensity thresholds and accessible legend; missing/future/rest distinguished. No fake heatmap data. Source interval spanning day boundary may split minutes for time heatmap, count original canonical activity once under V4 date policy. Do not count a day more than once simply because many time records are linked to goals. Existing XP rules grant/reverse on eligible source events using unique reward IDs. No XP for elapsed day coverage, spending hours on social media, excessive work or merely running a timer. Do not penalize planned rest or "unlogged" periods.

## 10. Reports and improvement examples

| Period | Report must include |
|---|---|
| Daily | Day timeline, planned vs actual, reserved and flexible time, gaps/coverage, untimed reports, time by category, focus interruptions, top tasks, review |
| Weekly | Actual vs weekly budgets, work/learning/project/focus breakdown, planned time fulfilled, estimate variance, screen observations and recovery, next week schedule |
| Monthly | Category allocation trend, target attainment, time spent per project/skill/area, changes from equivalent previous month, outcomes, time-saving experiment evaluation |
| Quarterly | Mission time allocation, priorities, sustained habits, goal/project outcomes, review and revised budget |
| Yearly | Total recorded and accounted time, category/skill/project trends, long-term milestones, contribution heatmap, coverage, lessons and next-year priorities |

Do not label a smaller month-to-month total as improvement without context on days, targets, coverage and outcomes. Allow per-day average over observed days as separate metric from total. Reports must include source links and local period; no hidden rounding, no fake data. Export authorized CSV or existing report mechanism with units, timezone, period and coverage, not raw sensitive notes by default.

## 11. Implementation roadmap (retrofit, not rebuild)

### Phase A — Audit and core integrity
- Map existing Focus/TimeLog/Calendar/Planner, learning/project logging and canonical activity implementation to TM-01–18.
- Identify existing timer, pause/resume, APIs and entity ownership; preserve working code.
- Implement shared categories, exact local-day interval accounting and manual untimed log distinction.
- Fix duplicates, overlaps, errors, ownership, time zones and cache invalidation. Use safe additive migrations only where necessary.

### Phase B — Daily user experience
- Build or refine overview with actual data, timeline/audit, log entry, focus links.
- Add category/time budget setup, capacity and plan integration.
- Add priority/estimation and planned-actual views by reusing canonical tasks and planner.

### Phase C — Analytics and agent
- Implement period rollups, chart drilldown, contribution filters, reminders and review.
- Add distraction and measurable experiment tracking, AI read tools and approval-based proposals.
- Link every relevant existing module to canonical activity and verify no duplicate duration or XP.

### Phase D — Verification
- Run backend unit/integration, Redis/PostgreSQL, frontend and Playwright tests.
- Test realistic Mission 90 example end-to-end with fixture data, not hardcoded real user records.
- Update requirements traceability and existing page inventory with TM page IDs, actual route/component/API, status and test evidence.
- Only mark verified after actual functional tests. No production deployment or destructive migration without authorization.

## 12. Acceptance tests / definition of done

| Test | Observable result |
|---|---|
| TM-T01 — Empty user/day | No fake chart; past elapsed unknown, future separate, CTA to log |
| TM-T02 — 24-hour accounting | Accounted + unknown elapsed + future equals actual local day length |
| TM-T03 — Midnight/DST | Cross-midnight clips accurately; DST day lengths correct, local time ambiguity resolved; sleep source unchanged |
| TM-T04 — Untimed log | Reported duration visible but not placed or counted as exact coverage |
| TM-T05 — Time budget capacity | Overcapacity and hard conflict visible; no impossible published plan without resolution |
| TM-T06 — Planner/calendar | One linked task block, move via owner, no duplicated schedule/actual time |
| TM-T07 — Focus segments | Pause/break excluded; reconnect/refresh and concurrent tabs recover exact timer; stop retry once |
| TM-T08 — Cross-module log | 60-minute project+skill session once overall, attributed to both, no duplicate record or XP |
| TM-T09 — Overlaps | Detect intervals, require primary allocation/resolution; dashboard union not sum |
| TM-T10 — Correction/date shift | Old/new daily totals, heatmap, budget and summary recompute; version conflicts handled |
| TM-T11 — Planned vs actual | Actual 45 vs planned 60 shown, unavailable observation not false 0; timer not auto-completing task |
| TM-T12 — Digital discipline | Manual screen usage respects limit; no OS tracking claim, no log unknown; overlap not added |
| TM-T13 — Time savings | Comparable 60 → 35 minutes yields 25-minute reported reduction; missing baseline no claim |
| TM-T14 — Period analytics | Daily through yearly raw metrics reconcile, partial comparisons labeled, chart drills to correct logs |
| TM-T15 — Review/target versions | Finalized review preserved, correction produces revised report, new target applies prospectively |
| TM-T16 — AI proposals | Capacity respected; stale/unauthorized approval rejected; explicit duration-only log saved without invention |
| TM-T17 — Security/failure | User isolation; Redis down safe DB fallback; AI down manual works; event retries and projections safe |
| TM-T18 — Responsive usability | Keyboard and touch, visible units/coverage, real form errors, no dead buttons, correct loading/empty states |

**Done means:** actual existing pages wired to persisted data; controls perform authorized commands; timeline, budgets, logging and reports reconcile; source and attribution preserved; real unit/integration/E2E evidence; no fabricated statistics; documentation and traceability updated. The file is a specification, not an assertion that the project has implemented or passed these tests.

## 13. Coding-agent handoff

Add this document to the existing SelfGrid repository. Read it alongside V4 and the detailed Functional Design Specification (particularly FDS-05, FDS-13, FDS-17 and FDS-18). Inspect current routes, components, EF schema, APIs and tests first. Implement the missing Time Management behavior incrementally, reusing existing modules and canonical logs. Time Management is a unified workspace spanning planning, focus, actual time audits and improvement analytics, not another independent task manager or timer.

Default decisions made for this specification: one primary allocation per timestamped interval with secondary attributions, separate duration-only reports, protected rest and capacity buffer, period-based time budgets, and proposed route/DTO naming subject to existing repository. These are consistent extensions to the previously documented project. No source code or running application was supplied for verification; exact route mapping, schema changes and acceptance test results must be determined against the existing repository.
