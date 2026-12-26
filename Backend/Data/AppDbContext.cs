using Backend.BuildingBlocks.Outbox;
using Backend.Modules.Administration.Domain;
using Backend.Modules.AiAgent.Domain;
using Backend.Modules.Analytics.Domain;
using Backend.Modules.Calendar.Domain;
using Backend.Modules.Discipline.Domain;
using Backend.Modules.Finance.Domain;
using Backend.Modules.Focus.Domain;
using Backend.Modules.Gamification.Domain;
using Backend.Modules.Goals.Domain;
using Backend.Modules.Habits.Domain;
using Backend.Modules.Health.Domain;
using Backend.Modules.Identity.Domain;
using Backend.Modules.Journal.Domain;
using Backend.Modules.Knowledge.Domain;
using Backend.Modules.Learning.Domain;
using Backend.Modules.Notifications.Domain;
using Backend.Modules.Planning.Domain;
using Backend.Modules.ProfessionalDevelopment.Domain;
using Backend.Modules.Profiles.Domain;
using Backend.Modules.Projects.Domain;
using Backend.Modules.Reviews.Domain;
using Backend.Modules.Tasks.Domain;
using Microsoft.EntityFrameworkCore;

namespace Backend.Data;

public class AppDbContext(DbContextOptions<AppDbContext> options) : DbContext(options)
{
    public DbSet<User> Users => Set<User>();
    public DbSet<UserSession> UserSessions => Set<UserSession>();
    public DbSet<RefreshToken> RefreshTokens => Set<RefreshToken>();
    public DbSet<UserProfile> UserProfiles => Set<UserProfile>();
    public DbSet<UserPreference> UserPreferences => Set<UserPreference>();
    public DbSet<OutboxMessage> OutboxMessages => Set<OutboxMessage>();

    // Phase 2: Analytics (Unified Activity), Goals, Planning, Tasks, Habits, Calendar, Projects
    public DbSet<ActivityProjection> ActivityProjections => Set<ActivityProjection>();
    public DbSet<ActivityLink> ActivityLinks => Set<ActivityLink>();
    public DbSet<Goal> Goals => Set<Goal>();
    public DbSet<GoalMilestone> GoalMilestones => Set<GoalMilestone>();
    public DbSet<Mission> Missions => Set<Mission>();
    public DbSet<Plan> Plans => Set<Plan>();
    public DbSet<PlanVersion> PlanVersions => Set<PlanVersion>();
    public DbSet<ScheduleBlock> ScheduleBlocks => Set<ScheduleBlock>();
    public DbSet<ScheduleTemplate> ScheduleTemplates => Set<ScheduleTemplate>();
    public DbSet<TemplateRule> TemplateRules => Set<TemplateRule>();
    public DbSet<ScheduleOverride> ScheduleOverrides => Set<ScheduleOverride>();
    public DbSet<BlockActualLink> BlockActualLinks => Set<BlockActualLink>();
    public DbSet<DailyPriorityLink> DailyPriorityLinks => Set<DailyPriorityLink>();
    public DbSet<TargetVersion> TargetVersions => Set<TargetVersion>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
    public DbSet<TaskChecklistItem> TaskChecklistItems => Set<TaskChecklistItem>();
    public DbSet<Habit> Habits => Set<Habit>();
    public DbSet<HabitLog> HabitLogs => Set<HabitLog>();
    public DbSet<CalendarEvent> CalendarEvents => Set<CalendarEvent>();
    public DbSet<Project> Projects => Set<Project>();
    public DbSet<ProjectIdea> ProjectIdeas => Set<ProjectIdea>();
    public DbSet<ProjectMilestone> ProjectMilestones => Set<ProjectMilestone>();
    public DbSet<ProjectWorkSession> ProjectWorkSessions => Set<ProjectWorkSession>();

    // Phase 3: AI Agent
    public DbSet<AiConversation> AiConversations => Set<AiConversation>();
    public DbSet<AiMessage> AiMessages => Set<AiMessage>();
    public DbSet<AiMemory> AiMemories => Set<AiMemory>();
    public DbSet<AiProposal> AiProposals => Set<AiProposal>();
    public DbSet<AiToolExecution> AiToolExecutions => Set<AiToolExecution>();

    // Phase 4: Gamification, Learning, Finance
    public DbSet<XpEntry> XpEntries => Set<XpEntry>();
    public DbSet<XpImpactPolicyVersion> XpImpactPolicyVersions => Set<XpImpactPolicyVersion>();
    public DbSet<DailyImpactReconciliation> DailyImpactReconciliations => Set<DailyImpactReconciliation>();

    // Discipline & Avoidance Impact Extension (AIP-01..22)
    public DbSet<AvoidanceRule> AvoidanceRules => Set<AvoidanceRule>();
    public DbSet<AvoidanceOccurrence> AvoidanceOccurrences => Set<AvoidanceOccurrence>();
    public DbSet<DisruptionIncident> DisruptionIncidents => Set<DisruptionIncident>();
    public DbSet<ImpactLink> ImpactLinks => Set<ImpactLink>();
    public DbSet<BreachAssessment> BreachAssessments => Set<BreachAssessment>();
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<LearningSession> LearningSessions => Set<LearningSession>();
    public DbSet<FinanceAccount> FinanceAccounts => Set<FinanceAccount>();
    public DbSet<FinanceTransaction> FinanceTransactions => Set<FinanceTransaction>();
    public DbSet<FinanceBudget> FinanceBudgets => Set<FinanceBudget>();

    // Phase 5: Focus, Professional Development, Learning & Projects Lifecycle
    public DbSet<FocusSession> FocusSessions => Set<FocusSession>();
    public DbSet<FocusSegment> FocusSegments => Set<FocusSegment>();
    public DbSet<TimeCategory> TimeCategories => Set<TimeCategory>();
    public DbSet<TimeBudgetVersion> TimeBudgetVersions => Set<TimeBudgetVersion>();
    public DbSet<TimeLog> TimeLogs => Set<TimeLog>();
    public DbSet<DistractionLog> DistractionLogs => Set<DistractionLog>();
    public DbSet<ScreenTimeLog> ScreenTimeLogs => Set<ScreenTimeLog>();
    public DbSet<PracticeSession> PracticeSessions => Set<PracticeSession>();
    public DbSet<LearningTopic> LearningTopics => Set<LearningTopic>();
    public DbSet<LearningAssessment> LearningAssessments => Set<LearningAssessment>();
    public DbSet<ProjectDeliverable> ProjectDeliverables => Set<ProjectDeliverable>();
    public DbSet<ProjectRelease> ProjectReleases => Set<ProjectRelease>();
    public DbSet<ProjectRisk> ProjectRisks => Set<ProjectRisk>();

    // Phase 6: Health, Knowledge, Journal
    public DbSet<WorkoutLog> WorkoutLogs => Set<WorkoutLog>();
    public DbSet<SleepLog> SleepLogs => Set<SleepLog>();
    public DbSet<MealLog> MealLogs => Set<MealLog>();
    public DbSet<WaterLog> WaterLogs => Set<WaterLog>();
    public DbSet<Book> Books => Set<Book>();
    public DbSet<ReadingSession> ReadingSessions => Set<ReadingSession>();
    public DbSet<KnowledgeNote> KnowledgeNotes => Set<KnowledgeNote>();
    public DbSet<JournalEntry> JournalEntries => Set<JournalEntry>();

    // Phase 7: Notifications & Reviews
    public DbSet<Notification> Notifications => Set<Notification>();
    public DbSet<NotificationPreference> NotificationPreferences => Set<NotificationPreference>();
    public DbSet<PeriodReview> PeriodReviews => Set<PeriodReview>();
    public DbSet<ImprovementAction> ImprovementActions => Set<ImprovementAction>();

    // Phase 8: Administration
    public DbSet<AuditLog> AuditLogs => Set<AuditLog>();
    public DbSet<FeatureFlag> FeatureFlags => Set<FeatureFlag>();
    public DbSet<ExportRequest> ExportRequests => Set<ExportRequest>();

    protected override void OnModelCreating(ModelBuilder modelBuilder)
    {
        base.OnModelCreating(modelBuilder);

        modelBuilder.Entity<User>(e =>
        {
            e.ToTable("users", "identity");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.NormalizedEmail).IsUnique();
            e.Property(x => x.Email).HasMaxLength(320).IsRequired();
            e.Property(x => x.NormalizedEmail).HasMaxLength(320).IsRequired();
            e.Property(x => x.PasswordHash).IsRequired();
            e.Property(x => x.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<UserSession>(e =>
        {
            e.ToTable("user_sessions", "identity");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.UserId, x.IsRevoked });
            e.Property(x => x.DeviceName).HasMaxLength(120).IsRequired();
        });

        modelBuilder.Entity<RefreshToken>(e =>
        {
            e.ToTable("refresh_tokens", "identity");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.TokenHash).IsUnique();
            e.HasIndex(x => x.FamilyId);
            e.Property(x => x.TokenHash).HasMaxLength(128).IsRequired();
        });

        modelBuilder.Entity<UserProfile>(e =>
        {
            e.ToTable("user_profiles", "profiles");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.UserId).IsUnique();
            e.Property(x => x.DisplayName).HasMaxLength(120).IsRequired();
            e.Property(x => x.TimezoneId).HasMaxLength(64).IsRequired();
            e.Property(x => x.CurrencyCode).HasMaxLength(3).IsRequired();
            e.Property(x => x.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<UserPreference>(e =>
        {
            e.ToTable("user_preferences", "profiles");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.UserId, x.Key }).IsUnique();
            e.Property(x => x.Key).HasMaxLength(100).IsRequired();
        });

        modelBuilder.Entity<OutboxMessage>(e =>
        {
            e.ToTable("outbox_messages", "shared");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.ProcessedAtUtc, x.OccurredAtUtc });
            e.Property(x => x.EventType).HasMaxLength(160).IsRequired();
        });

        modelBuilder.Entity<ActivityProjection>(e =>
        {
            e.ToTable("activity_projections", "analytics");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.SourceModule, x.SourceType, x.SourceId, x.OccurrenceId }).IsUnique();
            e.HasIndex(x => new { x.OwnerId, x.LocalDate });
            e.Property(x => x.Title).HasMaxLength(300).IsRequired();
        });

        modelBuilder.Entity<ActivityLink>(e =>
        {
            e.ToTable("activity_links", "analytics");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.ActivityId });
        });

        modelBuilder.Entity<Goal>(e =>
        {
            e.ToTable("goals", "goals");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Status });
            e.Property(x => x.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<GoalMilestone>(e =>
        {
            e.ToTable("goal_milestones", "goals");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.GoalId });
        });

        modelBuilder.Entity<Mission>(e => { e.ToTable("missions", "planning"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<Plan>(e =>
        {
            e.ToTable("plans", "planning");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Status, x.StartDate });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<PlanVersion>(e => { e.ToTable("plan_versions", "planning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.PlanId, x.VersionNumber }).IsUnique(); });
        modelBuilder.Entity<ScheduleBlock>(e =>
        {
            e.ToTable("schedule_blocks", "planning");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Date, x.IsDraft });
            e.HasIndex(x => new { x.OwnerId, x.LogicalBlockId });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<ScheduleTemplate>(e =>
        {
            e.ToTable("schedule_templates", "planning");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Status });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<TemplateRule>(e =>
        {
            e.ToTable("template_rules", "planning");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.TemplateId });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<ScheduleOverride>(e =>
        {
            e.ToTable("schedule_overrides", "planning");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.TemplateRuleId, x.OccurrenceDate }).IsUnique();
        });
        modelBuilder.Entity<BlockActualLink>(e =>
        {
            e.ToTable("block_actual_links", "planning");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.ScheduleBlockId, x.SourceType, x.SourceId }).IsUnique();
        });
        modelBuilder.Entity<DailyPriorityLink>(e =>
        {
            e.ToTable("daily_priority_links", "planning");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Date, x.Rank });
        });
        modelBuilder.Entity<TargetVersion>(e => { e.ToTable("target_versions", "planning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.LifeArea, x.EffectiveFrom }); });

        modelBuilder.Entity<TaskItem>(e =>
        {
            e.ToTable("tasks", "tasks");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Status, x.DueDate });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<TaskChecklistItem>(e =>
        {
            e.ToTable("task_checklist_items", "tasks");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.TaskId });
        });

        modelBuilder.Entity<Habit>(e =>
        {
            e.ToTable("habits", "habits");
            e.HasKey(x => x.Id);
            e.HasIndex(x => x.OwnerId);
            e.Property(x => x.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<HabitLog>(e =>
        {
            e.ToTable("habit_logs", "habits");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.HabitId, x.LocalDate }).IsUnique();
        });

        modelBuilder.Entity<CalendarEvent>(e =>
        {
            e.ToTable("calendar_events", "calendar");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.StartsAtUtc });
        });

        modelBuilder.Entity<Project>(e =>
        {
            e.ToTable("projects", "projects");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Status });
            e.Property(x => x.Version).IsConcurrencyToken();
        });

        modelBuilder.Entity<ProjectIdea>(e => { e.ToTable("project_ideas", "projects"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<ProjectMilestone>(e => { e.ToTable("project_milestones", "projects"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.ProjectId, x.TargetDate }); });
        modelBuilder.Entity<ProjectWorkSession>(e => { e.ToTable("project_work_sessions", "projects"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.ProjectId, x.OccurredAtUtc }); });

        modelBuilder.Entity<AiConversation>(e => { e.ToTable("ai_conversations", "ai_agent"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.UpdatedAtUtc }); });
        modelBuilder.Entity<AiMessage>(e => { e.ToTable("ai_messages", "ai_agent"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.ConversationId, x.CreatedAtUtc }); });
        modelBuilder.Entity<AiMemory>(e => { e.ToTable("ai_memories", "ai_agent"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<AiProposal>(e => { e.ToTable("ai_proposals", "ai_agent"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.Status }); });
        modelBuilder.Entity<AiToolExecution>(e => { e.ToTable("ai_tool_executions", "ai_agent"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.IdempotencyKey }).IsUnique(); });

        modelBuilder.Entity<XpEntry>(e =>
        {
            e.ToTable("xp_entries", "gamification");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.RewardKey }).IsUnique();
            e.HasIndex(x => new { x.OwnerId, x.AttributedLocalDate, x.EntryType });
        });
        modelBuilder.Entity<XpImpactPolicyVersion>(e =>
        {
            e.ToTable("xp_impact_policy_versions", "gamification");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.PolicyVersion }).IsUnique();
            e.HasIndex(x => new { x.OwnerId, x.EffectiveFrom });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<DailyImpactReconciliation>(e =>
        {
            e.ToTable("daily_impact_reconciliations", "gamification");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.LocalDate }).IsUnique();
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<AvoidanceRule>(e =>
        {
            e.ToTable("avoidance_rules", "discipline");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Status });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<AvoidanceOccurrence>(e =>
        {
            e.ToTable("avoidance_occurrences", "discipline");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.OccurrenceKey }).IsUnique();
            e.HasIndex(x => new { x.OwnerId, x.LocalDate });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<DisruptionIncident>(e =>
        {
            e.ToTable("disruption_incidents", "discipline");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.LocalDate, x.Classification });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<ImpactLink>(e =>
        {
            e.ToTable("impact_links", "discipline");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.IncidentId });
            e.HasIndex(x => new { x.OwnerId, x.TargetType, x.TargetId });
        });
        modelBuilder.Entity<BreachAssessment>(e =>
        {
            e.ToTable("breach_assessments", "discipline");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.LocalDate, x.ChargeGroupKey });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<Skill>(e => { e.ToTable("skills", "learning"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<LearningSession>(e => { e.ToTable("learning_sessions", "learning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.SkillId }); });
        modelBuilder.Entity<FinanceAccount>(e => { e.ToTable("accounts", "finance"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<FinanceTransaction>(e => { e.ToTable("transactions", "finance"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.LocalDate }); });
        modelBuilder.Entity<FinanceBudget>(e => { e.ToTable("budgets", "finance"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.Category, x.Year, x.Month }).IsUnique(); });

        modelBuilder.Entity<FocusSession>(e =>
        {
            e.ToTable("focus_sessions", "focus");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.StartedAtUtc });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<FocusSegment>(e =>
        {
            e.ToTable("focus_segments", "focus");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.FocusSessionId, x.StartUtc });
        });
        modelBuilder.Entity<TimeCategory>(e =>
        {
            e.ToTable("time_categories", "focus");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Slug }).IsUnique();
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<TimeBudgetVersion>(e =>
        {
            e.ToTable("time_budget_versions", "focus");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.PeriodType, x.EffectiveFrom });
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<TimeLog>(e =>
        {
            e.ToTable("time_logs", "focus");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.LocalDate });
            e.HasIndex(x => new { x.OwnerId, x.StartUtc, x.EndUtc });
            e.HasIndex(x => new { x.OwnerId, x.ClientId })
                .IsUnique()
                .HasFilter("\"ClientId\" IS NOT NULL");
            e.Property(x => x.Version).IsConcurrencyToken();
        });
        modelBuilder.Entity<DistractionLog>(e =>
        {
            e.ToTable("distraction_logs", "focus");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.LocalDate });
        });
        modelBuilder.Entity<ScreenTimeLog>(e =>
        {
            e.ToTable("screen_time_logs", "focus");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.LocalDate });
        });
        modelBuilder.Entity<PracticeSession>(e => { e.ToTable("practice_sessions", "professional_development"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.OccurredAtUtc }); });
        modelBuilder.Entity<LearningTopic>(e => { e.ToTable("learning_topics", "learning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.SkillId }); });
        modelBuilder.Entity<LearningAssessment>(e => { e.ToTable("learning_assessments", "learning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.SkillId }); });
        modelBuilder.Entity<ProjectDeliverable>(e => { e.ToTable("project_deliverables", "projects"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.ProjectId }); });
        modelBuilder.Entity<ProjectRelease>(e => { e.ToTable("project_releases", "projects"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.ProjectId }); });
        modelBuilder.Entity<ProjectRisk>(e => { e.ToTable("project_risks", "projects"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.ProjectId }); });

        modelBuilder.Entity<WorkoutLog>(e => { e.ToTable("workout_logs", "health"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.OccurredAtUtc }); });
        modelBuilder.Entity<SleepLog>(e => { e.ToTable("sleep_logs", "health"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.SleepEndUtc }); });
        modelBuilder.Entity<MealLog>(e => { e.ToTable("meal_logs", "health"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.OccurredAtUtc }); });
        modelBuilder.Entity<WaterLog>(e => { e.ToTable("water_logs", "health"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.LocalDate }); });
        modelBuilder.Entity<Book>(e => { e.ToTable("books", "knowledge"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<ReadingSession>(e => { e.ToTable("reading_sessions", "knowledge"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.BookId }); });
        modelBuilder.Entity<KnowledgeNote>(e => { e.ToTable("notes", "knowledge"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<JournalEntry>(e => { e.ToTable("entries", "journal"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.LocalDate }); });

        modelBuilder.Entity<Notification>(e => { e.ToTable("notifications", "notifications"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.DeduplicationKey }).IsUnique(); });
        modelBuilder.Entity<NotificationPreference>(e => { e.ToTable("preferences", "notifications"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId).IsUnique(); });
        modelBuilder.Entity<PeriodReview>(e => { e.ToTable("period_reviews", "reviews"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.PeriodType, x.PeriodStart, x.ReviewVersion }).IsUnique(); });
        modelBuilder.Entity<ImprovementAction>(e => { e.ToTable("improvement_actions", "reviews"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.ReviewId }); });

        modelBuilder.Entity<AuditLog>(e => { e.ToTable("audit_logs", "administration"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.OccurredAtUtc }); });
        modelBuilder.Entity<FeatureFlag>(e => { e.ToTable("feature_flags", "administration"); e.HasKey(x => x.Id); e.HasIndex(x => x.Key).IsUnique(); });
        modelBuilder.Entity<ExportRequest>(e => { e.ToTable("export_requests", "administration"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
    }
}
