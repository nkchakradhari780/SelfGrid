using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225092926_Phase5Extensions : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "focus");

        migrationBuilder.EnsureSchema(
            name: "professional_development");

        migrationBuilder.CreateTable(
            name: "focus_sessions",
            schema: "focus",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Mode = table.Column<string>(type: "text", nullable: false),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                StartedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                LastResumedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CompletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                AccumulatedActiveSeconds = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_focus_sessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "learning_assessments",
            schema: "learning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                SkillId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                ScorePercent = table.Column<decimal>(type: "numeric", nullable: false),
                AssessedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_learning_assessments", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "learning_topics",
            schema: "learning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                SkillId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                OrderIndex = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_learning_topics", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "practice_sessions",
            schema: "professional_development",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                PracticeType = table.Column<string>(type: "text", nullable: false),
                Topic = table.Column<string>(type: "text", nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                SelfRating = table.Column<int>(type: "integer", nullable: true),
                Notes = table.Column<string>(type: "text", nullable: true),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_practice_sessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "project_deliverables",
            schema: "projects",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_project_deliverables", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "project_releases",
            schema: "projects",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                VersionTag = table.Column<string>(type: "text", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true),
                ReleasedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_project_releases", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "project_risks",
            schema: "projects",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ProjectId = table.Column<Guid>(type: "uuid", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Severity = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_project_risks", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_focus_sessions_OwnerId_StartedAtUtc",
            schema: "focus",
            table: "focus_sessions",
            columns: new[] { "OwnerId", "StartedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_learning_assessments_OwnerId_SkillId",
            schema: "learning",
            table: "learning_assessments",
            columns: new[] { "OwnerId", "SkillId" });

        migrationBuilder.CreateIndex(
            name: "IX_learning_topics_OwnerId_SkillId",
            schema: "learning",
            table: "learning_topics",
            columns: new[] { "OwnerId", "SkillId" });

        migrationBuilder.CreateIndex(
            name: "IX_practice_sessions_OwnerId_OccurredAtUtc",
            schema: "professional_development",
            table: "practice_sessions",
            columns: new[] { "OwnerId", "OccurredAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_project_deliverables_OwnerId_ProjectId",
            schema: "projects",
            table: "project_deliverables",
            columns: new[] { "OwnerId", "ProjectId" });

        migrationBuilder.CreateIndex(
            name: "IX_project_releases_OwnerId_ProjectId",
            schema: "projects",
            table: "project_releases",
            columns: new[] { "OwnerId", "ProjectId" });

        migrationBuilder.CreateIndex(
            name: "IX_project_risks_OwnerId_ProjectId",
            schema: "projects",
            table: "project_risks",
            columns: new[] { "OwnerId", "ProjectId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "focus_sessions",
            schema: "focus");

        migrationBuilder.DropTable(
            name: "learning_assessments",
            schema: "learning");

        migrationBuilder.DropTable(
            name: "learning_topics",
            schema: "learning");

        migrationBuilder.DropTable(
            name: "practice_sessions",
            schema: "professional_development");

        migrationBuilder.DropTable(
            name: "project_deliverables",
            schema: "projects");

        migrationBuilder.DropTable(
            name: "project_releases",
            schema: "projects");

        migrationBuilder.DropTable(
            name: "project_risks",
            schema: "projects");
    }
}
