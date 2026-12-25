# Consistency and discipline — detailed tracking specification
Requirement: INT-06. Owner module: 07-habits.

## Scope
Digital limits; punctuality; commitments; routines; recovery after interruptions. All categories and targets are configurable per user.

## Activity entry and history
Capture commitment occurrence, planned time, actual time, limit, actual value, status, reason. Every record also has owner, source ID, occurrence date, created/updated UTC timestamps, version, source (manual/AI/import), and optional links to goals, missions, tasks and plans. Support create, edit, correction, archive/delete according to retention, search, filter, export and paginated history. Show actual versus planned and evidence where relevant.

## Workflow and rules
Use habit and task occurrences as source; do not create duplicate logs; allow deliberate rest and rescheduling; no punitive scores.
The user can log from the feature page, Today page or authorized AI tool. All routes call the same application command. A successful commit updates the unified activity projection and relevant metrics; corrections update the same source rather than creating a second activity.

## Period views
Daily: scheduled versus actual entries, outstanding commitments, notes and next action. Weekly: totals, target adherence, previous-week comparison and next-week plan. Monthly: trends, goal milestones, category breakdown, previous-month comparison and corrective actions. Quarterly/yearly: aggregate from source records and show long-term outcomes.

## Metrics
commitment adherence; punctuality; screen limit adherence; recovery after missed commitments. Show numerator, denominator, units, date range, data coverage and target version where relevant. Missing data is unknown, not failure or zero.

## Acceptance criteria
- Create a target, schedule an activity, record an actual result and verify the feature history and unified daily timeline.
- Verify weekly and monthly aggregates against source records, including period boundaries and edits.
- Retry the same command; no duplicate activity or XP. Verify cross-user isolation.
- Change target prospectively; historical adherence remains based on the original target.
- AI can propose a next action from actual evidence; significant plan changes require approval.
