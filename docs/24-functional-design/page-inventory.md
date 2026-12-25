# Page inventory and navigation mapping

These are logical page surfaces: use existing routes, tabs, drawers and forms rather than adding redundant screens. The actual repository has not been inspected.

| ID | Module | Page | Suggested route |
|---|---|---|---|
| FDS-01.01 | Identity and authentication | [Sign in](modules/01-identity.md) | `/auth/login` |
| FDS-01.02 | Identity and authentication | [Register and verify email](modules/01-identity.md) | `/auth/register` |
| FDS-01.03 | Identity and authentication | [Password recovery and reset](modules/01-identity.md) | `/auth/forgot-password` |
| FDS-01.04 | Identity and authentication | [Security and devices](modules/01-identity.md) | `/settings/security` |
| FDS-01.05 | Identity and authentication | [Account privacy, export and deletion](modules/01-identity.md) | `/settings/account` |
| FDS-02.01 | Profile, onboarding and preferences | [First-run onboarding](modules/02-profiles.md) | `/onboarding` |
| FDS-02.02 | Profile, onboarding and preferences | [Profile](modules/02-profiles.md) | `/settings/profile` |
| FDS-02.03 | Profile, onboarding and preferences | [Availability and routines](modules/02-profiles.md) | `/settings/availability` |
| FDS-02.04 | Profile, onboarding and preferences | [Life areas and targets](modules/02-profiles.md) | `/settings/life-areas` |
| FDS-02.05 | Profile, onboarding and preferences | [App and AI preferences](modules/02-profiles.md) | `/settings/preferences` |
| FDS-03.01 | AI personal agent | [Assistant conversations](modules/03-ai-agent.md) | `/ai` |
| FDS-03.02 | AI personal agent | [Proposals and approvals](modules/03-ai-agent.md) | `/ai/actions` |
| FDS-03.03 | AI personal agent | [Memory and personalization](modules/03-ai-agent.md) | `/ai/memory` |
| FDS-03.04 | AI personal agent | [Provider, usage and agent settings](modules/03-ai-agent.md) | `/ai/settings` |
| FDS-04.01 | Life areas, goals and milestones | [Goal portfolio](modules/04-goals.md) | `/goals` |
| FDS-04.02 | Life areas, goals and milestones | [Create/edit goal](modules/04-goals.md) | `/goals/new` |
| FDS-04.03 | Life areas, goals and milestones | [Goal detail and milestones](modules/04-goals.md) | `/goals/:goalId` |
| FDS-04.04 | Life areas, goals and milestones | [Goal review and life vision](modules/04-goals.md) | `/goals/review` |
| FDS-05.01 | Hierarchical planning and missions | [Planning hub](modules/05-planning.md) | `/planner` |
| FDS-05.02 | Hierarchical planning and missions | [Plan editor and objective detail](modules/05-planning.md) | `/planner/:planId` |
| FDS-05.03 | Hierarchical planning and missions | [Daily planner / Today plan](modules/05-planning.md) | `/planner/daily` |
| FDS-05.04 | Hierarchical planning and missions | [Mission list and mission builder](modules/05-planning.md) | `/missions` |
| FDS-05.05 | Hierarchical planning and missions | [Mission detail and review](modules/05-planning.md) | `/missions/:missionId` |
| FDS-05.06 | Hierarchical planning and missions | [Version comparison / replan](modules/05-planning.md) | `/planner/:planId/versions` |
| FDS-06.01 | Task management | [Task inbox and Today list](modules/06-tasks.md) | `/tasks` |
| FDS-06.02 | Task management | [Task editor and detail](modules/06-tasks.md) | `/tasks/:taskId` |
| FDS-06.03 | Task management | [Task board](modules/06-tasks.md) | `/tasks/board` |
| FDS-06.04 | Task management | [Recurring tasks and templates](modules/06-tasks.md) | `/tasks/recurring` |
| FDS-07.01 | Habits, discipline and consistency | [Habit Today](modules/07-habits.md) | `/habits` |
| FDS-07.02 | Habits, discipline and consistency | [Create/edit habit and routine](modules/07-habits.md) | `/habits/new` |
| FDS-07.03 | Habits, discipline and consistency | [Habit detail, log and trends](modules/07-habits.md) | `/habits/:habitId` |
| FDS-07.04 | Habits, discipline and consistency | [Discipline and consistency center](modules/07-habits.md) | `/discipline` |
| FDS-08.01 | Technical learning | [Learning overview / skill library](modules/08-learning.md) | `/learning` |
| FDS-08.02 | Technical learning | [Skill roadmap](modules/08-learning.md) | `/learning/skills/:skillId` |
| FDS-08.03 | Technical learning | [Topic detail and practice](modules/08-learning.md) | `/learning/topics/:topicId` |
| FDS-08.04 | Technical learning | [Learning session log](modules/08-learning.md) | `/learning/log` |
| FDS-08.05 | Technical learning | [Assessments and revision](modules/08-learning.md) | `/learning/revision` |
| FDS-08.06 | Technical learning | [Learning analytics](modules/08-learning.md) | `/learning/analytics` |
| FDS-09.01 | Personal projects | [Portfolio and idea inbox](modules/09-projects.md) | `/projects` |
| FDS-09.02 | Personal projects | [Project setup and overview](modules/09-projects.md) | `/projects/:projectId` |
| FDS-09.03 | Personal projects | [Roadmap and milestones](modules/09-projects.md) | `/projects/:projectId/roadmap` |
| FDS-09.04 | Personal projects | [Project board and work backlog](modules/09-projects.md) | `/projects/:projectId/board` |
| FDS-09.05 | Personal projects | [Project work log and time tracker](modules/09-projects.md) | `/projects/:projectId/logs` |
| FDS-09.06 | Personal projects | [Deliverables, releases and risks](modules/09-projects.md) | `/projects/:projectId/delivery` |
| FDS-09.07 | Personal projects | [Project finance and performance](modules/09-projects.md) | `/projects/:projectId/analytics` |
| FDS-10.01 | Health, fitness and lifestyle | [Wellness overview](modules/10-health.md) | `/health` |
| FDS-10.02 | Health, fitness and lifestyle | [Workout plans and sessions](modules/10-health.md) | `/health/fitness` |
| FDS-10.03 | Health, fitness and lifestyle | [Sleep and recovery](modules/10-health.md) | `/health/sleep` |
| FDS-10.04 | Health, fitness and lifestyle | [Meals, water and groceries](modules/10-health.md) | `/health/nutrition` |
| FDS-10.05 | Health, fitness and lifestyle | [Lifestyle routines and wellness history](modules/10-health.md) | `/health/lifestyle` |
| FDS-11.01 | Money management | [Finance overview](modules/11-finance.md) | `/finance` |
| FDS-11.02 | Money management | [Accounts and balance reconciliation](modules/11-finance.md) | `/finance/accounts` |
| FDS-11.03 | Money management | [Transaction history and editor](modules/11-finance.md) | `/finance/transactions` |
| FDS-11.04 | Money management | [Budgets and spending plan](modules/11-finance.md) | `/finance/budgets` |
| FDS-11.05 | Money management | [Bills and recurring income/expense](modules/11-finance.md) | `/finance/bills` |
| FDS-11.06 | Money management | [Savings goals and investments](modules/11-finance.md) | `/finance/savings` |
| FDS-11.07 | Money management | [Financial reports](modules/11-finance.md) | `/finance/analytics` |
| FDS-12.01 | XP, levels and achievements | [XP and level profile](modules/12-gamification.md) | `/achievements` |
| FDS-12.02 | XP, levels and achievements | [XP history and rules](modules/12-gamification.md) | `/achievements/xp` |
| FDS-12.03 | XP, levels and achievements | [Badges and personal bests](modules/12-gamification.md) | `/achievements/badges` |
| FDS-12.04 | XP, levels and achievements | [Challenges and streaks](modules/12-gamification.md) | `/challenges` |
| FDS-13.01 | Focus, productivity and time tracking | [Focus timer](modules/13-focus.md) | `/focus` |
| FDS-13.02 | Focus, productivity and time tracking | [Time logs and time allocation](modules/13-focus.md) | `/focus/logs` |
| FDS-13.03 | Focus, productivity and time tracking | [Distractions and screen time](modules/13-focus.md) | `/focus/distractions` |
| FDS-13.04 | Focus, productivity and time tracking | [Productivity analytics](modules/13-focus.md) | `/focus/analytics` |
| FDS-14.01 | Communication and professional development | [Communication overview](modules/14-professional-development.md) | `/communication` |
| FDS-14.02 | Communication and professional development | [Practice and exercises](modules/14-professional-development.md) | `/communication/practice` |
| FDS-14.03 | Communication and professional development | [Vocabulary and revision](modules/14-professional-development.md) | `/communication/vocabulary` |
| FDS-14.04 | Communication and professional development | [Interview and career development](modules/14-professional-development.md) | `/communication/career` |
| FDS-14.05 | Communication and professional development | [Communication history and improvement](modules/14-professional-development.md) | `/communication/analytics` |
| FDS-15.01 | Reading and knowledge management | [Reading library](modules/15-knowledge.md) | `/reading` |
| FDS-15.02 | Reading and knowledge management | [Book detail and reading log](modules/15-knowledge.md) | `/reading/:bookId` |
| FDS-15.03 | Reading and knowledge management | [Knowledge workspace](modules/15-knowledge.md) | `/knowledge` |
| FDS-15.04 | Reading and knowledge management | [Note editor and linked resources](modules/15-knowledge.md) | `/knowledge/notes/:noteId` |
| FDS-15.05 | Reading and knowledge management | [Reading analytics](modules/15-knowledge.md) | `/reading/analytics` |
| FDS-16.01 | Journal, reflection and improvement | [Journal timeline](modules/16-journal.md) | `/journal` |
| FDS-16.02 | Journal, reflection and improvement | [Daily journal and reflection editor](modules/16-journal.md) | `/journal/:date` |
| FDS-16.03 | Journal, reflection and improvement | [Review center](modules/16-journal.md) | `/reviews` |
| FDS-16.04 | Journal, reflection and improvement | [Improvement action tracker](modules/16-journal.md) | `/improvement` |
| FDS-17.01 | Dashboard, analytics and contribution graphs | [Today dashboard](modules/17-analytics.md) | `/dashboard` |
| FDS-17.02 | Dashboard, analytics and contribution graphs | [Unified daily activity history](modules/17-analytics.md) | `/activity` |
| FDS-17.03 | Dashboard, analytics and contribution graphs | [Overall progress and life areas](modules/17-analytics.md) | `/analytics` |
| FDS-17.04 | Dashboard, analytics and contribution graphs | [Area-specific performance](modules/17-analytics.md) | `/analytics/areas/:areaId` |
| FDS-17.05 | Dashboard, analytics and contribution graphs | [Contribution graph and date drilldown](modules/17-analytics.md) | `/analytics/contributions` |
| FDS-17.06 | Dashboard, analytics and contribution graphs | [Reports and dashboard customization](modules/17-analytics.md) | `/analytics/reports` |
| FDS-18.01 | Calendar and scheduling | [Calendar day/week/month/agenda](modules/18-calendar.md) | `/calendar` |
| FDS-18.02 | Calendar and scheduling | [Event editor and details](modules/18-calendar.md) | `/calendar/events/:eventId` |
| FDS-18.03 | Calendar and scheduling | [Schedule conflicts and export](modules/18-calendar.md) | `/calendar/conflicts` |
| FDS-19.01 | Notifications, reminders and reviews automation | [Notification inbox](modules/19-notifications.md) | `/notifications` |
| FDS-19.02 | Notifications, reminders and reviews automation | [Reminder rules](modules/19-notifications.md) | `/notifications/reminders` |
| FDS-19.03 | Notifications, reminders and reviews automation | [Notification preferences and scheduled reviews](modules/19-notifications.md) | `/settings/notifications` |
| FDS-20.01 | Settings, privacy and platform administration | [Settings home and privacy controls](modules/20-administration.md) | `/settings` |
| FDS-20.02 | Settings, privacy and platform administration | [Admin overview](modules/20-administration.md) | `/admin` |
| FDS-20.03 | Settings, privacy and platform administration | [Admin users and account actions](modules/20-administration.md) | `/admin/users` |
| FDS-20.04 | Settings, privacy and platform administration | [Admin feature flags and AI operations](modules/20-administration.md) | `/admin/configuration` |
| FDS-20.05 | Settings, privacy and platform administration | [Jobs, system health and audit](modules/20-administration.md) | `/admin/operations` |
