# Shared user experience and page design

## Product organization
Use the existing branding and design tokens if usable. Design a focused personal operating environment, not a generic admin template. Organize navigation by user purpose rather than exposing every technical module as one giant sidebar list.

| Navigation section | Main destinations | Secondary tabs/drawers |
|---|---|---|
| Home | Today, AI Assistant | Quick log, day review, AI proposals |
| Plan & execute | Planner, Calendar, Goals, Missions, Tasks, Habits, Focus | Task board, versions, conflicts, discipline |
| Growth | Learning, Projects, Communication, Reading/Knowledge | Topics, project roadmap, revision, vocabulary |
| Life | Money, Health, Journal | Accounts, budget, fitness, sleep, meals |
| Progress | Analytics, Contributions, Reviews, Achievements | Area reports, improvements, XP ledger |
| Settings | Profile, Security, Life areas, Availability, Notifications, Privacy, AI settings | Admin operations role-gated |

Do not force this exact navigation if current design is already clearly grouped. Use labels users understand, not schema names. Match the active route and preserve filters on back navigation. One sidebar entry per destination, subviews as tabs/drawers.

## Layout blueprint (desktop)
Use a stable app shell: collapsible ~240px navigation, main header search/quick-create/notifications/profile, content with max-width appropriate to workspace, optional right drawer. Use dense data layouts only where needed. On smaller browsers collapse sidebar, line-wrap grids, keep important controls in view, use full-screen drawers for forms. All sizes are design proposals, not fixed pixel mandate.

```text
┌──────────────┬─────────────────────────────────────────────────┐
│ SelfGrid     │ Today / date       Search     + Log   Bell  Me   │
│ Today        ├─────────────────────────────────────────────────┤
│ AI Assistant │ Mission + next priority      Daily actual/target │
│ Plan         │ ┌───────────────────────┐    ┌────────────────┐ │
│ Growth       │ │ Schedule / tasks       │    │ Learning       │ │
│ Life         │ │ 08:00 → Practice       │    │ Communication  │ │
│ Progress     │ │ 10:00 → Work           │    │ Habits / XP    │ │
│ Settings     │ │ Quick check-in        │    │ Money / health │ │
│              │ └───────────────────────┘    └────────────────┘ │
│              │ Contribution graph    [Year] [Overall]          │
│              │ Daily activity timeline       Evening review    │
└──────────────┴─────────────────────────────────────────────────┘
```
The home header must identify the selected local date. A historical date shows historical commitments; future dates are plans, not actual records. Current day summary can update throughout day. Prefer actual/target numbers and clear action links to fake scores.

### Detail/workspace pattern
```text
[Back to Learning]       Playwright               [Log session]
Goal / topic mastery   3/12 topics confirmed     60/180 min today
[Roadmap] [Resources] [Practice] [History] [Analytics]
┌─────────────────────────────┬─────────────────────────────┐
│ Module: Locators            │ Next exercise               │
│  □ Basic selectors          │ Write locator test          │
│  ● Assertions               │ [Start focus] [Log result]  │
│  ○ Fixtures                 │ Recent evidence / revisions │
└─────────────────────────────┴─────────────────────────────┘
```
Use this pattern similarly for project, goal, habit, and book detail, not a separate style per feature. The primary CTA should match likely action: log session, add task, record expense, check in, or review.

### History and analytics pattern
```text
[This week ▾] [Area ▾] [Compare previous] [Export]
Actual + target cards with unit and coverage
[Chart with directly labeled units]   [Contribution heatmap]
Record-level history / filter results
Click point or date -> source detail drawer -> correct source
```
### AI planning pattern
```text
Conversations  | User: Adjust my routine now that I commute.
               | Assistant: Retrieved work hours and targets.
               | Proposal: Weekly plan v4 -> v5
               | Old 08:00 learning | New 07:30 learning
               | Conflicts: 0; protected rest: unchanged
               | [Review details] [Approve] [Reject]
               | Composer / attachments / send / stop
```

## Visual design
- Use one coherent spacing scale (4/8/12/16/24/32 px suggested), restrained radii, neutral surfaces, readable text, consistent icon family. Set system tokens for background, surfaces, border, text, primary, danger, success, warning and data colors; light and dark themes.
- Use accent color to denote action; status text/icons supplement color. Areas can have stable colors. Avoid rainbow gradients, glass effects, ornamental badges and repetitive cards. Use typography hierarchy: page title, section heading, body, secondary metadata. Put units next to values.
- Each page has one primary action; secondary actions in row/menu. Avoid card nested in card without semantic reason. Use tables for records, timeline for ordered activity, charts for actual comparisons, form for guided input. 
- Use direct labels, short descriptions, helpful empty-state text and actionable errors. No meaningless welcome banners on every page, no fake AI insight placeholder. Charts should answer a question and allow drill-down.
- Accessible keyboard navigation, focus visible, proper form labels/ARIA, responsive charts with table alternatives, reduced motion, contrast target WCAG AA. Use consistent buttons, confirmation dialog and toasts; no hover-only critical controls.

## Component inventory
AppShell, Sidebar, AppHeader, GlobalQuickLog, DateRangePicker, PeriodTabs, FilterToolbar, StatCard, ActualTargetBar, EmptyState, ErrorState, Skeleton, SourceLink, StatusChip, DataTable, Timeline, FormDrawer, ConfirmDialog, ConflictPreview, VersionDiff, EvidenceField, ContributionHeatmap, ActivityDrawer, ReviewEditor, AIPromptComposer, ActionApprovalCard. Keep existing shared components if they meet requirements; do not create duplicates. Feature-specific charts stay with feature; common formatter/data types live in shared library.

## Universal interaction rules
- Page loading: skeleton of expected structure; preserve selected filters. Secondary cards may load independently.
- Empty: no records means helpful CTA (e.g., add skill). Missing observation means unknown, not zero. No seed data on live dashboard.
- Form: label required/optional, show units, prefill from known context, validate inline + server, disable duplicate submit, keep values on retry, dirty navigation guard. Only show success after backend success.
- Errors: useful message without technical secrets; retry safe GETs; conflict offers reload/compare; auth expiry refresh once then sign-in; deny inaccessible resources.
- Mutations: return persisted id/version; refetch affected query keys or update from response; display pending metrics until projections converge. No page reload needed for routine actions.
- Confirm destructive/bulk/irreversible operations; undo only if backend rollback supported. Accessibility: enter submits form, escape closes non-destructive drawer, focus restored to opener.
- Data editing from module, dashboard, calendar and agent must go through same owning command. All frontend state is derived from real response; no independent local business state.
