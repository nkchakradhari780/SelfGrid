# 09 — Personal projects

Requirement anchor: FR-09 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Manage real side projects from idea to release, work regularly and track learning and outcomes without duplicating tasks or time.

## Data ownership
Project, Idea, Phase, Milestone, Deliverable, Release, Risk, Decision, WorkSession, ProjectTargetVersion, Review; Tasks owns task records, Finance owns transactions.

## Domain rules
Lifecycle idea/research/planned/active/testing/launched/maintenance/completed/paused/archived. Verified deliverable separate from task done. Project hours from canonical sessions; progress from accepted milestone weights.

## Integration
Projects link goals, skills, tasks, time and money; Today must surface scheduled project work; contributions, XP and reviews aggregate same records.

## Page specifications

### FDS-09.01 — Portfolio and idea inbox

**Suggested route:** `/projects` (adapt to existing route if equivalent).

**Layout and widgets:** Cards per project with stage/status, milestone, weekly hours, due date and blocker; idea list/active/paused/archive, add project or idea, filter.

**On load / read contract:** GET projects/ideas(cursor,status,category) → id,name,stage,priority,targetDate,acceptedMilestoneWeight,totalWeight,weeklyMinutes,nextAction,budget summary permitted.

**User actions → command and result:**
- CaptureIdea {title,problem,audience,benefit,effort,risk,notes} → idea.
- PromoteIdea {id,scope,goalIds} → project retaining provenance.
- Pause/resume/archive {id,reason,version}.

**Validation and side effects:** No invented progress; when no milestones show setup, not 100%; preserve ideas; warn capacity if many active projects.

**Page states:** No project cards CTA; blocked next action; archived filter.

**Acceptance test:** Promote SelfGrid idea and retain original notes; archived project remains in old reports.



### FDS-09.02 — Project setup and overview

**Suggested route:** `/projects/:projectId` (adapt to existing route if equivalent).

**Layout and widgets:** Header status and phase, progress, next milestone, time budget, links; tabs roadmap, board, work logs, deliverables, risks/decisions, finance, reviews.

**On load / read contract:** GET project detail with scope, stack, repository/demo links, dates, versions, goals, milestone summary, active tasks and metrics.

**User actions → command and result:**
- EditProject {name,scope,category,stack,links,start,target,priority,weeklyTarget,version} → updated overview.
- SetTimeTarget {period,value,effectiveFrom} → version.
- Add repository/issue/demo/manual link.
- ChangeLifecycle {stage,evidence,version}.

**Validation and side effects:** Validate URL and dates, never auto-fetch private repo; no automatic deploy/commits. Launch requires evidence if configured; time target changes future only.

**Page states:** No roadmap, no link, target unset, stale edit.

**Acceptance test:** Set 5h/week project target and see on Today planner; status launch only after user records release.



### FDS-09.03 — Roadmap and milestones

**Suggested route:** `/projects/:projectId/roadmap` (adapt to existing route if equivalent).

**Layout and widgets:** Phase timeline or sequential roadmap; milestone target, criteria, weight, dependencies, deliverable evidence; backlog summary.

**On load / read contract:** GET phases/milestones with status, dates, weights, dependencies, evidence, related task IDs.

**User actions → command and result:**
- CreatePhase/Milestone {title,dates,criteria,weight,dependencies}.
- Link/create task via Tasks module.
- AcceptDeliverable {id,evidence,version} → acceptance.
- CompleteMilestone {evidence,version} → recalc.

**Validation and side effects:** No parallel task database, no dependency cycles. Milestone may remain incomplete even if tasks completed; acceptance evidence required.

**Page states:** No milestone CTA; delayed linked task; conflict versions.

**Acceptance test:** Add 40% weighted milestone, verify acceptance updates project progress and goal link once.



### FDS-09.04 — Project board and work backlog

**Suggested route:** `/projects/:projectId/board` (adapt to existing route if equivalent).

**Layout and widgets:** Filtered task board, epics/milestone filter, backlog/scheduled toggle, priorities, drag/drop, quick add with project preset.

**On load / read contract:** GET Tasks with projectId + milestone filter, same DTO and status columns as general Tasks.

**User actions → command and result:**
- CreateTask {projectId,milestoneId,title,...} → canonical task.
- Drag status → Tasks transition; complete uses completion command.
- Move between milestone → validated project link.

**Validation and side effects:** All task changes visible in global Tasks; project removal does not delete unrelated linked task; ownership check.

**Page states:** No backlog, blocked move, save fail rollback.

**Acceptance test:** Move card to Done; Today list, project and XP ledger reconcile.



### FDS-09.05 — Project work log and time tracker

**Suggested route:** `/projects/:projectId/logs` (adapt to existing route if equivalent).

**Layout and widgets:** Start/pause/resume timer, manual log form, activity type chips, work summary, evidence, linked skill/task, blockers/next action; daily timeline and weekly actual vs target.

**On load / read contract:** GET work sessions(range,cursor), active Focus session, project targets, task/milestone choices, skills.

**User actions → command and result:**
- StartFocus {projectId,taskId?} → canonical timer.
- SaveWorkSession {projectId,taskId?,start,end,activeMinutes,type,summary,evidence,skillIds,blocker,nextAction,focusRef?,clientId} → log or attribution.
- Edit/reverse session → recalculations.

**Validation and side effects:** One source duration per underlying activity; overlap checks; project time counts even if task not done; skills practice not automatically mastery.

**Page states:** No sessions, running timer recovery, overlap dialog, offline/failed save.

**Acceptance test:** Log 60-minute project work with Flutter link and retry; overall minutes 60 and one eligible contribution.



### FDS-09.06 — Deliverables, releases and risks

**Suggested route:** `/projects/:projectId/delivery` (adapt to existing route if equivalent).

**Layout and widgets:** Tabs deliverable checklist and verification evidence, release timeline with version/changelog/demo, risk and decision registers with severity/status/owner notes.

**On load / read contract:** GET deliverables, releases, risks/decisions, linked milestones; no external deployment state unless authorized data.

**User actions → command and result:**
- AddDeliverable {name,criteria,milestoneId,artifactRef} → pending.
- Verify {id,evidence,outcome} → verified/needs changes.
- RecordRelease {version,date,url,changelog,testEvidence,rollbackNotes} → release.
- Add/resolve risk {description,impact,mitigation,status}.

**Validation and side effects:** No actual code deployment. Distinguish manually reported and externally verified; version unique per project. Risks do not expose private third-party data.

**Page states:** No releases, missing evidence, invalid URL, duplicate version.

**Acceptance test:** Release recorded with evidence; milestone can be accepted and completed; old release still visible.



### FDS-09.07 — Project finance and performance

**Suggested route:** `/projects/:projectId/analytics` (adapt to existing route if equivalent).

**Layout and widgets:** Period tabs day/week/month/year, time/target, milestones/deliverables, activity heatmap, planned vs actual costs and revenue; review/continue-pause decisions.

**On load / read contract:** GET project analytics and Finance authorized tagged transactions/budget, work logs, reviews, trends and coverage.

**User actions → command and result:**
- Log expense → Finance form prefilled projectId.
- Open transactions filtered by project.
- Generate project review {period} → draft.
- Accept improvement action → linked task/plan.

**Validation and side effects:** Financial transactions recorded once, no fake profitability; costs in currency groups, cash flow not accounting profit; no executing payments.

**Page states:** Budget unset, no recorded revenue, no comparison data; AI disabled manual review.

**Acceptance test:** Log hosting expense in Finance once, project shows it, personal totals count once; review next action persists.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
