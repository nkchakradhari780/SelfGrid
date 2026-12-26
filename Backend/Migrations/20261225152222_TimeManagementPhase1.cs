using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225152222_TimeManagementPhase1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsLongSessionConfirmed",
            schema: "focus",
            table: "focus_sessions",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "Notes",
            schema: "focus",
            table: "focus_sessions",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "PrimaryCategoryId",
            schema: "focus",
            table: "focus_sessions",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "ScheduleBlockId",
            schema: "focus",
            table: "focus_sessions",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "TargetDurationMinutes",
            schema: "focus",
            table: "focus_sessions",
            type: "integer",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "distraction_logs",
            schema: "focus",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                FocusSessionId = table.Column<Guid>(type: "uuid", nullable: true),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                Trigger = table.Column<string>(type: "text", nullable: false),
                Category = table.Column<string>(type: "text", nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: true),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_distraction_logs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "focus_segments",
            schema: "focus",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                FocusSessionId = table.Column<Guid>(type: "uuid", nullable: false),
                SegmentType = table.Column<string>(type: "text", nullable: false),
                StartUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                EndUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_focus_segments", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "screen_time_logs",
            schema: "focus",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                AppOrCategory = table.Column<string>(type: "text", nullable: false),
                Minutes = table.Column<int>(type: "integer", nullable: false),
                IsIntentional = table.Column<bool>(type: "boolean", nullable: false),
                Source = table.Column<string>(type: "text", nullable: false),
                StartUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                EndUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                Notes = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_screen_time_logs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "time_budget_versions",
            schema: "focus",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                CategoryId = table.Column<Guid>(type: "uuid", nullable: false),
                PeriodType = table.Column<string>(type: "text", nullable: false),
                Kind = table.Column<string>(type: "text", nullable: false),
                Minutes = table.Column<int>(type: "integer", nullable: false),
                EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                CountsDurationOnly = table.Column<bool>(type: "boolean", nullable: false),
                IsArchived = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_time_budget_versions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "time_categories",
            schema: "focus",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ParentId = table.Column<Guid>(type: "uuid", nullable: true),
                Slug = table.Column<string>(type: "text", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                DisplayColor = table.Column<string>(type: "text", nullable: false),
                IsSystem = table.Column<bool>(type: "boolean", nullable: false),
                IsArchived = table.Column<bool>(type: "boolean", nullable: false),
                IsPrivate = table.Column<bool>(type: "boolean", nullable: false),
                SortOrder = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_time_categories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "time_logs",
            schema: "focus",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                PrecisionMode = table.Column<string>(type: "text", nullable: false),
                StartUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                EndUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                TimezoneAtOccurrence = table.Column<string>(type: "text", nullable: false),
                DurationSeconds = table.Column<int>(type: "integer", nullable: false),
                PrimaryCategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                Source = table.Column<string>(type: "text", nullable: false),
                SourceActivityId = table.Column<Guid>(type: "uuid", nullable: true),
                TaskId = table.Column<Guid>(type: "uuid", nullable: true),
                ProjectId = table.Column<Guid>(type: "uuid", nullable: true),
                SkillId = table.Column<Guid>(type: "uuid", nullable: true),
                ScheduleBlockId = table.Column<Guid>(type: "uuid", nullable: true),
                ClientId = table.Column<string>(type: "text", nullable: true),
                Notes = table.Column<string>(type: "text", nullable: true),
                IsOverlapResolved = table.Column<bool>(type: "boolean", nullable: false),
                IsDeleted = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_time_logs", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_distraction_logs_OwnerId_LocalDate",
            schema: "focus",
            table: "distraction_logs",
            columns: new[] { "OwnerId", "LocalDate" });

        migrationBuilder.CreateIndex(
            name: "IX_focus_segments_OwnerId_FocusSessionId_StartUtc",
            schema: "focus",
            table: "focus_segments",
            columns: new[] { "OwnerId", "FocusSessionId", "StartUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_screen_time_logs_OwnerId_LocalDate",
            schema: "focus",
            table: "screen_time_logs",
            columns: new[] { "OwnerId", "LocalDate" });

        migrationBuilder.CreateIndex(
            name: "IX_time_budget_versions_OwnerId_PeriodType_EffectiveFrom",
            schema: "focus",
            table: "time_budget_versions",
            columns: new[] { "OwnerId", "PeriodType", "EffectiveFrom" });

        migrationBuilder.CreateIndex(
            name: "IX_time_categories_OwnerId_Slug",
            schema: "focus",
            table: "time_categories",
            columns: new[] { "OwnerId", "Slug" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_time_logs_OwnerId_ClientId",
            schema: "focus",
            table: "time_logs",
            columns: new[] { "OwnerId", "ClientId" },
            unique: true,
            filter: "\"ClientId\" IS NOT NULL");

        migrationBuilder.CreateIndex(
            name: "IX_time_logs_OwnerId_LocalDate",
            schema: "focus",
            table: "time_logs",
            columns: new[] { "OwnerId", "LocalDate" });

        migrationBuilder.CreateIndex(
            name: "IX_time_logs_OwnerId_StartUtc_EndUtc",
            schema: "focus",
            table: "time_logs",
            columns: new[] { "OwnerId", "StartUtc", "EndUtc" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "distraction_logs",
            schema: "focus");

        migrationBuilder.DropTable(
            name: "focus_segments",
            schema: "focus");

        migrationBuilder.DropTable(
            name: "screen_time_logs",
            schema: "focus");

        migrationBuilder.DropTable(
            name: "time_budget_versions",
            schema: "focus");

        migrationBuilder.DropTable(
            name: "time_categories",
            schema: "focus");

        migrationBuilder.DropTable(
            name: "time_logs",
            schema: "focus");

        migrationBuilder.DropColumn(
            name: "IsLongSessionConfirmed",
            schema: "focus",
            table: "focus_sessions");

        migrationBuilder.DropColumn(
            name: "Notes",
            schema: "focus",
            table: "focus_sessions");

        migrationBuilder.DropColumn(
            name: "PrimaryCategoryId",
            schema: "focus",
            table: "focus_sessions");

        migrationBuilder.DropColumn(
            name: "ScheduleBlockId",
            schema: "focus",
            table: "focus_sessions");

        migrationBuilder.DropColumn(
            name: "TargetDurationMinutes",
            schema: "focus",
            table: "focus_sessions");
    }
}
