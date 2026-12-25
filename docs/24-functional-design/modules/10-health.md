# 10 — Health, fitness and lifestyle

Requirement anchor: FR-10 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Support user-defined wellness tracking and everyday independent living; no medical diagnosis or restrictive dieting.

## Data ownership
WorkoutPlan, Exercise, WorkoutSession, SleepLog, MealPlan, MealLog, WaterLog, GroceryList; household tasks and time blocks held in Tasks/Planning.

## Domain rules
Wellness records optional and private. No extreme targets, punitive XP or diagnoses. Sleep crossing midnight attributed to wake date; water/meals recorded as neutral activity, not psychological/health score.

## Integration
Habits references fitness/routine occurrences, Planner reserves capacity, Calendar schedules, Finance records grocery expenses, Analytics summarizes with user consent.

## Page specifications

### FDS-10.01 — Wellness overview

**Suggested route:** `/health` (adapt to existing route if equivalent).

**Layout and widgets:** Date/period selector; workout plan/today, sleep trend, meals/water log, household schedule; quick log cards and missing data states.

**On load / read contract:** GET health summary(range) → workout eligible/completed, sleep duration averages with coverage, meal planning logs, water actual/target if configured, linked routines.

**User actions → command and result:**
- Click Log workout/sleep/meal/water → appropriate forms.
- Set optional target → version via Profiles/Health.
- Open household task or schedule.

**Validation and side effects:** No composite health diagnosis or default calorie restriction. Units explicit; missing not zero.

**Page states:** No logs; optional hide widget; no target set; privacy mode.

**Acceptance test:** Log sleep and workout; only selected date and authorized user data shown.



### FDS-10.02 — Workout plans and sessions

**Suggested route:** `/health/fitness` (adapt to existing route if equivalent).

**Layout and widgets:** Plan list and weekly calendar, exercise rows sets/reps/load/duration, selected workout detail and log editor; history with rest days.

**On load / read contract:** GET workout plans, sessions, exercises, recurrence/linked habit and target versions.

**User actions → command and result:**
- CreateWorkoutPlan {name,exercises[],days,estimatedMinutes} → plan.
- LogWorkout {planId?,date,start,end,exercises[{id,sets,reps,load,unit,duration}],notes,clientId} → session.
- Replace exercise or rest day → plan version.

**Validation and side effects:** Positive quantities with safe bounds, no medically prescribed recommendations; rest allowed; link same workout log to habit not duplicate contribution.

**Page states:** No plan manual activity; skipped/rest; incomplete workout; correction.

**Acceptance test:** Log 30-minute physical fitness and linked habit; one canonical eligible activity, historical plan remains.



### FDS-10.03 — Sleep and recovery

**Suggested route:** `/health/sleep` (adapt to existing route if equivalent).

**Layout and widgets:** Bed/wake time form, optional subjective quality/notes, week/month duration bars, wake-date log list, configurable target.

**On load / read contract:** GET sleep records with start/end UTC, zone, wakeDate,duration,quality,notes,target version; aggregate coverage.

**User actions → command and result:**
- LogSleep {bedtime,wakeTime,timezone,quality?,notes} → calculated duration.
- Correct record/version.
- Mark planned rest or recovery → schedule/target settings.

**Validation and side effects:** Validate wake after bed, DST and overnight; allow unusual duration with confirmation rather than infer medical condition; no forced targets.

**Page states:** Unknown days blank, conflicting overlap warning; unavailable averages.

**Acceptance test:** Log 23:00 to 07:00, correct eight-hour duration for non-DST date and wake-day attribution.



### FDS-10.04 — Meals, water and groceries

**Suggested route:** `/health/nutrition` (adapt to existing route if equivalent).

**Layout and widgets:** Meal planner day view with breakfast/lunch/dinner/custom, optional meal notes; water count unit, groceries checklist, shopping planning.

**On load / read contract:** GET meal plans/logs, water entries with unit/target, grocery items and dates; linked tasks.

**User actions → command and result:**
- PlanMeal {date,mealType,description} → planned item.
- LogMeal {plannedId?,date,type,description,notes} → actual record.
- LogWater {amount,unit,time,clientId} → total; correct as needed.
- Add/check GroceryItem; create shopping task via Tasks.

**Validation and side effects:** Planned != eaten; no restriction mandates, avoid net calorie targets; water units convert explicit; expense only via Finance if user logs.

**Page states:** No meal plan; water target absent; empty grocery list; pending save.

**Acceptance test:** Plan meal then log actual; grocery completion does not invent expense.



### FDS-10.05 — Lifestyle routines and wellness history

**Suggested route:** `/health/lifestyle` (adapt to existing route if equivalent).

**Layout and widgets:** Work/commute/cooking/chores linked timeline, routine checklist, weekly review and lifestyle logs; link to Availability to edit schedule.

**On load / read contract:** GET schedule blocks and source tasks/habits, wellness records(range), relevant coverage and activity refs.

**User actions → command and result:**
- Schedule chore → canonical task/block.
- Log actual duration → Focus/source.
- Review routine and accept suggested change → plan proposal.
- Filter/export own wellness history.

**Validation and side effects:** No extra duration or duplicate habit record; health privacy controls; allow recovery and schedule flexibility.

**Page states:** No schedule, missing measurements, AI unavailable manual routine.

**Acceptance test:** Change cooking window and replan future day without affecting past logs.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
