# SelfGrid — Avoidance, Disruptions and Performance Impact
## Detailed functional design and engineering specification

**Revision:** 1.0  
**Requirement IDs:** AIP-01–AIP-22  
**Suggested file location:** docs/24-functional-design/extensions/avoidance-disruption-xp-impact.md  
**Scope:** Existing responsive web app, all 20 modules, Time Management and Daily/Weekly Scheduling extensions.

## 1. Product vision and compatibility

SelfGrid must track not only what a user intended to do and accomplished, but also what they intend to avoid, what unexpectedly disrupted a plan, what it affected and how to recover. Create an **Avoidance & Impact** workspace (preferably inside Discipline) with two separate concepts:

- **Avoid list / anti-habits:** specific voluntary boundaries, e.g., avoid unplanned reel scrolling during a planned learning block, or limit discretionary social media to a chosen duration.
- **Disruption log:** any observed event that affected schedule, task, goal, learning, personal project or time budget. Includes both avoidable actions and unavoidable interruptions. Reporting a problem does not automatically mean a rule breach.

Add optional negative XP/performance deductions for confirmed violations of explicitly enabled user-defined rules. Keep gross earned XP, applied impact deductions and net XP separately visible. Negative XP is gamification, not health, character or personal-worth rating, money or punishment.

Extends prior FR-07/12/13/16/17/19, INT-05/06/11/12/13, CG-01–10; FDS-07/12/13/16/17/19; TM-11/12/14–16 and scheduling SCH-12–16. Earlier ordinary habit tracking did not charge negative XP and discouraged punitive scoring. That remains the default. This is an explicit, targeted extension: an opt-in versioned deduction policy only for confirmed eligible avoidable breaches. No deductions for missing/failing ordinary tasks, unobserved data, rest, sleep amount, eating, health, illness, disability, emergencies, family responsibilities, unavoidable work/commute changes, or intentional leisure. Track those disruptions neutrally and adjust plans. If the user reports scrolling late at night, assess only an explicitly enabled discretionary screen-use rule with sufficient evidence, never penalize sleep/health or recovery itself. No unsafe diet, exercise, sleep restriction or medical directives in rules or recovery suggestions.

No public negative ranking, shaming, money penalties, covert tracking or device-wide monitoring. Use manual or authorized existing records. A user may keep neutral tracking while declining XP deductions. Deduction default proposal is bounded against positive XP from the same local day only; no debit from earlier days or carried debt. Preserve historical rule versions and append ledger corrections. These defaults need to be mapped to existing XP architecture rather than build a new balance.

## 2. Functional requirements

| ID | Requirement | Observable outcome |
|---|---|---|
| AIP-01 | Avoid list | Create explicit do-not-do or limit commitments |
| AIP-02 | Recurrence | Daily/weekly/window occurrences, pauses and exceptions |
| AIP-03 | Rule types | Avoid entirely, upper limit, protected window, confirmed action |
| AIP-04 | Dual checklist | To do + To avoid with distinct outcomes |
| AIP-05 | Incident logging | What, when, source, context, controllability |
| AIP-06 | Breach confirmation | Candidate evaluated and explicitly confirmed before score |
| AIP-07 | Impact linking | Affected blocks/tasks/goals/missions/projects/budgets/habits |
| AIP-08 | Impact measurement | Observed or estimated displaced time, delay or outcome |
| AIP-09 | Neutral classification | Unavoidable, excused, approved, uncertain, rest; no deduction |
| AIP-10 | Rule severity | Transparent deterministic raw points, exact preview |
| AIP-11 | Impact XP policy | Opt-in, capped same-day deduction, gross/net split |
| AIP-12 | Signed ledger | Append entries, reconcile caps, corrections and audit |
| AIP-13 | Deduplication | No parallel charge per affected module or overlapping rule |
| AIP-14 | Recovery | Feasible follow-up and reschedule, never punishment |
| AIP-15 | Pattern review | User-reported triggers, context, comparable evidence |
| AIP-16 | Period reports | Daily through yearly outcomes and impact |
| AIP-17 | Heatmaps | Positive contributions unchanged; separate impact/net view |
| AIP-18 | AI assistance | Authorized reads, draft proposals, no autonomous deduction |
| AIP-19 | Reminder/review | Optional check-ins, quiet hours and review |
| AIP-20 | Security/privacy | Owner isolation, consent, redacted summaries |
| AIP-21 | Reliability | Idempotency, corrections, versioning, cache/replay |
| AIP-22 | UX/test | Clear neutral labels, explain score, real actions |

## 3. Domain concept and rule types

AvoidanceRule fields: title, purpose, life area, typed condition, recurrence/window, time zone, validFrom/To, evidence accepted, confirmation required, optional replacement action, penalty configuration/version/opt-in, status and exceptions. User defines what discretionarily matters; normal activities aren't automatically bad.

| Type | Example | Evaluation |
|---|---|---|
| Avoid entirely | No unplanned reels during protected learning | Explicit occurrence report and confirmed matching condition |
| Upper duration limit | Discretionary social media ≤ chosen 30 min/day | Observed total > limit |
| Protected window | No unrelated browsing during project block | Timestamped evidence overlaps chosen window, or explicit confirmed allowed window report |
| Count limit | At most chosen number of unplanned context switches during focus | Distinct confirmed events vs count |
| Specific action | Avoid starting unrelated work during delivery slot | User-confirmed actual action matches agreed scope |
| Observe only | Track interruptions and their triggers | No XP charge under any circumstance |

Example defaults for brainstorming, not auto-enabled: unnecessary Instagram/reels, unrelated browsing during learning or project, excessive discretionary context switching, repeated deferral of a specific priority for confirmed discretionary reason, tracking unexpected meetings or internet outages neutrally. A repeated deferral alone is NOT evidence of the action or its avoidability. Family time, rest, meals and hobbies can be planned values. No penalizable rules for food restriction, body weight, health needs or extreme physical activity; system rejects such penalty scope, ambiguous free text remains observe-only until clarified.

**Rule lifecycle:** Draft, Active, Paused, Archived; prospectively effective versions. **Occurrence assessment:** Upcoming, Pending, ConfirmedAdhered, WithinLimit, CandidateBreach, ConfirmedBreach, Excused, Rest, Paused, Unobserved, NotApplicable. Confirm adherence only from explicit self-report or authorized observations, not absence of event. **Incident review:** Draft/Reported, PendingConfirmation, Confirmed, Dismissed, Corrected/Voided. **Controllability:** Avoidable (user-confirmed), Unavoidable, Intentional/Approved, Uncertain. **Evidence:** reported estimate, observed/confirmed, unknown. **Penalty:** Disabled, NotEligible, PendingConfirmation, Eligible, PartiallyApplied/Capped, Applied, ZeroDueToCap/Earnings, Reversed/Corrected.

Limit is scoped to specific activity, unit and period. Zero limit allowed as explicit avoid-entirely/zero rule, not division by zero. Daily limits aggregate unique observations. Weekly limit evaluation is one assessment per configured local week after eligible observation; observe-only initially, enable weekly deductions only after cross-day grouping and date attribution policy tested. Default attribution day for weekly charge is last local day of occurrence range, never every day; when ambiguous overlap with daily/event rules, hold scoring until reconciled. Duration-only observations may support count/duration rule if explicitly permitted but not prove interval overlap. Record external events even without a rule; neutral status, no penalty.

## 4. Page-level specification

Recommended navigation under existing Discipline: Today | Avoid List | Incident Log | Impact Analytics | XP Rules/Ledger | Reviews. Suggested routes logical; reuse matching screens and source forms. All page reads owner-authorized and paginated as needed. All mutations typed, version-checked, idempotent where retry-sensitive, backend validation, meaningful loading/empty/error, conflict and pending-projection states. No fake data or dead buttons.

### AIP-P01 — Daily dual checklist
**Route:** /discipline/today or Today dashboard section.

```text
Today         [Date]        [Quick log] [Daily review]
┌─────────────────────────┬───────────────────────────────┐
│ TO DO                   │ TO AVOID                      │
│ Learn AI/ML     Done    │ Reels in study   Avoided      │
│ Reading         Done    │ Social media ≤30m Exceeded    │
│ Project work    Partial │ Unrelated browsing Unknown   │
│ Fitness         Excused │ Context switches Pending      │
└─────────────────────────┴───────────────────────────────┘
Earned XP +120     Impact deductions -20     Net XP 100
Disruptions: confirmed avoidable | external | uncertain
[Log incident] [Review impact] [Adjust schedule]
```

Illustrative values only. Positive checkbox is completion of task/habit by owning service; avoidance check-in explicitly "Avoided", "Breach occurred", "Not sure", "Excused/rest" as applicable, numeric input for limits. On future date show intended rules, not outcomes.

**Read:** effective tasks/habits/schedule blocks and statuses, effective rule/occurrences and observed measurements, incident/impact summary, gross earned, candidate and applied deduction, net, cap and calculation version, coverage and source links. 
**Actions:** log positive activity via existing command; check in avoidance/duration/count, record neutral incident or candidate, confirm breach from reviewed exact evidence, correct source, open recovery or schedule.
**Validation:** no reward merely for declaring no incidents by default; optional pre-existing positive habit reward only canonical/deduped. Unobserved, rest and external neutral; no auto-fail or auto-charge.
**Acceptance:** completed tasks persist; confirmed eligible negative event changes net only; unknown remains unknown; clicking totals opens ledger/evidence.

### AIP-P02 — Avoid list library
**Route:** /discipline/avoid-list.
**Layout:** active/paused/archived cards, type/limit/window, area, adherence/coverage, last observed, deduction enabled, next check-in, search/filter and new rule.
**Read:** active/effective rule versions, recurrence, occurrence summaries/metric definition, consent, source refs.
**Actions:** create, edit, duplicate draft, pause/archive, rule history, set replacement action, choose template and review, enable future deduction.
**Rules:** warn overlapping rules; preserve archived history; observe-only default. No AI automatically creates active penalty policy.
**Acceptance:** create social-media observation-only rule; daily occurrences appear; later opt in effective next day, prior records unchanged.

### AIP-P03 — Avoidance rule editor and opt-in
**Route:** /discipline/avoid-list/new or drawer.
**Layout:** title/purpose/area; rule type/condition and evidence; weekdays/date range/protected windows/zone; threshold/count/duration; exceptions and replacement action; observe only vs optional deduction; points tier/fixed config, exclusions and example preview; effective date and consent. Link existing Habit/Focus limit rather than duplicating observed source.
**Read:** areas, existing habits/limits, schedule windows, source types, policy bounds and similar rules.
**Actions:** save draft, validate, preview mock calculation, publish rule version and explicit opt-in, pause/revoke future scoring.
**Rules:** forward effective by default next local day; new rule cannot charge historical incidents; protected scope validation; ambiguous/prohibited conditions neutral/rejected for scoring; do not enter arbitrary negative XP. Disable future deductions anytime, preserve existing confirmed history unless corrected/voided.
**Acceptance:** previews do not touch ledger; invalid scope refused; rule editor shows exact effective policy and threshold.

### AIP-P04 — Report incident / disruption
**Route:** /discipline/incidents/new or quick-log drawer on Day Schedule, Time Management, Tasks, Projects, Learning and Today.
**Layout fields:** what happened, optional rule, date/time/interval or duration only if known, canonical source/ref/manual observation, avoidable/external/approved/uncertain (default uncertain), impacted block/task/goal/mission/project/budget/habit, status/delay/displaced time/other impact, evidence reported vs confirmed, optional trigger/notes/replacement. Preview rule match and possible deduction only after sufficient evidence.
**Read:** applicable rule versions, source logs, calendar/plan outcomes and eligible links, current policy/XP.
**Actions:** CreateIncident {date,precisionMode,intervalOrDuration?,category,ruleRef?,sourceRef?,classification,description,impactLinks,evidenceType,clientId}. Save neutral or candidate; if already existing source link, use it; edit/correct; open assessment.
**Validation:** future actual not allowed; unknown duration null; no duplicate time record, no invented timestamp; source owner; no charge unless confirmed avoidable and eligible defined rule.
**Acceptance:** log internet outage 40min reported external, link affected task, scheduling can replan; XP unaffected.

### AIP-P05 — Incident detail, evidence and impact review
**Route:** /discipline/incidents/:id.
**Layout:** event/context, canonical links, rule candidate/version, source evidence and classification, affected records with actual vs planned, raw and capped preview, recovery actions, revisions/audit.
**Read:** incident/version, permitted evidence refs, rule matches and occurrence, charge status/reason, calculation snapshot, improvement action links.
**Actions:** confirm/correct classification, add/remove impact link, record evidence/actual estimate, review candidate and choose allowed primary charge, confirm exact version/hash, dismiss/neutral/excuse with reason, correct/void, open replan, create recovery action.
**Rules:** stale preview rejected; actual time still owned by source; source correction may invalidate breach/reverse; impacts can be confirmed independently of opting into deduction.
**Acceptance:** one scrolling event affects 3 goals/2 tasks, single charge group; correction to below limit triggers append-only refund.

### AIP-P06 — Incident history
**Route:** /discipline/incidents.
**Layout:** timeline/table date, title, classification, status, rule, observed/estimated duration, impact targets, applied deduction, recovery; filters range/category/rule/status/area/project/mission; export and source drilldown.
**Read:** paginated safe summaries, source refs, versions, period counts. Private notes only detail with authorization.
**Actions:** search/filter, quick add, open source, correct/dismiss, export, period review.
**Rules:** correction via source command not projection edit; bulk/destructive operations explicit approval; preserve audit/retention.
**Acceptance:** external filter exact count; applied deduction export reconciles ledger; no private body in broad summary.

### AIP-P07 — Rule detail and check-ins
**Route:** /discipline/avoid-list/:ruleId.
**Layout:** rule condition/target and effective history, calendar, per-period observations, adherence/breach/unknown/excused, coverage, trend, replacement and impact link list.
**Read:** occurrence status/measurement/source, version, candidate/confirmed assessment, penalty state, target history.
**Actions:** explicit observed check-in, link manual time/count observation, confirm uncertain or excuse, evaluate/confirm candidate, update future target/pause/archive.
**Rules:** daily/weekly cumulative limit one assessment per rule occurrence, not a charge per measurement. Corrections recompute aggregate; no missing=within-limit assumptions.
**Acceptance:** 20+25 distinct min with 30 limit -> 45, overage15, one candidate. Correct second to10, total30, revoke existing charge through correction as needed.

### AIP-P08 — XP impact policy and ledger
**Route:** /settings/xp-impact and existing /achievements/xp filter.
**Layout:** enable switch, protected exclusions, max/day and max fraction, per-rule criteria, synthetic examples and version/effective date. Existing ledger type filters Earned/Impact deduction/Correction, signed amount, source incidence/rule, raw candidate and cap reason, calculation revision. Gross, deductions, net, remaining available cap; pending state.
**Read:** policy versions, daily eligible earned XP and applied charge, ledger source references/versions.
**Actions:** preview policy, opt in/out prospectively, modify future bounds, drill down, correct/void source, explain formula, export. No direct balance edits.
**Rules:** deterministic capped charge only after reviewed confirmation; append-only adjustments; do not create second balance. Earlier days' earnings cannot be charged for today's event.
**Acceptance:** policy preview no ledger change; repeated confirmation charges once; disabled scoring leaves neutral incident records functional.

### AIP-P09 — Impact analytics and performance
**Route:** /discipline/impact-analytics and overall analytics integration.
**Layout:** Today/Week/Month/Quarter/Year/custom, confirmed avoidable/neutral/uncertain counts, coverage, affected time separate from estimates, gross/raw/applied/net XP, breakdown rule/area/time, prior comparable trend, affected commitments, heatmaps and drilldown.
**Read:** unique source counts, observed denominator and coverage, actual impact vs estimated, policy version/period, signed ledger, recovery.
**Actions:** select dimension/period, compare, click date/chart to source, export, create improvement action.
**Rules:** no counting overlap as multiple lost minutes; no fabricated causation; missing unknown; impact doesn't change positive completion.
**Acceptance:** same event linked multiple areas appears once overall; confirmed intervals union, weekly/monthly total deduction from actual ledger.

### AIP-P10 — Recovery and review
**Route:** /improvement and /reviews (existing).
**Layout:** impact evidence and trigger, affected plan, possible recovery, baseline/target/follow-up date, next schedule preview, action list, review snapshot.
**Read:** authorized incident and actual summaries, capacity, existing actions, observations/coverage.
**Actions:** accept/edit/reject AI or user action, link task/habit, adjust plan with approval, set reminder, record follow-up, finalize/revise review.
**Rules:** no compensation that skips sleep, meals/rest, overworks/exercises; choose feasible next action. Measure actual follow-up rather than merely less reporting. Private journal narrative consent.
**Acceptance:** user chooses notification-off/manual focus experiment after unwanted browsing; recovery linked once, next week observed comparison or unknown.

## 5. Processing, source identity and impact data

```mermaid
flowchart TD
 A[Actual log or user incident report] --> B[Save incident + canonical source link]
 B --> C[Evaluate effective rule condition]
 C --> D{Eligible candidate?}
 D -->|No or uncertain| E[Neutral / unobserved, no charge]
 D -->|Yes| F[User reviews exact evidence and classification]
 F --> G{Confirmed avoidable breach with opt-in?}
 G -->|No| E
 G -->|Yes| H[Persist assessment + outbox]
 H --> I[Gamification reconciles capped daily XP]
 I --> J[Ledger adjustment, refresh views]
 J --> K[Recovery / review]
 E --> K
```

Numeric limit crossing may create candidate automatically from accepted manual/actual data, but user must confirm cause and rule match to charge. Missing task, missing habit, gaps in day audit, generic app time or model inference cannot prove a breach. No secret device usage monitoring.

### 5.1 Canonical deduplication

- Incident identity stable per user/source/event, with optional source correlation. Existing actual interval/time log stays authoritative; incident is annotation. Same screen log linked to rule, project, schedule and task does not create parallel duration.
- Daily/weekly upper-limit assessments unique by owner + stable rule occurrence identity (with rule version snapshot). Evaluate cumulative distinct source observations once per period; corrections replace version. Duplicated manual/import observations reconcile before computing. Rule occurrence source/key stable across override; no duplicate generation.
- Event/window rule assessment unique by confirmed incident/rule/occurrence. Multiple confirmed rules that refer to same underlying event form one charge group, default highest allowed raw candidate only. Other matches displayed but not charged. User can select lower eligible primary rule before confirmation; no stacking.
- Aggregate limit may overlap event-based assessments. Group connected assessments sharing canonical evidence(s); charge max eligible raw per group, not sum. Conservative when daily total may include another event but source cannot establish relation: hold overlapping ambiguous charge, ask to reconcile, do not assume distinct. MVP enable daily rules and single-day events only. Advanced weekly/cross-day charges require documented group attribution and tests; observe-only available.
- Distinct nonoverlapping events can form separate groups under daily cap. One incident linked to many affected commitments doesn't multiply charges. Existing missed-task penalty if any must be audited/unified, not parallel applied to same event. This spec doesn't enable ordinary missed-task penalties.
- Stable request key, unique source event IDs, optimistic versions; source correction updates assessment/reconciliation, not extra penalty. Confirm preview exact incident/rule/occurrence version + hash; stale rejected.

### 5.2 Impact links and measurement

Each incident may link multiple actual affected schedule blocks, tasks, habits, goals, mission phases, personal projects/milestones, learning topics, time budgets. Fields: target type/id, affected date, outcome (delayed/interrupted/displaced/cancelled/missed/partial/blocked/deadline risk), planned value/version, actual observed value/ref, optional affected interval, confirmed attributable minutes or reported estimate or unknown, evidence/source type, user confirmation and revision. Source ownership validated.

Keep separate:
- Event duration (what occurred).
- Impacted time (confirmed displaced/interrupted interval; may differ from event duration).
- Delay (difference between scheduled and actual start/end if observed/reported), not duplicate actual work.
- Distinct affected commitments and their actual outcomes.
- Reported estimated minutes (uncertain, separate from verified time).
- Unknown cause/impact.

Confirmed affected time uses union of known overlapping intervals or explicit documented nonoverlap allocation; don't sum affected time across multiple goals/tasks. Untimed estimated impact separate, possible overlap warning. If timer already paused for 15 minutes and active minutes are45, do not subtract15 again. Unobserved gaps not wasted time. An incident does not by itself downgrade goal/skill/project progress; changes to outcome require owning service/evidence. User-reported attribution is not proven causation.

## 6. XP deduction system — proposed normative default

### 6.1 Policy and bounds
Gamification is the only ledger writer. AIP owns candidate and confirmed assessment evidence; emits events through outbox. The model/UI cannot supply the amount to deduct. Feature opt-in; policy/rule effective versions attached to each occurrence; show preview and exclusions.

Proposed configurable defaults:
- Maximum applied deduction 40 XP per local date.
- Maximum proportional deduction 30% of eligible positive earned XP for that same day, floor integer.
- Raw fixed charge 5/10/20 XP depending on explicitly configured rule or observed overage; max 20 per deduped charge group by default. No escalation just for repeat.
- No negative daily net from this feature, no use of prior days' XP and no debt carried forward.
- Normal tasks/habits, protected needs, neutral/unavoidable/uncertain, missing observations and no active rule are excluded. Disabling scoring preserves neutral logging.
- Policy changes prospective (prefer next local date for cap consistency); disabling immediately stops new events occurring after disable time from scoring. Earlier confirmed valid entries retain original version unless corrected/voided. Earlier unconfirmed candidate under prior active policy must show explicit historical date/preview and allow neutral instead; never surprise charge. Rule enable never retroactive.
- One charge per canonical evidence group, not one per linked affected source.

Suggested duration-limit tiers (exact seconds compared to boundaries, rounded display explained):
| Actual excess above configured limit | Raw candidate |
|---|---:|
| no excess | 0 XP |
| > 0 through 15 min | 5 XP |
| > 15 through 30 min | 10 XP |
| > 30 min | 20 XP |

Other rule types fixed 5/10/20 or validated observation-specific tier; unknown impact cannot automatically raise severity. Fixed charge allowed only if exact verified rule expressly supports confirmed occurrence without known duration. No AI-generated free-form point amount. Severity measures rule impact, not user worth.

### 6.2 Calculation
For local attribution date d:
- G(d): max(0, eligible positive reward grants plus their signed reward reversals attributed to that date, excluding all impact-deduction family). Use existing canonical ledger, original reward date even when correction processed later.
- R(d): sum of raw distinct eligible confirmed charge groups for d after reconciliation and rule snapshot evaluation.
- C(d): min(maxDailyXP, floor(G(d) × maxFraction), G(d)) using applicable day policy version; disabled/ineligible assessments excluded.
- D(d): min(R(d), C(d)).
- Net day XP N(d) = G(d) - D(d).

Show G, raw requested R, applied deduction D as negative sign, cap C, net N, pending/uncertain separately. Positive outcome completion unchanged. Existing individual positive rewards and reversals remain historical. If existing ledger includes other adjustment families, preserve those and explicitly document which positive reward family forms G; do not use impact corrections in G. Net lifetime XP includes signed deduction entries through existing Gamification logic. Do not take earlier day XP when current day has no gain.

| Earned gross | Eligible raw | Cap | Applied deduction | Net |
|---:|---:|---:|---:|---:|
| 120 | 20 | 36 | -20 | 100 |
| 100 | 45 | 30 | -30 | 70 |
| 200 | 60 | 40 | -40 | 160 |
| 20 | 20 | 6 | -6 | 14 |
| 0 | 20 | 0 | 0 | 0 |

All values example only. If confirmed breach when earned 0, status eligible/zero applied; later same-day positive award may increase cap and apply allowed deduction under previously confirmed policy. Never deduct from following day's earnings. On late source reward reversal, original day's G/cap changes, refund excess via calculation-revision ledger adjustment. For historical breach confirmation/correction require preview including original date; no charge to unrelated current-day score. Finalized reviews preserve snapshot, issue revised version.

Worked example: gross 120, three distinct eligible groups raw20+20+5=45, cap36, net84. Correct event evidence, new raw20 -> refund16, net100. Later reversal makes gross60, cap18 -> refund2, net42. Original entries preserved. A lower observed screen usage is not necessarily extra focus time, and XP difference is not proof of progress.

### 6.3 Deterministic distribution/ledger/reconciliation
Existing Gamification ledger uses signed append-only entries. Add types ImpactDeduction (negative), ImpactAdjustment (positive/negative adjustment), preserve Earned and EarnedReversal. Per day use one reconciliation aggregate or equivalent concurrency-safe transaction. Sort eligible groups by original occurrence instant (untimed stable date/created order), then stable group ID. Allocate min(rawGroup, remaining cap) per group, store trace; sum is D. Ordering is a reproducible attribution of global cap, not ranking severity. Recompute entire affected day(s) on positive/negative source revisions. Group lineage changed: clear old applied amounts and allocate new groups atomically, no double deduction.

For each stable group, previous applied magnitude a_old, new target a_new; signed delta = a_old - a_new. Append negative entry when new amount grows, positive correction when shrinks; none if no delta, advance checkpoint/trace. Every entry: owner, ledger type, canonical charge group/assessment refs, rule and policy version, attributedLocalDate, recordedAtUtc, signed integer delta, calculation revision, correction ref and safe reason, idempotency key. Unique operation per owner/source/revision/purpose. Never overwrite entries. Atomic daily reconciliation and ledger append; acquire DB row lock or compare/swap version, read current authoritative evidence and positive eligible ledger basis, validate policy and dedup, compute trace and outbox; retry concurrency. For event projections ensure version ordering/checkpoints and eventual re-evaluation; stale events cannot undo newer state. Redis not monetary/security authority. Show pending until persisted ledger result known.

If a correction moves date, recompute **both** original and new attribution days with effective versions and lineage, not today's unrelated cap. Version changes prospective; retain historical snapshots; incident privacy deletion/void reverses eligible charge with audit/redaction according to retention. Contributions graph doesn't multiply source activity. Lifetime level formula existing code; if it uses net ledger levels may adjust after correction; no hidden badge revocation introduced. If current policy keeps earned levels monotonic, preserve and document actual behavior with net progress. No direct balance set from model/admin/user.

Precedence: owner/consent/data quality → protected neutral exclusions → effective policy/rule/occurrence → explicit confirmation → source dedup/grouping → rule/group cap → day cap → deterministic ledger adjustment → analytics. If scoring disabled/unconfirmed/uncertain, no negative ledger. Existing positive rewards may be separately eligible for actual constructive actions; no extra reward to merely report fewer disruptions or conceal incidents.

## 7. Performance and analytics

| Metric | Definition |
|---|---|
| Observed avoidance adherence | confirmed adhered/within-limit eligible observed occurrences / eligible observed occurrences; label and show coverage |
| V4 eligible adherence (if displayed) | confirmed completed eligible / eligible elapsed occurrences; missing separate |
| Coverage | observed eligible elapsed occurrences / eligible elapsed occurrences; future/rest/paused/excused excluded per policy |
| Breach count | distinct confirmed rule assessments, separate from charge groups |
| Avoidable and external count | distinct incident identities by confirmed classification |
| Candidate/unknown | pending/unobserved, not confirmed violation |
| Affected commitments | distinct source IDs by type/area/evidence |
| Confirmed affected time | interval union/nonoverlap allocation of verified affected time |
| Reported estimated impact | separate estimated durations with overlap/uncertainty label |
| Earned XP | original positive reward family minus reversals |
| Raw candidate | confirmed deduped group sum before cap; pending preview separate |
| Applied negative XP | signed impact ledger magnitude after adjustments |
| Net XP | earned - applied for day; signed sum of days for periods |
| Recovery follow-through | completed eligible accepted improvement actions / eligible accepted actions |
| Improvement | comparable observed change in breach/impact or outcomes, coverage and targets shown |
| Time savings | TM observed baseline comparison, not inferred from reduced deductions |

Daily/weekly/monthly/quarterly/year/custom filters by category, life area, project, goal, mission, rule, evidence, classification. Sum daily applied amounts, not weekly cap. Numerators/denominators aggregate not arbitrary averages. Prior comparable partial periods labeled, no ratio if denominator zero. Fewer observed problems with low reporting coverage not evidence of better discipline. Actual positive completion/mastery/time separate, no arbitrary overall score or hidden goal percentage. Review records versioned, correction can revise snapshot.

**Contribution graph:** V4 positive canonical activity count remains unchanged; incidents appear as context marker in activity timeline, not count as positive reward by default. Separate Impact heatmap metric confirmed incidents, verified impact minutes or applied deductions. Net XP mode displays ledger net. Neutral palette/amber with readable legend, future/missing/rest/zero distinct, hover/focus/tap drilldown, accessible alternative. No negative coloring that erases positive accomplishments. An actual recovery or finalized review can count according to existing valid rule, not duplicated incident.

## 8. Cross-module integration

| Module | Expected integration |
|---|---|
| Identity/Profile | owner scope, zone, life areas, consent and configuration |
| AI | authorized summaries and proposals, no autonomous debit |
| Goals/Missions | show actual linked impact and outcomes, no arbitrary goal downgrade |
| Daily/Weekly Schedule | affected block, replan diff, preserve original schedule and actual |
| Tasks/Habits | canonical completion/adherence separate, no duplicate failure or reward |
| Learning | interrupted session, planned-vs-actual, next topic; no mastery change from interruption alone |
| Projects | project milestone/task delay and remaining effort, canonical log |
| Focus/Time Management | interruption/screen actual refs, no extra duration or double subtraction |
| Communication/Reading | affected commitment or recovery activity links |
| Health | recovery/rest and essential needs neutral/private |
| Finance | neutral impacts on financial-planning tasks only; no monetary penalty |
| Gamification | only writer of deterministic signed XP ledger |
| Knowledge/Journal | user notes/reflection with consent and privacy |
| Analytics | distinct impact metrics, coverage, earned/deducted/net and drilldown |
| Calendar | linked disruption marker; moves via Planning |
| Notifications | optional check-ins and review, quiet hours; no shaming |
| Admin | safe aggregate operational metrics, no private incident body |

Flow: report/approved command → source + outbox → deterministic candidate → explicit confirmed assessment → Gamification day reconcile → signed ledger delta + outbox → analytics and cache invalidation → views converge. Source commit vs projection pending distinguish. Review/reschedule uses existing owning command, never direct XP mutation.

## 9. AI agent and approvals

Read tools GetAvoidanceRules, GetRuleOccurrences, GetIncidentSummary, GetImpactLinks, GetImpactTrend, GetXpImpactExplanation, GetSchedule. Minimal consented data only; tool auth owner and payload validation, untrusted model response. Logical proposal tools:
- ProposeAvoidanceRule: clear measurable discretionary condition, replacement, observe-only default. No auto-enable.
- ProposeIncidentDraft: explicit user supplied facts, time precision and unknowns; no inferred causal evidence.
- EvaluateCandidate: deterministic backend calculation returns raw/cap/rule matching; no ledger write.
- RequestBreachConfirmation: show source/evidence, classification, exact rule version, candidate/raw cap preview. User must confirm actual persisted proposal/version; model cannot approve.
- ProposeRecoveryAction/Replan: use capacity and actual outcomes; protect rest/essentials and past data; substantial schedule change approval.
- GenerateDaily/WeeklyImpactReview: actual observed comparisons, neutral/avoidable separate, follow-up actions and coverage; no shaming.

Example: "I watched reels 50 minutes and only studied 20." Record separate factual manual screen observation and study log if user confirms intent. If no timestamps, duration-only; daily limit case possible, protected-window proof absent unless sufficient explicitly supported timing evidence. Suggest impact links, user confirms rule/avoidability/impact and sees cap. "My family emergency delayed learning" stays neutral; replan with rest. "I didn't log today" missing data, not a fail. AI unavailable core manual works.

## 10. Engineering model, API and structure

Reuse current Habits/Discipline/Focus, Planning, Reviews and Gamification source records where possible. Introduce dedicated application features within appropriate module instead of parallel tracker or microservice. Proposed logical records/fields (not executable DDL):
| Record | Fields and ownership |
|---|---|
| AvoidanceRule / Version | owner, id, stable version, name/area, rule type, conditions/threshold/unit, window/recurrence, effective dates, zone, evidence, replacement, penalty config/consent/exclusions |
| AvoidanceOccurrence | owner, stable rule occurrence key + version, date/range, target snapshot, status, observed value/source refs, coverage/exception |
| DisruptionIncident | owner, id, source/ref/client key, local date/zone, optional UTC interval/duration/precision, category/classification/status, description, evidence, version |
| ImpactLink | owner, incident ID, affected source type/id, outcome, verified interval/estimated duration, confidence/evidence source, revision |
| BreachAssessment | owner, incident/occurrence & rule version, evidence hash, state, confirmation/version, raw penalty, policy and attribution date |
| ChargeGroup | owner, canonical evidence set/lineage, assessment refs, primary rule, raw max, date/revision/exclusion |
| XpImpactPolicyVersion | owner, effective range, enabled, max/day, max proportion, max/group, consent, protected policy version |
| DailyImpactReconciliation | owner/date/zone, policy version, earned basis, raw/cap/applied/trace, calculation version |
| XpLedgerEntry | existing signed ledger + impact type, group/assessment ref, attributed date, rule/policy/calculation revision and correction link |
| ImprovementAction | existing owner/source review, baseline, target/action, actual result |

Owner-scope constraints and checks, valid ranges/nonnegative observed values, stable occurrence uniqueness, effective version uniqueness, owner/day reconciliation uniqueness, source/event and idempotency unique keys, optimistic concurrency, indexes owner/date/classification and rule occurrence, target type/ID and ledger owner/date/kind. Store integer seconds and XP; typed rule criteria and threshold checks. Privacy/retention auditable source correction/delete. No duplicate database records for task actual, time log or reward.

Suggested industry-standard feature structure (adapt to existing solution):
```text
apps/api/src/Modules/
  Discipline/ (or Habits/Avoidance)
    Domain/Entities, Rules, Events
    Application/Features/
      CreateAvoidanceRule/
      CheckInAvoidance/
      LogIncident/
      EvaluateBreach/
      ConfirmBreach/
      CorrectIncident/
      GetImpactAnalytics/
    Infrastructure/Persistence, EventHandlers
    Presentation/Endpoints, Contracts
  Gamification/
    Application/Features/ReconcileDailyImpactXp/
    Domain/Rules, Ledger
  Planning/     # reuse replan via contract
  Analytics/    # projections
apps/web/src/app/features/
  discipline/
    pages/today/, avoid-list/, incident-log/, impact-analytics/
    components/avoidance-checkin/, incident-drawer/, impact-links/,
               breach-confirmation/, deduction-explanation/
    data-access/, models/, state/, discipline.routes.ts
  achievements/ # existing ledger and policy
  planner/      # existing schedule editor
```

Logical HTTP routes under /api/v1 (adapt existing API; authenticated principal supplies owner, not frontend). Typed request, validation, version/Idempotency-Key, Problem Details, bounded pagination; no direct balance mutation.
| Method/path | Inputs and result |
|---|---|
| GET/POST /avoidance/rules | filter or typed rule draft/activation, version/consent |
| PATCH /avoidance/rules/{id} | future-effective change, expectedVersion |
| GET /avoidance/occurrences | range/area/rule, statuses, measured values and coverage |
| POST /avoidance/occurrences/{id}/check-in | actual observation/adherence/unknown, evidence, version |
| GET/POST /impact/incidents | filtered list or typed reported incident |
| GET/PATCH /impact/incidents/{id} | detail/source correction, version |
| POST /impact/incidents/{id}/links | affected source/evidence and versions |
| POST /impact/incidents/{id}/evaluate | candidate raw preview, no ledger change |
| POST /impact/assessments/{id}/confirm | exact version/hash/user confirmation, idempotency key |
| POST /impact/assessments/{id}/dismiss | reason/version, no debit |
| GET /impact/analytics | date range dimension, metrics/coverage/source drilldown |
| GET/POST /gamification/impact-policy | effective settings/history, create opted-in version |
| GET /gamification/experience | existing gross/net with applied amount |
| GET /gamification/ledger | existing filter Earned/Impact/Adjustment |
| POST /improvement-actions | existing recovery action |
| POST /schedule/replans | existing proposed schedule change |

Example user-configured rule (synthetic):
```json
{
  "name": "Limit discretionary short-video browsing",
  "type": "DurationUpperLimit",
  "period": "Daily",
  "limitMinutes": 30,
  "timezone": "Asia/Kolkata",
  "evidenceSources": ["ManualScreenTime"],
  "confirmationRequired": true,
  "effectiveFrom": "2026-12-27",
  "penaltyEnabled": true,
  "penaltyMode": "DurationOverageTier",
  "replacementAction": "Return to scheduled practice or choose intentional break",
  "clientId": "rule-create-001"
}
```
Requires effective consent/policy or explicitly approved version and bounds. Example candidate:
```json
{
  "assessmentId": "assess-9",
  "incidentId": "inc-7",
  "ruleVersion": 1,
  "observedMinutes": 50,
  "limitMinutes": 30,
  "overageMinutes": 20,
  "classification": "AwaitingConfirmation",
  "rawCandidateXp": 10,
  "dailyEarnedXp": 120,
  "dailyCapXp": 36,
  "estimatedAppliedXp": 10,
  "expectedVersion": 2,
  "requiresUserConfirmation": true
}
```
Preview only; final deduction may change when other daily events reconciled. Confirm binds exact stored evidence/version/hash and authorized user interaction; response saved status + pending/actual ledger receipt. Show actual amount only once committed. Invalid/stale/foreign source yields proper error.

## 11. Events, caching, security and concurrency

Durable outbox events IncidentLogged/Corrected/Voided, AvoidanceOccurrenceObserved, BreachConfirmed/Corrected/Excused, ImpactPolicyChanged, PositiveXpAwarded/Reversed, DailyImpactReconciled. Use unique event IDs and source revisions, deterministic recompute impacted day(s); replay/out-of-order stale events not extra charges. Rule enable future only not retroactive sweep. MVP single-day rule scoring; explicit handling overlapping/cross-date evidence before advanced charge activation.

Redis keys e.g. selfgrid:{env}:cache:user:{id}:avoidance:{date}:{projectionVersion}, ...:impact:{from}:{to}:{dimension}:{metricVersion}:{projectionVersion}, ...:xp:{date}:{ledgerVersion}; TTL proposed 5 minutes + jitter. PostgreSQL authoritative, user scoped cache invalidations old/new date, rule/policy/ledger changes, SignalR refetch. Redis outage noncritical DB fallback, auth fail safe as prior architecture. No charge from stale cache; DB transaction/uniqueness protects reconciliation. Worker down shows pending; retry may reconcile exactly once. Avoid exposing sensitive descriptions in logs, notifications, caches and admin summaries. Owner filtered before any retrieval/tool call; consent revocation prevents AI context use. No arbitrary DB queries, direct score edits or OS monitoring.

## 12. Combined daily/weekly workflow example

1. Weekly scheduling creates feasible schedule, positive targets and optional avoidances. User reviews capacity and selected rules.
2. Today shows To do and To avoid parallel. User logs positive actual session and statuses.
3. Unexpected commute delay recorded neutral, affected task/block linked, propose future remaining work; no XP loss.
4. User reports discretionary browsing during planned work, confirms eligible explicit rule and impact after preview. If opted in, capped deduction applies.
5. Daily performance shows earned/deductions/net and separate positive outcomes. Contribution heatmap count unchanged; separate impact view.
6. Evening/weekly review uses same actual data, compares coverage, identifies trigger and chooses next action/times. Adjust next schedule or rule effective future.
7. Source correction recomputes canonical actuals and signed impact adjustments. Finalized review version preserved.

Illustrative: earn150 XP, one confirmed eligible -20, one external disruption 0. Cap=min(40,floor(150×.30))=40, applied20, net130. Another distinct eligible 20 -> total40/net110. Same browsing event linked task and goal is still one charge. User's actual progress not inferred. Optional review reminders via existing Notifications and Schedule; no personalized shaming or spam.

## 13. Implementation and acceptance tests

Phase 1: inspect existing Discipline/Habits, Time Management, XP ledger and Planner; add avoidance rules/check-ins, neutral incidents/links and read-only analytics; no penalties. Phase 2: implement consent/version, exclusions, candidate confirmation, grouping, daily cap and ledger adjustments; test before enabling opt-in daily scoring. Weekly/cross-day scoring only after grouping and date policy verified. Phase 3: dual checklist, history, transparent ledger, impact heatmap, review/replan, authorized AI/read proposals, notifications. Phase 4: integrated tests, traceability and page inventory. No parallel XP balance, app rebuild or destructive migration without permission.

| Test ID | Required observable result |
|---|---|
| AIP-T01 | Observe-only rule, occurrence recurrence and future edit |
| AIP-T02 | Positive task and avoidance distinct status, no missing=breach |
| AIP-T03 | 20+25 min with 30 limit -> one candidate, no charge before confirmation |
| AIP-T04 | Untimed report doesn't prove protected-window overlap |
| AIP-T05 | External, rest, illness, needs and intentional leisure stay neutral |
| AIP-T06 | Future opt-in, no retroactive deduction |
| AIP-T07 | Retry confirmed breach and event replay, one ledger result |
| AIP-T08 | Same incident linked to many targets, one charge group |
| AIP-T09 | Daily/window overlap dedup, ambiguous evidence held |
| AIP-T10 | Gross100/raw45/cap30 -> net70 |
| AIP-T11 | Gross0 -> no debit; later same-day earning reconciles only same day |
| AIP-T12 | Positive reversal or source date shift recomputes correct dates |
| AIP-T13 | Correct/void breach, append appropriate refund, no deleted ledger |
| AIP-T14 | Concurrent reward & breach reconciled deterministically |
| AIP-T15 | Overlapping impact minutes union, estimates separate, no double-subtract focus |
| AIP-T16 | Weekly/monthly/yearly signed sums reconcile, coverage shown |
| AIP-T17 | Positive contribution graph intact, separate impact mode |
| AIP-T18 | Replan affects future only, original actual and incident preserved |
| AIP-T19 | AI unauthorized deduction/approval/prompt injection rejected |
| AIP-T20 | Cross-user and privacy checks, consent honored |
| AIP-T21 | Redis/AI/worker failure safe; retry and pending state honest |
| AIP-T22 | Accessible controls/legends, correction and opt-out work |

Definition of done: current positive workflows preserved; negative evidence integrates with same source data; confirmed eligible opt-in deduction bounded/reversible; explainable actual ledger; neutral/excluded/missing distinct; tests run and actual outcomes recorded. 
**Decisions/limitations:** 40 XP/day, 30% of same-day positive earnings, tiers 5/10/20, opt-in and charge grouping are recommended defaults, not values dictated by user. The requested additional feature is the only exception to prior no-negative-XP default. Actual existing code, schema, route names, XP tier formulas and runtime unavailable; inspect and map before coding. No code implementation or runtime verification in this document.
