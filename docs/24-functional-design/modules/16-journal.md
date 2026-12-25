# 16 — Journal, reflection and improvement

Requirement anchor: FR-16 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Record daily wins, lessons, energy and challenges; turn recurring problems into testable improvements.

## Data ownership
JournalEntry, ReflectionTemplate, ReflectionEntry, ReviewVersion, ImprovementAction (shared contract with Analytics), optional Mood/Energy values.

## Domain rules
Private by default, AI context explicit consent. Subjective mood/energy not diagnosis. Finalized reviews versioned; corrections generate revised snapshots.

## Integration
Daily/weekly/monthly reviews combine Analytics with user narrative; next actions link tasks/plans; Journal content not exposed to administration or default activity summary.

## Page specifications

### FDS-16.01 — Journal timeline

**Suggested route:** `/journal` (adapt to existing route if equivalent).

**Layout and widgets:** Calendar/date navigator, entry list by date and type, private indicator, search/tag filters, new entry, optional mood/energy trend.

**On load / read contract:** GET entries(cursor,range,tag,query) → id,date,title,safe preview,visibility,updatedAt; owner only.

**User actions → command and result:**
- NewEntry {date,type,templateId?} → editor.
- Search/filter, open entry, archive/delete.
- Export selected own entries.

**Validation and side effects:** No shared/private bodies in default general timeline; optional mood data not mandatory; deletion removes embeddings.

**Page states:** Empty journal CTA; no mood logs, no inference.

**Acceptance test:** Create private entry, verify search only owner and admin cannot read it.



### FDS-16.02 — Daily journal and reflection editor

**Suggested route:** `/journal/:date` (adapt to existing route if equivalent).

**Layout and widgets:** Prompt sections wins, challenges, what learned, gratitude, energy, tomorrow priority; optional free-text, save draft/final, consent toggle and AI summary preview.

**On load / read contract:** GET selected date entries/templates, prior draft/version, own day summary from Analytics safe fields.

**User actions → command and result:**
- SaveDraft {date,answers,body,mood?,energy?,version} → persisted draft.
- FinalizeReflection {version} → stored entry and eligible contribution if rule.
- RequestSummary {entryId,consent} → preview only; accept next action.

**Validation and side effects:** Do not auto-mark reflection complete on draft; allow skip sensitive prompts; consent scoped to entry/retrieval; no diagnosis.

**Page states:** Draft autosave or explicit save, offline unsaved indicator, conflict, AI opt-out.

**Acceptance test:** Draft not counted; finalize once, view daily review link; disable consent and AI cannot retrieve body.



### FDS-16.03 — Review center

**Suggested route:** `/reviews` (adapt to existing route if equivalent).

**Layout and widgets:** Tabs Daily/Week/Month/Quarter/Year, period selector, status draft/final/revised, planned vs actual area summary, wins/blockers, comparisons and next actions.

**On load / read contract:** GET review(period,start) with metricSnapshot, source range/coverage, reflection, AI summary if saved and improvement actions.

**User actions → command and result:**
- Create/refreshDraft {period,start} → calculated snapshot.
- SaveReflection {reviewId,answers,version}.
- Finalize {reviewId,expectedVersion} → immutable version.
- Revise after data correction → new version preserving original.

**Validation and side effects:** Aggregate raw numerator/denominator; partial periods comparable only if equal duration or labeled. Existing finalized review not silently changed by later edit.

**Page states:** No data → honest coverage; projection lag; draft incomplete; revised notice.

**Acceptance test:** Finalize week, correct learning log, dashboard updates; original review stays, revised version explains change.



### FDS-16.04 — Improvement action tracker

**Suggested route:** `/improvement` (adapt to existing route if equivalent).

**Layout and widgets:** Action list/board grouped proposed/accepted/in-progress/done/deferred; evidence, baseline, target metric, due, next review; filter life area.

**On load / read contract:** GET improvement actions(cursor,status,area) → id,problem,sourceReview,baseline,target,actionTaskId,status,outcome,dueDate,version.

**User actions → command and result:**
- CreateAction {reviewId,area,problem,baseline,target,dueDate,action} → proposed or accepted by user.
- Accept → create/link task or habit once; Reject/defer with reason.
- RecordOutcome {actionId,measuredValue,evidence,reviewDate} → evaluate.

**Validation and side effects:** Completing action distinct from improved target result. AI suggestions never assert causation from correlation; no duplicated task creation.

**Page states:** No actions; target not measurable prompt; follow-up pending.

**Acceptance test:** Accept action to schedule earlier learning; later compare target adherence and record outcome, not simply done checkbox.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
