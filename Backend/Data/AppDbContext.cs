using Backend.BuildingBlocks.Outbox;
using Backend.Modules.AiAgent.Domain;
using Backend.Modules.Analytics.Domain;
using Backend.Modules.Calendar.Domain;
using Backend.Modules.Finance.Domain;
using Backend.Modules.Focus.Domain;
using Backend.Modules.Gamification.Domain;
using Backend.Modules.Goals.Domain;
using Backend.Modules.Habits.Domain;
using Backend.Modules.Identity.Domain;
using Backend.Modules.Learning.Domain;
using Backend.Modules.Planning.Domain;
using Backend.Modules.ProfessionalDevelopment.Domain;
using Backend.Modules.Profiles.Domain;
using Backend.Modules.Projects.Domain;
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
    public DbSet<TargetVersion> TargetVersions => Set<TargetVersion>();
    public DbSet<TaskItem> Tasks => Set<TaskItem>();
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
    public DbSet<Skill> Skills => Set<Skill>();
    public DbSet<LearningSession> LearningSessions => Set<LearningSession>();
    public DbSet<FinanceAccount> FinanceAccounts => Set<FinanceAccount>();
    public DbSet<FinanceTransaction> FinanceTransactions => Set<FinanceTransaction>();
    public DbSet<FinanceBudget> FinanceBudgets => Set<FinanceBudget>();

    // Phase 5: Focus, Professional Development, Learning & Projects Lifecycle
    public DbSet<FocusSession> FocusSessions => Set<FocusSession>();
    public DbSet<PracticeSession> PracticeSessions => Set<PracticeSession>();
    public DbSet<LearningTopic> LearningTopics => Set<LearningTopic>();
    public DbSet<LearningAssessment> LearningAssessments => Set<LearningAssessment>();
    public DbSet<ProjectDeliverable> ProjectDeliverables => Set<ProjectDeliverable>();
    public DbSet<ProjectRelease> ProjectReleases => Set<ProjectRelease>();
    public DbSet<ProjectRisk> ProjectRisks => Set<ProjectRisk>();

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
        modelBuilder.Entity<Plan>(e => { e.ToTable("plans", "planning"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<PlanVersion>(e => { e.ToTable("plan_versions", "planning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.PlanId, x.VersionNumber }).IsUnique(); });
        modelBuilder.Entity<ScheduleBlock>(e => { e.ToTable("schedule_blocks", "planning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.Date }); });
        modelBuilder.Entity<TargetVersion>(e => { e.ToTable("target_versions", "planning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.LifeArea, x.EffectiveFrom }); });

        modelBuilder.Entity<TaskItem>(e =>
        {
            e.ToTable("tasks", "tasks");
            e.HasKey(x => x.Id);
            e.HasIndex(x => new { x.OwnerId, x.Status, x.DueDate });
            e.Property(x => x.Version).IsConcurrencyToken();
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

        modelBuilder.Entity<XpEntry>(e => { e.ToTable("xp_entries", "gamification"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.RewardKey }).IsUnique(); });
        modelBuilder.Entity<Skill>(e => { e.ToTable("skills", "learning"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<LearningSession>(e => { e.ToTable("learning_sessions", "learning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.SkillId }); });
        modelBuilder.Entity<FinanceAccount>(e => { e.ToTable("accounts", "finance"); e.HasKey(x => x.Id); e.HasIndex(x => x.OwnerId); });
        modelBuilder.Entity<FinanceTransaction>(e => { e.ToTable("transactions", "finance"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.LocalDate }); });
        modelBuilder.Entity<FinanceBudget>(e => { e.ToTable("budgets", "finance"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.Category, x.Year, x.Month }).IsUnique(); });

        modelBuilder.Entity<FocusSession>(e => { e.ToTable("focus_sessions", "focus"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.StartedAtUtc }); });
        modelBuilder.Entity<PracticeSession>(e => { e.ToTable("practice_sessions", "professional_development"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.OccurredAtUtc }); });
        modelBuilder.Entity<LearningTopic>(e => { e.ToTable("learning_topics", "learning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.SkillId }); });
        modelBuilder.Entity<LearningAssessment>(e => { e.ToTable("learning_assessments", "learning"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.SkillId }); });
        modelBuilder.Entity<ProjectDeliverable>(e => { e.ToTable("project_deliverables", "projects"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.ProjectId }); });
        modelBuilder.Entity<ProjectRelease>(e => { e.ToTable("project_releases", "projects"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.ProjectId }); });
        modelBuilder.Entity<ProjectRisk>(e => { e.ToTable("project_risks", "projects"); e.HasKey(x => x.Id); e.HasIndex(x => new { x.OwnerId, x.ProjectId }); });
    }
}
