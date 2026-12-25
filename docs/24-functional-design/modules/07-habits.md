# 07 — Habits, discipline and consistency

Requirement anchor: FR-07 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Track actual adherence to recurring commitments and support recovery instead of punishing missed days.

## Data ownership
HabitDefinition, HabitScheduleVersion, HabitOccurrence, HabitLog, PauseInterval; target/version references; consistency derived in Analytics.

## Domain rules
Statuses pending/completed/partial/missed/skipped/excused/rest/paused/unlogged distinguished. Past unlogged not automatically completed or counted as observed; show coverage. Streak advances only on eligible completion; rest neither extends nor breaks.

## Integration
Today and Calendar use occurrences; daily/monthly logs feed Analytics and contribution graph; digital discipline can link manual Focus screen-time records.

## Page specifications

### FDS-07.01 — Habit Today

**Suggested route:** `/habits` (adapt to existing route if equivalent).

**Layout and widgets:** Date navigation, grouped morning/day/evening cards with boolean check, counter or duration input, target/actual, streak and notes; rest/skip menu.

**On load / read contract:** GET habit occurrences(date) → habitId,occurrenceId,label,unit,target,actual,status,scheduledTime,version,streak.

**User actions → command and result:**
- CheckIn {occurrenceId,value,notes,version,clientId} → saved occurrence and status.
- Increment numeric value → server updates actual, threshold.
- MarkSkip/Excuse {reason} → status per policy.
- Undo/edit check-in → correction with XP reconciliation.

**Validation and side effects:** One occurrence per schedule slot; cumulative value updates idempotently; valid nonnegative actuals; preserve target at occurrence; scheduled future not complete by default.

**Page states:** No due habits, rest day, unknown/pending data, correction conflict.

**Acceptance test:** Track reading 8/10 pages partial then 10/10 complete; one activity/XP; rest excluded.



### FDS-07.02 — Create/edit habit and routine

**Suggested route:** `/habits/new` (adapt to existing route if equivalent).

**Layout and widgets:** Title/area, type (yes/no, count, duration, limit), target/unit/direction, frequency/days/windows, rest and reminder settings, progressive targets; recurrence preview.

**On load / read contract:** GET life areas, available target units and current schedule version (edit).

**User actions → command and result:**
- SaveHabit {name,areaId,trackingType,target,unit,direction,rule,zone,reminder,validFrom} → habit and schedule preview.
- PauseHabit {start,end?,reason} → future occurrences neutral.
- Archive → retain logs.

**Validation and side effects:** Reject invalid target types, dates or schedule; lower-is-better screen limit uses threshold not negative XP; target changes prospective.

**Page states:** Overlapping windows warning; empty schedule; no notifications permission fallback.

**Acceptance test:** Create Tue/Thu habit, pause one week, then resume with history preserved.



### FDS-07.03 — Habit detail, log and trends

**Suggested route:** `/habits/:habitId` (adapt to existing route if equivalent).

**Layout and widgets:** Header progress/streak/current target; calendar heatmap, actual-vs-target trend, scheduled occurrence history table, filters status/date, edit log.

**On load / read contract:** GET habit with target versions, history cursor, range summary: eligible, completed, partial, missed, rest, unknown, coverage, streak.

**User actions → command and result:**
- Click day → view occurrence and edit historical log.
- Set future target → version.
- Export own history.
- Open linked discipline/learning records.

**Validation and side effects:** Aggregate denominators using scheduled eligible occurrences; target changes retain historical target; past correction recomputes affected streak.

**Page states:** All rest/no data explicitly N/A; zero eligible not 0%; delayed analytics indicator.

**Acceptance test:** On completed Mon, rest Tue, completed Wed, streak=2; correction Mon recomputes stats.



### FDS-07.04 — Discipline and consistency center

**Suggested route:** `/discipline` (adapt to existing route if equivalent).

**Layout and widgets:** Commitment adherence by area, punctuality, digital discipline limit, missed/recovered trend, heatmap, recent commitments and recovery suggestions.

**On load / read contract:** GET consistency(range,area) → eligible/observed/completed/excused/missed/pending, coverage, punctuality, recovery; screen-time logs with limit version.

**User actions → command and result:**
- Set personal commitments → create eligible task/habit, not duplicate discipline entity.
- Log screen time → Focus source form.
- Review missed commitment → add reason or recovery action.
- Open date graph → source activity list.

**Validation and side effects:** Never call user undisciplined based on absence of data; separate outcome and reporting coverage; define punctuality tolerance; no device-wide automatic tracking.

**Page states:** Missing manual logs labeled; neutral rest; no target setup link.

**Acceptance test:** One missed then next eligible completed increments recovery; same habit/task appears once in overall contributions.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
