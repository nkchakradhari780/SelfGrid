# Functional requirements and acceptance criteria

All requirements apply to authenticated owner unless explicitly public. Each module supports relevant create/read/update/archive, filtering, pagination, validation and audit.

## FR-01 — Identity
Register, verify email, login, logout, reset/change password, remember me, list/revoke devices, account deletion/export.

Acceptance: Register then login; revoke session and reject subsequent protected requests.

## FR-02 — Profiles
Conversational onboarding, timezone, currency, work hours, commute, sleep, available study time, preferences, life areas.

Acceptance: Change work hours and preview affected schedule.

## FR-03 — AI Agent
Chat history, streaming, search, archive, attachments, model selection, structured plans, tool calls, approvals, memory, usage limits.

Acceptance: Generate a plan, approve it once, verify persisted tasks.

## FR-04 — Goals
Life vision, long-term and annual goals, SMART targets, milestones, dependencies, progress logs, pause/archive.

Acceptance: Complete a milestone and verify goal progress.

## FR-05 — Planning
Yearly, quarterly, monthly, weekly, daily plans; custom missions, phases, time blocks, versioning, rescheduling.

Acceptance: Preview schedule conflicts and approve a new version.

## FR-06 — Tasks
CRUD, subtasks, checklist, recurrence, priority, due dates, board/list/calendar, attachments, time logs, bulk actions.

Acceptance: Complete twice and award XP once.

## FR-07 — Habits
Daily/weekly/custom recurrence, numeric/duration/boolean logs, streaks, rest days, heatmap, pause.

Acceptance: Log a habit and verify streak across planned rest.

## FR-08 — Learning
Skills, roadmaps, topics, prerequisites, resources, exercises, assessments, revision, session logs.

Acceptance: Log session and assessment; show separate hours and mastery.

## FR-09 — Projects
Personal projects, phases, milestones, backlog, Kanban, repository links, notes, deadlines.

Acceptance: Link task to project and learning goal without double counting.

## FR-10 — Health
Workout plans/logs, sets/reps, sleep, meals, water, groceries, cooking, chores, recovery.

Acceptance: Log overnight sleep and show correct duration.

## FR-11 — Finance
Accounts, income, expenses, transfers, budgets, bills, recurring transactions, savings, SIP/FD/investment records, net worth.

Acceptance: Transfer between accounts; verify unchanged net worth and spending.

## FR-12 — Gamification
XP ledger, levels, badges, challenges, milestones, personal bests, streaks.

Acceptance: Retry completion and reverse it; verify ledger balance.

## FR-13 — Focus
Time blocks, Pomodoro, pause/resume, manual time logs, distraction and screen-time records.

Acceptance: Pause timer and verify actual active duration.

## FR-14 — Professional Development
English, vocabulary, speaking prompts, writing feedback, mock interviews, networking goals.

Acceptance: Save practice and show history.

## FR-15 — Knowledge
Books, pages, reading sessions, notes, tags, resources, attachments, semantic search.

Acceptance: Log pages and retrieve related authorized notes.

## FR-16 — Journal
Daily/weekly/monthly/yearly reflection, mood, energy, gratitude, private entries.

Acceptance: Create private entry and deny unauthorized retrieval.

## FR-17 — Analytics
Dashboard widgets, daily to yearly reports, trends, heatmaps, comparisons, export.

Acceptance: Compare dashboard counts with source records.

## FR-18 — Calendar
Day/week/month/agenda, drag/drop, recurrence, filters, conflict detection, iCalendar export.

Acceptance: Move event and update linked schedule.

## FR-19 — Notifications
In-app/email/browser reminders, quiet hours, snooze, daily/weekly/monthly reviews.

Acceptance: Retry job without duplicate notification.

## FR-20 — Administration
Account status, feature flags, health, AI usage, jobs, privacy settings, export/deletion.

Acceptance: Admin suspends account but cannot read journal.

## Integrated development requirements (mandatory)
See [integrated development specifications](21-integrated-development/) INT-01 through INT-15. Each life area requires independent logs, targets, period reports and unified activity integration. These extend FR-01–20, not optional future scope.


## Personal project expansion
PP-01 idea portfolio; PP-02 lifecycle and deliverables; PP-03 scheduling; PP-04 canonical work logs and period tracking; PP-05 project finance; PP-06 outcomes and improvement; PP-07 AI and authorized integrations; PP-08 technical contracts and quality gates. See 22-personal-projects/.


## V4 contribution graph update

CG-01–CG-10: overall and per-area GitHub-style contribution graphs, period filters, daily drilldown, accessible rendering and deduplicated canonical records. See 23-contribution-graphs/.
