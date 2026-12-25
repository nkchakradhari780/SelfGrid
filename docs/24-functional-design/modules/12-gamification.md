# 12 — XP, levels and achievements

Requirement anchor: FR-12 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Reward meaningful completion and consistency without making XP the sole purpose of improvement.

## Data ownership
XpRuleVersion, XpLedgerEntry, LevelDefinition, AchievementDefinition, UserAchievement, Challenge, ChallengeProgress.

## Domain rules
Signed append-only reward ledger with unique canonical reward source; reversing completion appends reversal; retries do not reward twice. No incentives for financial spend, excessive workouts or skipped rest. Levels deterministic from net XP.

## Integration
Consumes eligible activity/domain events; dashboard, contribution graph and missions show XP; rules configurable but historical rule version retained.

## Page specifications

### FDS-12.01 — XP and level profile

**Suggested route:** `/achievements` (adapt to existing route if equivalent).

**Layout and widgets:** Level card, earned XP, next level threshold, weekly XP trend, area distribution, recent ledger, achievements and personal bests.

**On load / read contract:** GET xp summary → netXP, level,currentFloor,nextThreshold,progress,earned/reversed period totals, rule version; recent badge IDs.

**User actions → command and result:**
- Select period and area; open ledger.
- Click level threshold explanation.
- Open linked source activity.

**Validation and side effects:** Level progression uses deterministic versioned thresholds; net XP may decrease after correction; no fictional ranking.

**Page states:** No XP yet; level max; pending reward projection; reversed entry explanation.

**Acceptance test:** Complete one eligible task, see award and updated level; reopen adjusts ledger and level correctly.



### FDS-12.02 — XP history and rules

**Suggested route:** `/achievements/xp` (adapt to existing route if equivalent).

**Layout and widgets:** Ledger table date, category, reason, signed XP, event/source link, rule version; filter awarded/reversed/date; rules panel.

**On load / read contract:** GET xp ledger(cursor,range,kind) and rule definitions → entryId,delta,sourceRef,occurredAt,ruleVersion.

**User actions → command and result:**
- Filter and drill to owning record; request source correction, not edit XP directly.
- View rule configuration (admin/system or user scope only if allowed).

**Validation and side effects:** Ledger never arbitrarily editable; reversal links original; no manual points without documented authorized audit mechanism.

**Page states:** No entries; pending recalculation; source deleted safe label.

**Acceptance test:** Retry task completion and reopen; ledger shows original plus reversal, signed sum matches total.



### FDS-12.03 — Badges and personal bests

**Suggested route:** `/achievements/badges` (adapt to existing route if equivalent).

**Layout and widgets:** Earned/locked tabs, criteria/progress/evidence/date; personal bests by skill/habit/mission.

**On load / read contract:** GET achievement definitions and user awards, criterion snapshot, progress numerator/target, awarded date, source.

**User actions → command and result:**
- Filter by category; open criteria detail and linked evidence.
- Pin favorite badge to personal dashboard if supported.

**Validation and side effects:** Badge criteria deterministic, count unique awards; correction policy transparent, no social comparison or hidden penalties.

**Page states:** No badges yet with clear attainable criteria; incomplete criteria N/A.

**Acceptance test:** Meet configured criterion once, one badge; progress from actual records.



### FDS-12.04 — Challenges and streaks

**Suggested route:** `/challenges` (adapt to existing route if equivalent).

**Layout and widgets:** Active/past personal challenges, duration, target, progress, participating areas, heatmap, rest policy.

**On load / read contract:** GET challenges, eligible targets, actual progress, streak and completion evidence.

**User actions → command and result:**
- CreateChallenge {title,start,end,metric,target,sourceScope,restPolicy} → challenge.
- Join personal template, pause/end, review outcome.
- Open scoped contribution graph.

**Validation and side effects:** No public leaderboard in current scope; streak separate from adherence; no penalty for planned rest; no stacking duplicate reward for same source if disallowed.

**Page states:** No challenges, future/ended, paused, missing data.

**Acceptance test:** Create reading challenge; existing reading logs count, no duplicate minutes.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
