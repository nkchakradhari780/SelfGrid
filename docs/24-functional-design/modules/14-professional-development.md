# 14 — Communication and professional development

Requirement anchor: FR-14 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Improve speaking, written English, professional communication, interviewing and confidence with deliberate practice.

## Data ownership
CommunicationExercise, PracticeSession, RubricVersion, Feedback, VocabularyItem, RecallAttempt, NetworkingGoal; Learning and Knowledge may be linked.

## Domain rules
Self-assessment, AI feedback and objective rubric scores labeled distinctly. Text-based practice supported now; do not invent speech/audio analysis. No confidence score inferred from unrelated metrics.

## Integration
Planner schedules practice; logs feed learning, overall analytics, XP and contribution graph; AI generates prompts/feedback with permission.

## Page specifications

### FDS-14.01 — Communication overview

**Suggested route:** `/communication` (adapt to existing route if equivalent).

**Layout and widgets:** Today practice target, next exercise, areas (speaking/writing/vocabulary/interviews/listening), weekly sessions, rubric trends, activity heatmap, quick practice.

**On load / read contract:** GET practice summary(range) with planned/actual minutes, completed exercises, rubric dimension scores/source, recent logs and next actions.

**User actions → command and result:**
- Set target {metric,minutes/frequency,effectiveFrom}.
- Start practice type → exercise.
- Log manual practice → form.
- Ask AI for practice plan → proposal.

**Validation and side effects:** No invented baseline, rubric averages compare same version; user chooses language and difficulty.

**Page states:** No practice history, target not set, AI unavailable manual prompts.

**Acceptance test:** Log 15-min speaking practice; Today and weekly target reflect minutes, rubric remains unknown if none.



### FDS-14.02 — Practice and exercises

**Suggested route:** `/communication/practice` (adapt to existing route if equivalent).

**Layout and widgets:** Select exercise type, difficulty, context (professional conversation, explaining code, interview, writing); prompt panel, text response, timer, evidence and self-rating.

**On load / read contract:** GET exercise definitions and recent attempts, typed AI prompt if requested, available goals.

**User actions → command and result:**
- CreatePractice {type,exerciseId?,start,end,response?,notes,selfRating,goalId?} → session.
- RequestFeedback {sessionId,consentedContent,rubricVersion} → typed feedback draft.
- SaveFeedback/NextAction → record linked follow-up task.

**Validation and side effects:** For offline speaking record self-description or transcript supplied by user; no automatic pronunciation assessment. AI feedback clearly labeled, avoid claims unsupported scoring.

**Page states:** Prompt loading, feedback provider failure preserves session; optional fields, rubric unavailable.

**Acceptance test:** Submit explanation of system design, save feedback and next action; no audio score invented.



### FDS-14.03 — Vocabulary and revision

**Suggested route:** `/communication/vocabulary` (adapt to existing route if equivalent).

**Layout and widgets:** Word cards with meaning/example, difficulty, next review; add/edit lists, quiz/recall pane, due queue.

**On load / read contract:** GET vocabulary(cursor,search,due) and recall history; source/target language.

**User actions → command and result:**
- AddWord {term,meaning,example,language,tags} → item.
- RecordRecall {wordId,result,answeredAt,nextReview} → review history.
- Edit/Archive word.

**Validation and side effects:** Normalize duplicates owner-scope; recall result based on actual answer/self-rating, not AI assumption; revision due timezone.

**Page states:** No due words, empty list, duplicate found.

**Acceptance test:** Add word, recall incorrectly, schedule revision; history and practice count update.



### FDS-14.04 — Interview and career development

**Suggested route:** `/communication/career` (adapt to existing route if equivalent).

**Layout and widgets:** Mock interview sessions with question sequence, saved answers and rubric; professional goals, networking/action list, presentation exercises.

**On load / read contract:** GET career goals from Goals, exercises/attempts, linked tasks, practice outcomes.

**User actions → command and result:**
- StartMockInterview {role,topics,difficulty} → prompt set.
- SubmitAnswer {attemptId,questionId,text} → stored answer and optional feedback.
- FinalizePractice {duration,reflection} → log.
- Create networking action → Tasks.

**Validation and side effects:** No fabricated employer outcome or personal contact; private feedback; do not claim interview success.

**Page states:** Manual interview mode if provider unavailable; abandoned draft not completed session.

**Acceptance test:** Finish mock interview, see actual answers and feedback, follow-up action in planner.



### FDS-14.05 — Communication history and improvement

**Suggested route:** `/communication/analytics` (adapt to existing route if equivalent).

**Layout and widgets:** Practice log list, filters type/date, rubric score lines per dimension, practice duration, previous vs current periods, contribution graph, improvement actions.

**On load / read contract:** GET practice sessions and analytics(range,type), rubric version, evidence and score source.

**User actions → command and result:**
- Edit log {id,version,fields} → recalculation.
- Click data point → session/evidence.
- Create improvement action from feedback; review progress.

**Validation and side effects:** No mixing subjective confidence with rubric as same metric; show missing scores; linked practice duration canonical.

**Page states:** Missing feedback, no baseline, partial period, correction in progress.

**Acceptance test:** Compare prior month using same rubric; corrected duration updates dashboard and contribution graph.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
