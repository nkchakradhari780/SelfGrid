# UI/UX specification
Responsive desktop-first web, dark/light themes, accessible contrast, keyboard navigation, reduced motion. Sidebar groups Today (dashboard/planner/tasks/habits/calendar), Growth (goals/missions/learning/projects/focus), Life (health/finance/reading/journal), Insights (analytics/achievements), AI and settings.
Dashboard: greeting, mission progress, today schedule, XP, streaks, learning hours, budget, next actions; reorder/hide widgets. AI: conversation list, streaming chat, structured proposal diff, approve/reject, execution status. Planner: hierarchy tree plus calendar; tasks list/board; finance summary plus transaction form; learning roadmap plus session log. Every screen has loading, empty, error and permission states.
Wireframe baseline: left sidebar | top search and quick create | main content grid | optional AI panel. On narrow screens collapse navigation and stack cards. Use design tokens for spacing, typography and color. No native wallpaper UI now. Detailed visual mockups pending.

## Integrated screens
See 21-integrated-development/15-api-and-ui-extension.md. Every feature has log/history/progress views and a shared Today timeline; overall progress includes period filters and drill-down.


Project workspace and portfolio screens: see 22-personal-projects/05-technical-contracts-and-acceptance.md.


## V4 contribution graph update

Dashboard and feature pages include accessible GitHub-style calendar heatmap, filters and daily drilldown. See 23-contribution-graphs/03-ui-and-acceptance.md.
