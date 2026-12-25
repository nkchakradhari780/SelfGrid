# Metric dictionary and integrated acceptance scenarios

## Metric meanings (align with V4)
| Metric | Definition | Source / caveat |
|---|---|---|
| Daily planned minutes | Union/sum nonoverlapping planned blocks | Planning; not actual time |
| Actual focused minutes | Active segments, exclude breaks, canonical overlap union | Focus/linked sessions |
| Task completion | Completed eligible due tasks / eligible due tasks | Tasks, period includes due date; canceled excluded; skipped eligible not completed |
| Priority completion | Same, filtered by defined priority | Tasks |
| On-time completion | Eligible completed tasks on/before due / completed tasks with due | Tasks; separate completion-rate metric |
| Habit adherence | Completed eligible occurrences / eligible occurrences | Habits; past unlogged separate coverage, future/pending/rest/excused/paused excluded; skipped eligible non-completion |
| Observation coverage | Observed eligible occurrences / eligible occurrences with elapsed reporting window | Habits/targeted logs; show separately |
| Habit streak | Consecutive eligible completed occurrences | Rest does not break/advance; unknown not assumed completed; correction recompute |
| Recovery | Misses followed by completed next eligible occurrence / misses with next eligible occurrence | Discipline |
| Punctuality | Executed eligible scheduled commitments within configured tolerance / observed eligible commitments | No observed start → missing |
| Learning time | Canonically attributed actual minutes | Learning, project/focus links; area attribution may overlap, overall union |
| Mastery | Confirmed mastered required topics / required topics | Roadmap version, evidence; no roadmap N/A |
| Assessment | Measured rubric/test values by compatible version | Do not average unrelated scales |
| Communication practice | Completed sessions and actual minutes | Self-rating separately from scored rubric |
| Reading | Pages read per session and distinct covered pages separately | Repeat pages remain in activity, not new coverage |
| Project progress | Accepted milestone weights / applicable total weights | Scope version; tasks completed distinct |
| Income/expense | Sum matching actual transactions by currency | Transfers and forecasts excluded |
| Budget used | Actual category expenses / configured category budget | 0/no budget N/A or explicit rule |
| Savings rate | (income - expenses)/income when positive | Same currency and period, transfers excluded |
| Net worth | Recorded asset values minus recorded liabilities | Date of valuations and coverage; not market prediction |
| Fitness | Completed eligible workout occurrences; duration separately | Wellness only, recovery days neutral |
| Sleep | Actual duration from start/end, wake-date attribution | Mean over observed nights, report missing nights |
| XP | Sum signed eligible ledger delta | Separate earned and reversed, no duplicate |
| Contribution count | Distinct eligible canonical activity IDs by local date/dimension | Overall distinct union, not sum areas |
| Activity streak | Consecutive local days with at least one eligible activity | Different from habit streak; rest status separately shown |
| Improvement outcome | Follow-up measured metric vs baseline/target | Do not infer causal success |
| Optional overall index | Weighted normalized attainment using only observed metrics; threshold coverage | V4 INT-13, explicit weights and formula version; opt-in |

Time-defined metric units always minutes/hours formatting; finance currency values not normalized unless user opts into defined index. Targets have effective date, versions and scope; no retroactive rewrite. A historical report uses target in effect for each occurrence. Month/year totals recompute numerator and denominator across records, not average of percentages. Period comparisons use equal elapsed windows or visibly marked unequal partial periods. Chart/table labels state unit, range and coverage.

## Example A — Mission 90 planning from actual constraints
Illustrative test setup, not Nitin's actual logs. Profile: Asia/Kolkata, work 10:00–19:00, commuting and house chores supplied through onboarding; daily learning aspiration 180 minutes, fitness 30 minutes; communication and reading conservative user-defined targets. Provide actual availability, not guess. Agent retrieves profile, fixed blocks, existing plan and goal priorities; produce time-block preview with conflicts and capacity. User edits/approves; publish one plan version. Today shows scheduled tasks/habits. Calendar renders same block IDs. Set new commute exception, request replan; next version differs only future uncompleted items. Verify prior plan remains and historical metrics reconcile.

## Example B — One activity across features
Synthetic seed:
- Work session W1 at 20:00–21:00 local, actual 60 minutes, personal project Uptrail, linked Flutter skill and project task T1.
- Record reading R1 10 pages in 15 minutes with linked reading habit H1.
- Expense F1 INR 120 groceries (manual).
- Communication C1 15 minutes, no rubric score supplied.
- Workout X1 30 minutes linked fitness habit.
- Complete T1 after work and finalize evening reflection J1.

1. Projects reads W1, learning view shows linked practical session 60 minutes, canonical overall focus duration W1=60, not 120. Other nonoverlapping recorded durations sum per explicit rules; expense adds no minutes.
2. Task T1 is separate completion state, not automatic additional work duration. Decide XP rule canonical reward and apply once for qualifying event. Habit completion H1 references R1; do not count same reading contribution twice. Same for X1/fitness habit.
3. Unified timeline includes safe source summaries; only one source per actual session. Separate task completion and journal finalization may qualify according to rules.
4. Contribution graph overall counts distinct eligible activity IDs, filtered Flutter and Uptrail both include W1 once. Technical and projects view may both show 60 minutes as attribution; explicitly label overlap; overall minutes not sum.
5. Finance monthly expense increases INR 120 once. XP must not incentivize spending; finance graph counts recording/review per configured rule.
6. Review compares actual technical 60 with target 180; 120 minutes remaining if same day still open, not automatically missed.
7. Correct W1 to 45 minutes. Source version increments; feature/overall totals converge to 45; contribution count unchanged unless eligibility changed; affected XP recomputed only per rule. If day changes, move heatmap cell.
8. Reopen T1; reverse eligible completion reward once, project work evidence remains until independently corrected. Finalized review snapshot preserved; revised review available.

## Example C — Weekly and monthly review
Create 7-day and full month test fixtures with known completed, partial, rest, missing and skipped habits. For eligible elapsed 5 commitments with 3 completed, 1 skipped, 1 unlogged: adherence policy per V4 uses eligible denominator; 3/5=60%, coverage 4/5=80%, show unknown and no assertion why missing. If alternative approved metric excludes unknown, label observed adherence separately (3/4). Planned rest excluded. Review stores raw values, range and target version. User accepts one improvement action; one task appears in next week. At follow-up record result even if no improvement. Changing target next month must not alter prior review.

## Example D — Finance transfer consistency
Synthetic same-currency cash and bank accounts. Income 12000, expenses 2500, transfer 1000 between accounts. Actual income 12000, expense 2500, cash flow 9500; transfer excluded. Savings rate 79.17% from recorded data only, not a recommendation. Balance movement exactly offset between accounts; net worth unchanged by transfer. Log a project expense separately with project reference; project report uses same record and overall expense includes it once. No actual payment.

## Example E — Failure and privacy
During Redis outage manual feature read falls back to DB; critical authentication validates authoritative session or fails closed. During AI outage planner and all logs work manually. During worker outage successful source changes persist, UI shows pending projection; worker retry catches up once. User A's ID supplied by user B yields denied/unavailable and no metadata leakage. Disable journal/finance AI access and try prompt injection via uploaded note: tool gate denies, not simply prompt response. 
