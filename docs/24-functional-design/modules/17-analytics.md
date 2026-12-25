# 17 — Dashboard, analytics and contribution graphs

Requirement anchor: FR-17 (V4); detailed design extension. All screens are proposed target behavior; map to existing components and routes before editing.

## Purpose
Unified daily operating center and honest period-by-period development evidence across all life areas.

## Data ownership
Read models ActivityProjection, ActivityLink, MetricSnapshot, ContributionFacts/Dimensions, DashboardLayout, review snapshots; owning modules authoritative.

## Domain rules
Distinct canonical IDs for contribution counts; time union/allocation, XP signed ledger, finance separate units; missing vs zero; target version and coverage. No arbitrarily generated scores. All read models rebuildable and versioned.

## Integration
Consumes events from all features, serves Today, period views, contribution drilldown, AI summaries, reviews and reports. Redis cache/version and SignalR invalidate user-scoped views.

## Page specifications

### FDS-17.01 — Today dashboard

**Suggested route:** `/dashboard` (adapt to existing route if equivalent).

**Layout and widgets:** Top date, mission day/phase, daily goal priorities and quick log. Main left schedule + actionable tasks/habits, right area actual/target cards, XP/streak, AI suggestion. Below daily timeline and contribution heatmap; optional widgets.

**On load / read contract:** GET dashboard(date) → profile safe info, mission, plan blocks, task/habit summaries, actual metrics with target+coverage, XP/streak, recent activity, suggestions, projectionAsOf; detail links.

**User actions → command and result:**
- QuickLog opens exact owning feature form, prefilled date.
- Complete task/habit inline → owning command, update card/timeline.
- Open detail via drilldown.
- Reorder/hide widgets → SaveLayout.
- Start daily review.

**Validation and side effects:** Never seed fake personal data; dashboard is projection, not source. Schedule actual vs planned distinct. Quick log calls same endpoints as feature; avoid duplicate request on re-render.

**Page states:** Independent widgets loading/error; no plan CTA; missing data N/A; stale/pending projection indicator; privacy toggle hides sensitive cards.

**Acceptance test:** One logged learning session appears on Today, graph and feature history; refresh and exact values persist.



### FDS-17.02 — Unified daily activity history

**Suggested route:** `/activity` (adapt to existing route if equivalent).

**Layout and widgets:** Chronological timeline with date/range, filters by type/area/project/goal/status/source, safe summary, minutes, XP if assigned, source links; planned tab separate.

**On load / read contract:** GET activities(from,to,cursor,dimension,status) → safe title,canonical source ref,local date,time,duration/status,linked ids,visibility,version.

**User actions → command and result:**
- Select date/filter; open source detail.
- Edit/correct via source module; no editing projection.
- Export filtered authorized activity set.

**Validation and side effects:** Private body redacted; timeline can hide journal/finance. Unique source/version projection; plan-onlys not eligible contribution.

**Page states:** No activity vs missing coverage; pending event; deleted source label or removed per privacy.

**Acceptance test:** Retry one log; timeline single canonical count; correction changes date/metrics; user isolation.



### FDS-17.03 — Overall progress and life areas

**Suggested route:** `/analytics` (adapt to existing route if equivalent).

**Layout and widgets:** Tabs week/month/quarter/year/custom, area cards actual/target/coverage, trends, previous period comparisons, time allocation and linked improvement actions; detail drilldown.

**On load / read contract:** GET analytics/periods(period,anchor,timezone) → range, each metric with actual,target,unit,numerator,denominator,coverage,version,status,source filter; overall score only if configured.

**User actions → command and result:**
- Switch period/area, drill to /analytics/areas/:id.
- Compare periods; export.
- Configure optional progress index weights/metrics with preview.

**Validation and side effects:** Do not add currency, counts and minutes. Compare matching elapsed periods. Overall index only normalized configured weights, sufficient coverage, formula version.

**Page states:** No comparable period; target not set; score unavailable with explanation; projection lag.

**Acceptance test:** Month total equals sum of eligible raw records, not average of percentages; no false count for missing.



### FDS-17.04 — Area-specific performance

**Suggested route:** `/analytics/areas/:areaId` (adapt to existing route if equivalent).

**Layout and widgets:** Area header, metrics specific to area (learning mastery, habits adherence, finance actuals, etc.), graph, meaningful detailed chart, recent source logs, goal links and review actions.

**On load / read contract:** GET analytics/areas/{id}?range → area-specific metric IDs and definitions, target versions, trend, evidence refs, contribution range.

**User actions → command and result:**
- Change filter; open chart point to owning module history.
- Edit target via target service.
- Create improvement action linked to relevant review.

**Validation and side effects:** Use module semantics, avoid placeholder radar score; score/rubric/money units labeled; authorized area owner.

**Page states:** No relevant metric selected, no source entries, partial period.

**Acceptance test:** Technical detail shows hours and mastery distinct; finance shows actual currency totals only.



### FDS-17.05 — Contribution graph and date drilldown

**Suggested route:** `/analytics/contributions` (adapt to existing route if equivalent).

**Layout and widgets:** Calendar grid weeks as columns, weekday rows, month labels, level legend, year/period selector, area/skill/project/habit/goal/mission metric selector, active days/streak and click date drawer; responsive.

**On load / read contract:** GET contributions(from,to,dimensionType,dimensionId?,metric) → days{date,count,value,level,state,restFlag}, totals, thresholds, timezone, ruleVersion,coverage,projectionAsOf. GET date/activities cursor.

**User actions → command and result:**
- Select dimension and metric (count, duration, net XP, target attainment as supported) → requery.
- Hover/focus date → accessible tooltip; click/tap date → list actual sources.
- Open source item; compare equal ranges.

**Validation and side effects:** See V4 CG-01–10: count distinct canonical IDs overall; 366 max request; observed/missing/rest/future distinguished; fixed thresholds for comparable periods; no XP/spending incentive; keyboard/table alternate.

**Page states:** Empty year actual zero only when observed; missing unknown; disabled future, loader, cache lag; no simulated activity outside demo.

**Acceptance test:** One linked Flutter project session appears once overall and once per relevant area; date correction moves cell; leap-year 366; keyboard/touch.



### FDS-17.06 — Reports and dashboard customization

**Suggested route:** `/analytics/reports` (adapt to existing route if equivalent).

**Layout and widgets:** Report list daily/weekly/monthly/annual, filter period, export status; widget customization drawer with visibility/order and layout preview.

**On load / read contract:** GET reports/review snapshots, available widgets and layout version, export job state.

**User actions → command and result:**
- GenerateReport {range,areas,format} → draft/export job.
- Open review → Review center.
- SaveDashboardLayout {widgetIds,order,sizes,version} → saved personal layout.
- Reset layout → confirmation.

**Validation and side effects:** Export only authorized fields; reports include coverage, tz, metric versions; no sensitive body by default. Widgets cannot change metrics.

**Page states:** Export pending/expired/failed; no reports; widget unavailable due permissions.

**Acceptance test:** Reorder widgets, refresh persists; export sums match filtered metrics and no foreign data.



## Module verification
In addition to page tests: verify role and owner checks, field validation, actual persistence, unauthorized ID substitution, stale versions, retries and cache/notification effects where applicable. Do not mark verified based on static UI, mocks, or generated code.
