# Database design baseline
PostgreSQL schemas per module; UUID primary keys, owner_id on user records, created_at/updated_at timestamptz, version for mutable aggregates. Composite owner/id constraints for user-owned relationships where feasible. EF migrations are authoritative; schema changes reviewed.

| Module | Entity inventory |
|---|---|
| Identity | User, Session, RefreshToken |
| Profiles | Profile, Preference, Availability |
| AI Agent | Conversation, Message, Memory, AgentRun, Proposal, ToolExecution |
| Goals | Goal, Milestone, ProgressLog |
| Planning | Mission, Plan, PlanVersion, ScheduleBlock |
| Tasks | Task, Dependency, ChecklistItem, ActivityLog |
| Habits | Habit, HabitSchedule, HabitLog |
| Learning | Skill, Topic, LearningSession, Assessment, Revision |
| Projects | Project, ProjectPhase, ProjectMilestone |
| Health | Workout, SleepLog, MealLog, WaterLog |
| Finance | Account, Transaction, Transfer, Budget, SavingsGoal, Valuation |
| Gamification | XpEntry, Level, Achievement, UserAchievement |
| Focus | FocusSession, TimeLog |
| Professional Development | Exercise, PracticeSession |
| Knowledge | Book, ReadingSession, Note, Tag |
| Journal | JournalEntry, Reflection |
| Analytics | MetricSnapshot, DashboardLayout |
| Calendar | CalendarEvent, Recurrence |
| Notifications | Notification, Preference, Delivery |
| Administration | AuditLog, FeatureFlag, ExportRequest |

Core relationships: User 1:N Goal, Goal 1:N Milestone, Plan 1:N PlanVersion, PlanVersion 1:N ScheduleBlock, Task N:1 Goal/Project (optional), Habit 1:N HabitLog, Conversation 1:N Message, Account 1:N Transaction. XP entries reference unique source events. Index owner/status/due date for tasks, owner/date for logs and transactions, conversation/created_at for messages. Embeddings include model and dimension; never search across owners.

Detailed column-level schema and migrations remain to be finalized per slice; do not treat this inventory as executable DDL.

## Integrated tracking additions
Analytics owns ActivityProjection, ActivityLink, MetricSnapshot, Review, ReviewVersion and ImprovementAction (or explicitly documented review module). Planning owns effective-dated TargetVersion; source modules own activity records. Use unique source identity and owner/date indexes; review unique owner/period/version; outbox event IDs and consumer checkpoints. See 21-integrated-development/11-unified-activity-log.md and 12-period-reviews-and-improvement.md. Full DDL remains pending.


Project extension: see 22-personal-projects/05-technical-contracts-and-acceptance.md for ownership, entities and indexes.


## V4 contribution graph update

Contribution facts, dimensions and daily aggregates: see 23-contribution-graphs/02-data-and-api.md.
