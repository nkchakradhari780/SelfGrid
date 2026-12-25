using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225090335_Phase1And2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "analytics");

        migrationBuilder.EnsureSchema(
            name: "calendar");

        migrationBuilder.EnsureSchema(
            name: "goals");

        migrationBuilder.EnsureSchema(
            name: "habits");

        migrationBuilder.EnsureSchema(
            name: "planning");

        migrationBuilder.EnsureSchema(
            name: "shared");

        migrationBuilder.EnsureSchema(
            name: "projects");

        migrationBuilder.EnsureSchema(
            name: "identity");

        migrationBuilder.EnsureSchema(
            name: "tasks");

        migrationBuilder.EnsureSchema(
            name: "profiles");

        migrationBuilder.CreateTable(
            name: "activity_links",
            schema: "analytics",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ActivityId = table.Column<Guid>(type: "uuid", nullable: false),
                TargetType = table.Column<string>(type: "text", nullable: false),
                TargetId = table.Column<Guid>(type: "uuid", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_activity_links", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "activity_projections",
            schema: "analytics",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceModule = table.Column<string>(type: "text", nullable: false),
                SourceType = table.Column<string>(type: "text", nullable: false),
                SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                OccurrenceId = table.Column<string>(type: "text", nullable: false),
                SourceVersion = table.Column<int>(type: "integer", nullable: false),
                ActivityKind = table.Column<string>(type: "text", nullable: false),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                Title = table.Column<string>(type: "character varying(300)", maxLength: 300, nullable: false),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                TimezoneAtOccurrence = table.Column<string>(type: "text", nullable: false),
                DurationSeconds = table.Column<int>(type: "integer", nullable: true),
                Status = table.Column<string>(type: "text", nullable: false),
                Visibility = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_activity_projections", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "calendar_events",
            schema: "calendar",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                StartsAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EndsAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                IsAllDay = table.Column<bool>(type: "boolean", nullable: false),
                LinkedModule = table.Column<string>(type: "text", nullable: true),
                LinkedEntityId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_calendar_events", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "goal_milestones",
            schema: "goals",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                GoalId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                IsCompleted = table.Column<bool>(type: "boolean", nullable: false),
                CompletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_goal_milestones", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "goals",
            schema: "goals",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                Horizon = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                TargetDate = table.Column<DateOnly>(type: "date", nullable: true),
                ProgressPercent = table.Column<decimal>(type: "numeric", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_goals", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "habit_logs",
            schema: "habits",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                HabitId = table.Column<Guid>(type: "uuid", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                Value = table.Column<decimal>(type: "numeric", nullable: false),
                IsRestDay = table.Column<bool>(type: "boolean", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true),
                LoggedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_habit_logs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "habits",
            schema: "habits",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                RecurrenceType = table.Column<string>(type: "text", nullable: false),
                MetricKind = table.Column<string>(type: "text", nullable: false),
                TargetValue = table.Column<decimal>(type: "numeric", nullable: false),
                Unit = table.Column<string>(type: "text", nullable: false),
                IsPaused = table.Column<bool>(type: "boolean", nullable: false),
                CurrentStreak = table.Column<int>(type: "integer", nullable: false),
                LongestStreak = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_habits", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "missions",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_missions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "outbox_messages",
            schema: "shared",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                EventType = table.Column<string>(type: "character varying(160)", maxLength: 160, nullable: false),
                Payload = table.Column<string>(type: "text", nullable: false),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ProcessedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Error = table.Column<string>(type: "text", nullable: true),
                RetryCount = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_outbox_messages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "plan_versions",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                PlanId = table.Column<Guid>(type: "uuid", nullable: false),
                VersionNumber = table.Column<int>(type: "integer", nullable: false),
                Summary = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_plan_versions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "plans",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                MissionId = table.Column<Guid>(type: "uuid", nullable: true),
                Title = table.Column<string>(type: "text", nullable: false),
                Horizon = table.Column<string>(type: "text", nullable: false),
                StartDate = table.Column<DateOnly>(type: "date", nullable: false),
                EndDate = table.Column<DateOnly>(type: "date", nullable: false),
                ActiveVersionNumber = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_plans", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "project_ideas",
            schema: "projects",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true),
                PromotedProjectId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_project_ideas", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "project_milestones",
            schema: "projects",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                TargetDate = table.Column<DateOnly>(type: "date", nullable: true),
                IsAccepted = table.Column<bool>(type: "boolean", nullable: false),
                AcceptedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_project_milestones", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "project_work_sessions",
            schema: "projects",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                LinkedTaskId = table.Column<Guid>(type: "uuid", nullable: true),
                LinkedSkillId = table.Column<Guid>(type: "uuid", nullable: true),
                Summary = table.Column<string>(type: "text", nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_project_work_sessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "projects",
            schema: "projects",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: false),
                DailyTargetMinutes = table.Column<int>(type: "integer", nullable: false),
                WeeklyTargetMinutes = table.Column<int>(type: "integer", nullable: false),
                TargetDate = table.Column<DateOnly>(type: "date", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_projects", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "refresh_tokens",
            schema: "identity",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                SessionId = table.Column<Guid>(type: "uuid", nullable: false),
                FamilyId = table.Column<Guid>(type: "uuid", nullable: false),
                TokenHash = table.Column<string>(type: "character varying(128)", maxLength: 128, nullable: false),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                RevokedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ReplacedByTokenId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_refresh_tokens", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "schedule_blocks",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                PlanId = table.Column<Guid>(type: "uuid", nullable: false),
                PlanVersionNumber = table.Column<int>(type: "integer", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                StartTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                EndTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_schedule_blocks", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "target_versions",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                MetricKey = table.Column<string>(type: "text", nullable: false),
                TargetValue = table.Column<decimal>(type: "numeric", nullable: false),
                Unit = table.Column<string>(type: "text", nullable: false),
                EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_target_versions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "tasks",
            schema: "tasks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                GoalId = table.Column<Guid>(type: "uuid", nullable: true),
                ProjectId = table.Column<Guid>(type: "uuid", nullable: true),
                Title = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                Priority = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                EstimatedMinutes = table.Column<int>(type: "integer", nullable: true),
                CompletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_tasks", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "user_preferences",
            schema: "profiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "character varying(100)", maxLength: 100, nullable: false),
                ValueJson = table.Column<string>(type: "text", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_user_preferences", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "user_profiles",
            schema: "profiles",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                DisplayName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                TimezoneId = table.Column<string>(type: "character varying(64)", maxLength: 64, nullable: false),
                CurrencyCode = table.Column<string>(type: "character varying(3)", maxLength: 3, nullable: false),
                WorkStartTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                WorkEndTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                CommuteMinutes = table.Column<int>(type: "integer", nullable: false),
                SleepTargetMinutes = table.Column<int>(type: "integer", nullable: false),
                DailyStudyMinutes = table.Column<int>(type: "integer", nullable: false),
                LifeAreasJson = table.Column<string>(type: "text", nullable: false),
                OnboardingCompleted = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_user_profiles", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "user_sessions",
            schema: "identity",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                UserId = table.Column<Guid>(type: "uuid", nullable: false),
                DeviceName = table.Column<string>(type: "character varying(120)", maxLength: 120, nullable: false),
                IpAddress = table.Column<string>(type: "text", nullable: true),
                UserAgent = table.Column<string>(type: "text", nullable: true),
                IsRevoked = table.Column<bool>(type: "boolean", nullable: false),
                RevokedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_user_sessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "users",
            schema: "identity",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Email = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                NormalizedEmail = table.Column<string>(type: "character varying(320)", maxLength: 320, nullable: false),
                PasswordHash = table.Column<string>(type: "text", nullable: false),
                IsEmailVerified = table.Column<bool>(type: "boolean", nullable: false),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                EmailVerificationTokenHash = table.Column<string>(type: "text", nullable: true),
                PasswordResetTokenHash = table.Column<string>(type: "text", nullable: true),
                PasswordResetExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_users", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_activity_links_OwnerId_ActivityId",
            schema: "analytics",
            table: "activity_links",
            columns: new[] { "OwnerId", "ActivityId" });

        migrationBuilder.CreateIndex(
            name: "IX_activity_projections_OwnerId_LocalDate",
            schema: "analytics",
            table: "activity_projections",
            columns: new[] { "OwnerId", "LocalDate" });

        migrationBuilder.CreateIndex(
            name: "IX_activity_projections_OwnerId_SourceModule_SourceType_Source~",
            schema: "analytics",
            table: "activity_projections",
            columns: new[] { "OwnerId", "SourceModule", "SourceType", "SourceId", "OccurrenceId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_calendar_events_OwnerId_StartsAtUtc",
            schema: "calendar",
            table: "calendar_events",
            columns: new[] { "OwnerId", "StartsAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_goal_milestones_OwnerId_GoalId",
            schema: "goals",
            table: "goal_milestones",
            columns: new[] { "OwnerId", "GoalId" });

        migrationBuilder.CreateIndex(
            name: "IX_goals_OwnerId_Status",
            schema: "goals",
            table: "goals",
            columns: new[] { "OwnerId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_habit_logs_OwnerId_HabitId_LocalDate",
            schema: "habits",
            table: "habit_logs",
            columns: new[] { "OwnerId", "HabitId", "LocalDate" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_habits_OwnerId",
            schema: "habits",
            table: "habits",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_missions_OwnerId",
            schema: "planning",
            table: "missions",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_outbox_messages_ProcessedAtUtc_OccurredAtUtc",
            schema: "shared",
            table: "outbox_messages",
            columns: new[] { "ProcessedAtUtc", "OccurredAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_plan_versions_PlanId_VersionNumber",
            schema: "planning",
            table: "plan_versions",
            columns: new[] { "PlanId", "VersionNumber" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_plans_OwnerId",
            schema: "planning",
            table: "plans",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_project_ideas_OwnerId",
            schema: "projects",
            table: "project_ideas",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_project_milestones_ProjectId_TargetDate",
            schema: "projects",
            table: "project_milestones",
            columns: new[] { "ProjectId", "TargetDate" });

        migrationBuilder.CreateIndex(
            name: "IX_project_work_sessions_OwnerId_ProjectId_OccurredAtUtc",
            schema: "projects",
            table: "project_work_sessions",
            columns: new[] { "OwnerId", "ProjectId", "OccurredAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_projects_OwnerId_Status",
            schema: "projects",
            table: "projects",
            columns: new[] { "OwnerId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_refresh_tokens_FamilyId",
            schema: "identity",
            table: "refresh_tokens",
            column: "FamilyId");

        migrationBuilder.CreateIndex(
            name: "IX_refresh_tokens_TokenHash",
            schema: "identity",
            table: "refresh_tokens",
            column: "TokenHash",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_schedule_blocks_OwnerId_Date",
            schema: "planning",
            table: "schedule_blocks",
            columns: new[] { "OwnerId", "Date" });

        migrationBuilder.CreateIndex(
            name: "IX_target_versions_OwnerId_LifeArea_EffectiveFrom",
            schema: "planning",
            table: "target_versions",
            columns: new[] { "OwnerId", "LifeArea", "EffectiveFrom" });

        migrationBuilder.CreateIndex(
            name: "IX_tasks_OwnerId_Status_DueDate",
            schema: "tasks",
            table: "tasks",
            columns: new[] { "OwnerId", "Status", "DueDate" });

        migrationBuilder.CreateIndex(
            name: "IX_user_preferences_UserId_Key",
            schema: "profiles",
            table: "user_preferences",
            columns: new[] { "UserId", "Key" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_user_profiles_UserId",
            schema: "profiles",
            table: "user_profiles",
            column: "UserId",
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_user_sessions_UserId_IsRevoked",
            schema: "identity",
            table: "user_sessions",
            columns: new[] { "UserId", "IsRevoked" });

        migrationBuilder.CreateIndex(
            name: "IX_users_NormalizedEmail",
            schema: "identity",
            table: "users",
            column: "NormalizedEmail",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "activity_links",
            schema: "analytics");

        migrationBuilder.DropTable(
            name: "activity_projections",
            schema: "analytics");

        migrationBuilder.DropTable(
            name: "calendar_events",
            schema: "calendar");

        migrationBuilder.DropTable(
            name: "goal_milestones",
            schema: "goals");

        migrationBuilder.DropTable(
            name: "goals",
            schema: "goals");

        migrationBuilder.DropTable(
            name: "habit_logs",
            schema: "habits");

        migrationBuilder.DropTable(
            name: "habits",
            schema: "habits");

        migrationBuilder.DropTable(
            name: "missions",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "outbox_messages",
            schema: "shared");

        migrationBuilder.DropTable(
            name: "plan_versions",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "plans",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "project_ideas",
            schema: "projects");

        migrationBuilder.DropTable(
            name: "project_milestones",
            schema: "projects");

        migrationBuilder.DropTable(
            name: "project_work_sessions",
            schema: "projects");

        migrationBuilder.DropTable(
            name: "projects",
            schema: "projects");

        migrationBuilder.DropTable(
            name: "refresh_tokens",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "schedule_blocks",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "target_versions",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "tasks",
            schema: "tasks");

        migrationBuilder.DropTable(
            name: "user_preferences",
            schema: "profiles");

        migrationBuilder.DropTable(
            name: "user_profiles",
            schema: "profiles");

        migrationBuilder.DropTable(
            name: "user_sessions",
            schema: "identity");

        migrationBuilder.DropTable(
            name: "users",
            schema: "identity");
    }
}
