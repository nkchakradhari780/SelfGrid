# 13 — Focus, productivity and time tracking

Requirement anchor: FR-13 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Track actual focused work and digital discipline, not simply time spent logged in to app.

## Data ownership
FocusSession, FocusSegment, TimeLog, DistractionLog, ScreenTimeLog; Task/Project/Learning links; canonical duration identity.

## Domain rules
Timer persisted with UTC start/pause/stop segments; client renders elapsed, backend computes active duration. At most one active counted session/user unless supported overlap policy. Web cannot monitor OS-wide usage.

## Integration
Today, Tasks, Learning, Projects use common focus service; Calendar planned blocks separate; Analytics calculates actual time and attribution.

## Page specifications

### FDS-13.01 — Focus timer

**Suggested route:** `/focus` (adapt to existing route if equivalent).

**Layout and widgets:** Large timer, mode Pomodoro/custom stopwatch, task/project/skill selector, planned minutes, start/pause/resume/stop; optional break countdown and distraction log.

**On load / read contract:** GET active focus session(state,startedAt,segments,serverNow,linkedRefs,version), timer preference, eligible task/skill/project options.

**User actions → command and result:**
- StartFocus {mode,plannedMinutes,taskId?,projectId?,skillId?,clientId} → session.
- Pause/Resume {id,version} → segment state.
- Stop {id,summary,outcome,version} → finalized active minutes and linked log/attribution.
- Discard with reason → not counted.

**Validation and side effects:** Only persisted active segments count; refresh/reconnect reconstruct from timestamps; break excluded; duplicate start returns current session/conflict; never auto-complete task solely timer done.

**Page states:** Active timer resumes after refresh; connection loss shows uncertain state; stopped session summary; no target.

**Acceptance test:** Start 25 min, pause 5, resume and stop; actual excludes pause, refresh preserves running state.



### FDS-13.02 — Time logs and time allocation

**Suggested route:** `/focus/logs` (adapt to existing route if equivalent).

**Layout and widgets:** Day timeline planned vs actual, manual session editor, list with area/project/task labels, overlapping interval warning, weekly distribution.

**On load / read contract:** GET time logs(range,cursor) with canonical ID, start/end, active duration, attribution, linked refs and version.

**User actions → command and result:**
- AddManualLog {start,end,activeMinutes,areaId,links,notes,clientId} → validated source.
- Edit/correct/delete → owning source if linked; recompute totals.
- ResolveOverlap {choice} → explicit merge/split or noncounted marker.

**Validation and side effects:** Do not create second duration record for same focus/project/learning activity; overall time union of overlapping intervals or explicit canonical allocation; per-area primary/split rules.

**Page states:** No logs; overlap wizard; source detail unavailable; lag.

**Acceptance test:** Record overlapping project and learning intervals; overall count does not exceed actual union.



### FDS-13.03 — Distractions and screen time

**Suggested route:** `/focus/distractions` (adapt to existing route if equivalent).

**Layout and widgets:** Manual screen-time form by app/category/date/duration, distraction reasons, limit adherence graph and replacement activity suggestions.

**On load / read contract:** GET screen-time logs and limit versions; distraction entries with linked focus session; planned user-defined categories.

**User actions → command and result:**
- LogScreenTime {appCategory,date,minutes,source=manual,notes} → record.
- AddDistraction {focusSessionId?,type,notes,duration?} → event.
- SetLimit {category,minutes,effectiveFrom} → target version.

**Validation and side effects:** No OS permissions claimed. Do not infer usage from absence of log; lower-is-better limits compare actual if observed; no reward for falsely reporting zero.

**Page states:** No log = unknown; no limit setup; optional import unsupported label.

**Acceptance test:** Log 20 min Instagram vs 30 min limit; graph displays 20 and achieved only for observed day.



### FDS-13.04 — Productivity analytics

**Suggested route:** `/focus/analytics` (adapt to existing route if equivalent).

**Layout and widgets:** Period selector, focus minutes vs planned, priority tasks completed, time blocks used, distraction trends, contribution heatmap and review next steps.

**On load / read contract:** GET productivity summary(range,area) from actual time logs, tasks and planned blocks, coverage and source filters.

**User actions → command and result:**
- Select period/range, drill to time logs/tasks, create improvement action.
- Export report.

**Validation and side effects:** Priority completion counts eligible tasks; time invested not proof of productivity quality; comparisons same elapsed range; no arbitrary score unless transparent index.

**Page states:** No planned duration N/A; no prior period; stale.

**Acceptance test:** Compare week totals with focus/session logs; planner planned minutes not added to actual.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
