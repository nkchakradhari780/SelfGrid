# 04 — Life areas, goals and milestones

Requirement anchor: FR-04 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Connect everyday commitments to meaningful measurable outcomes; avoid arbitrary percentage bars.

## Data ownership
Goal, GoalMetric, GoalMilestone, GoalDependency, GoalProgressLog; LifeArea from Profiles, plan and task links references.

## Domain rules
Goal hierarchy acyclic, target and weight versioned, status transitions audited; progress from measured records or accepted manual evidence; cap display but show overachievement if relevant.

## Integration
Planning derives objectives, Tasks/Learning/Projects/Finance supply evidence, Analytics calculates progress and AI proposes adjustments.

## Page specifications

### FDS-04.01 — Goal portfolio

**Suggested route:** `/goals` (adapt to existing route if equivalent).

**Layout and widgets:** Header add goal; filter life area, horizon, status, priority; card/list view with target, current, deadline, next milestone; active/paused/completed/archive tabs.

**On load / read contract:** GET goals with status, area, query, sort, pagination → id,title,area,metric,current,target,progress,deadline,status,nextMilestone,coverage.

**User actions → command and result:**
- CreateGoal → editor.
- Quick status pause/resume/archive with reason → updated card.
- Click goal → detail; toggle view saved locally.

**Validation and side effects:** Hide archived default; no denominator for qualitative goal without rubric; aggregate only comparable metrics.

**Page states:** No goals CTA examples; overdue label not auto-fail; loading/error per list.

**Acceptance test:** Add learning target and see correct initial progress and filters; archived retains history.



### FDS-04.02 — Create/edit goal

**Suggested route:** `/goals/new` (adapt to existing route if equivalent).

**Layout and widgets:** Form: title, area, reason, SMART outcome, metric type/unit/baseline/target, horizon, dates, priority, dependencies, optional milestones; live summary.

**On load / read contract:** GET areas, available metrics, eligible parent goals and related records; for edit goal detail/version.

**User actions → command and result:**
- SaveGoal {title,areaId,description,metric,baseline,target,startDate,dueDate,parentId?,dependencies[],milestones[],version?} → goal detail.
- Generate with AI → proposal preview, editable before save.

**Validation and side effects:** Require title and valid date range; metrics positive or explicit direction/rubric; reject self/cycles; milestone weights nonnegative and total defined; effective-date target changes.

**Page states:** Inline invalid dependency/target; dirty guard; save conflict preserves draft.

**Acceptance test:** Reject cycle, create valid SMART goal, change future target without modifying old report.



### FDS-04.03 — Goal detail and milestones

**Suggested route:** `/goals/:goalId` (adapt to existing route if equivalent).

**Layout and widgets:** Header target progress, status, deadline; tabs Overview/Milestones/Linked work/History; metric trend, milestone checklist with evidence, linked plan/tasks/skills/projects.

**On load / read contract:** GET goal detail with metric versions, milestone status/evidence, progressLogs, next steps and linked IDs; backend-calculated progress.

**User actions → command and result:**
- AddMilestone {title,dueDate,weight,criteria} → milestone.
- AcceptMilestone {id,evidence,version} → status and goal recalc.
- Link existing task/skill/project → validated reference.
- LogManualProgress {metricValue,date,evidence} → history record.
- Complete/pause/archive → confirmation and lifecycle change.

**Validation and side effects:** Milestone completion is not necessarily task completion; unmet acceptance remains pending. No duplicate milestone XP; dependencies and progress rule explicit.

**Page states:** No evidence yet → unknown or zero only if measured; missing linked item safe; stale status refresh.

**Acceptance test:** Complete a weighted milestone and verify percentage; retry once; goal timeline, mission and analytics refresh.



### FDS-04.04 — Goal review and life vision

**Suggested route:** `/goals/review` (adapt to existing route if equivalent).

**Layout and widgets:** Life vision text, long-term/yearly/quarterly hierarchy tree, area comparison, goals needing attention; review panel with keep/revise/pause.

**On load / read contract:** GET vision, goal hierarchy, progress summaries and period trend; review history.

**User actions → command and result:**
- SaveVision {text,version} → private vision.
- GenerateGoalReview {period} → draft with evidence and next actions.
- Accept proposed targets/change → versioned plan/goal updates.

**Validation and side effects:** No moral judgments; do not auto pausing based on inactivity; review preserves past target versions.

**Page states:** No long-term goals setup; partial data warning; AI unavailable manual review.

**Acceptance test:** Review an overdue goal, accept new target effective future date, old review unchanged.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
