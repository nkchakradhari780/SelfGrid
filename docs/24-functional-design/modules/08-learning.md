# 08 — Technical learning

Requirement anchor: FR-08 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Practice and mastery tracker for Playwright, AI/ML, system design, Flutter, DSA and any custom subject. Separate study time from ability.

## Data ownership
Skill, Roadmap, RoadmapTopic, Prerequisite, Resource, Exercise, LearningSession, AssessmentResult, Revision, MasteryEvidence.

## Domain rules
Mastery transitions require user confirmation or evidence; time alone never makes proficient. Skills may overlap with project work, one canonical duration. Revision schedules effective and editable.

## Integration
Planner allocates learning time; Tasks handles exercises; Project sessions may provide evidence; Analytics scores outcomes and time; Knowledge stores notes/resources.

## Page specifications

### FDS-08.01 — Learning overview / skill library

**Suggested route:** `/learning` (adapt to existing route if equivalent).

**Layout and widgets:** Today learning minutes vs target; skill cards with mastery/topic completion, last session, next topic; weekly distribution chart, revision due, add skill.

**On load / read contract:** GET skills + period summaries: id,name,mastery counts,loggedMinutes,targetMinutes,nextTopic,revisionDue,lastPracticed; roadmap absence distinct.

**User actions → command and result:**
- CreateSkill {name,category,baseline,goalId?} → skill.
- Select skill → roadmap.
- Quick Log session or Start Practice.
- Ask AI to generate roadmap → proposal.

**Validation and side effects:** No fake progress when no roadmap; configurable priority and allocation; goals link owner.

**Page states:** No skills, target unset, revision overdue; empty chart with CTA.

**Acceptance test:** Create Playwright and AI/ML, log only Playwright; other remains unknown/zero activity as applicable.



### FDS-08.02 — Skill roadmap

**Suggested route:** `/learning/skills/:skillId` (adapt to existing route if equivalent).

**Layout and widgets:** Roadmap tree/modules/topics with prerequisite indicators, mastery chips; right next recommended topic and revision list; tabs Resources, Practice, Progress.

**On load / read contract:** GET roadmap version, topics {id,title,order,prereqs,mastery,estimatedMinutes,evidenceCount}, resources and related sessions/assessments.

**User actions → command and result:**
- Add/Edit/ReorderTopic {title,parent,module,prereqs,estimate,version} → new roadmap state.
- SetMastery {topicId,state,evidence,reason} → history.
- Create practice task or revision {dueDate}.
- Add resource {url,title,type}.

**Validation and side effects:** Reject prerequisite cycles; distinguish introduced/learning/practicing/independent/proficient/revision; AI recommendation not auto-mastery. Archive retains logs.

**Page states:** Roadmap empty generate/manual; prerequisite missing warning; stale version.

**Acceptance test:** Complete locator exercise and confirm independent mastery; progress derived from confirmed topics not hours.



### FDS-08.03 — Topic detail and practice

**Suggested route:** `/learning/topics/:topicId` (adapt to existing route if equivalent).

**Layout and widgets:** Topic objective, concept notes, resources, exercise checklist, example artifact links, prior attempts, start practice/assessment; related prerequisite breadcrumbs.

**On load / read contract:** GET topic, learning resources, exercises and attempts, mastery evidence, next revision.

**User actions → command and result:**
- StartPractice {topicId,exerciseId?} → focus session.
- SubmitExercise {exerciseId,answerOrArtifact,selfAssessment} → attempt result; AI feedback optional.
- MarkTopicLearned {evidence,mastery} → user confirmation.
- AddNote → Knowledge source.

**Validation and side effects:** Do not claim code executed unless actual tool verified; separate self-rated and objective assessment; valid attachment refs.

**Page states:** No exercise; AI unavailable manual evidence; failed attempt is learning record, not falsified pass.

**Acceptance test:** Submit code link, log evidence, see attempt and revised mastery state.



### FDS-08.04 — Learning session log

**Suggested route:** `/learning/log` (adapt to existing route if equivalent).

**Layout and widgets:** Form skill/topic, date/time, planned vs actual minutes, method (study/practice/project/revision), what learned, evidence, confidence, next action; history with date/skill filters.

**On load / read contract:** Eligible skill/topic list, task/project/focus refs, sessions(cursor,range) → duration, notes, mastery evidence, source.

**User actions → command and result:**
- LogLearningSession {skillId,topicId?,start,end,activeMinutes,method,notes,evidence,focusRef?,projectWorkRef?,clientId} → canonical record or attribution link.
- Edit/correct session {version,fields}.
- Schedule NextRevision.

**Validation and side effects:** Duration nonnegative and bounded by interval; only one underlying timer/work record duration; corrections synchronize aggregates; consent optional notes to AI.

**Page states:** Overlap prompt; empty history; pending event; invalid references.

**Acceptance test:** Link a 60-minute project session to Flutter: skill shows practice, aggregate overall only 60 min.



### FDS-08.05 — Assessments and revision

**Suggested route:** `/learning/revision` (adapt to existing route if equivalent).

**Layout and widgets:** Due/Upcoming/Completed queue, filter skill, assessment cards, recall prompt/answer, rubric score, next interval.

**On load / read contract:** GET revisions and assessment history with topic, dueDate, score source, evidence, outcome.

**User actions → command and result:**
- StartAssessment {topicId,assessmentType} → attempt; Submit {responses,selfRating,artifact} → score if deterministic rubric exists else labeled review.
- CompleteRevision {revisionId,result,nextDate} → history and next due.
- Reschedule {reason,newDate}.

**Validation and side effects:** No fabricated test score; user controls revision cadence; report missed revision separately.

**Page states:** No due reviews positive state; AI quiz unavailable use manual; answer autosave if supported.

**Acceptance test:** Attempt low score, revise and see next review date; no false proficiency.



### FDS-08.06 — Learning analytics

**Suggested route:** `/learning/analytics` (adapt to existing route if equivalent).

**Layout and widgets:** Period/filter skill, hours trend, skill distribution, topic mastery stacked bars, assessment scores, revision backlog, contribution graph and actual vs target; drilldown.

**On load / read contract:** GET learning analytics(range,skillId) → minutes, topics by mastery, attempts/scores, target versions, revision due, coverage, activityRefs.

**User actions → command and result:**
- Change period/skill, click chart → filtered session/topic history.
- Export learning report.
- Generate review → improvement proposals.

**Validation and side effects:** Report mastery numerator confirmed topics/required topics; no roadmap N/A; different rubric scores not averaged without normalization.

**Page states:** Partial period / missing evidence; stale projection label.

**Acceptance test:** Compare previous week, verify all hours and topic counts reconcile with logs.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
