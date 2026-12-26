using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261226084616_SchedulingPhase1 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropIndex(
            name: "IX_schedule_blocks_OwnerId_Date",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropIndex(
            name: "IX_plans_OwnerId",
            schema: "planning",
            table: "plans");

        migrationBuilder.AddColumn<string>(
            name: "BlockKind",
            schema: "planning",
            table: "schedule_blocks",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<Guid>(
            name: "CategoryId",
            schema: "planning",
            table: "schedule_blocks",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "GoalId",
            schema: "planning",
            table: "schedule_blocks",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "HabitId",
            schema: "planning",
            table: "schedule_blocks",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<bool>(
            name: "IsDraft",
            schema: "planning",
            table: "schedule_blocks",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<Guid>(
            name: "LogicalBlockId",
            schema: "planning",
            table: "schedule_blocks",
            type: "uuid",
            nullable: false,
            defaultValue: new Guid("00000000-0000-0000-0000-000000000000"));

        migrationBuilder.AddColumn<string>(
            name: "OccurrenceKey",
            schema: "planning",
            table: "schedule_blocks",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "OriginTemplateRuleId",
            schema: "planning",
            table: "schedule_blocks",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "PlannedDurationMinutes",
            schema: "planning",
            table: "schedule_blocks",
            type: "integer",
            nullable: false,
            defaultValue: 0);

        migrationBuilder.AddColumn<Guid>(
            name: "ProjectId",
            schema: "planning",
            table: "schedule_blocks",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "RescheduledFromBlockId",
            schema: "planning",
            table: "schedule_blocks",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SkillId",
            schema: "planning",
            table: "schedule_blocks",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Status",
            schema: "planning",
            table: "schedule_blocks",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<string>(
            name: "StatusReason",
            schema: "planning",
            table: "schedule_blocks",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "TaskId",
            schema: "planning",
            table: "schedule_blocks",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "TimezoneId",
            schema: "planning",
            table: "schedule_blocks",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<Guid>(
            name: "PredecessorPlanId",
            schema: "planning",
            table: "plans",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<DateTimeOffset>(
            name: "PublishedAtUtc",
            schema: "planning",
            table: "plans",
            type: "timestamp with time zone",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Status",
            schema: "planning",
            table: "plans",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.CreateTable(
            name: "block_actual_links",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ScheduleBlockId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceType = table.Column<string>(type: "text", nullable: false),
                SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                AllocatedMinutes = table.Column<int>(type: "integer", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_block_actual_links", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "daily_priority_links",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                TaskId = table.Column<Guid>(type: "uuid", nullable: true),
                GoalId = table.Column<Guid>(type: "uuid", nullable: true),
                Title = table.Column<string>(type: "text", nullable: false),
                Rank = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_daily_priority_links", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "schedule_overrides",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                TemplateRuleId = table.Column<Guid>(type: "uuid", nullable: false),
                OccurrenceDate = table.Column<DateOnly>(type: "date", nullable: false),
                OverrideType = table.Column<string>(type: "text", nullable: false),
                StartTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                EndTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                Title = table.Column<string>(type: "text", nullable: true),
                Reason = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_schedule_overrides", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "schedule_templates",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                Status = table.Column<string>(type: "text", nullable: false),
                IsDefault = table.Column<bool>(type: "boolean", nullable: false),
                EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_schedule_templates", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "template_rules",
            schema: "planning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                TemplateId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                BlockKind = table.Column<string>(type: "text", nullable: false),
                WeekdaysCsv = table.Column<string>(type: "text", nullable: false),
                StartTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                EndTime = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                TimezoneId = table.Column<string>(type: "text", nullable: false),
                CategoryId = table.Column<Guid>(type: "uuid", nullable: true),
                TaskId = table.Column<Guid>(type: "uuid", nullable: true),
                HabitId = table.Column<Guid>(type: "uuid", nullable: true),
                ProjectId = table.Column<Guid>(type: "uuid", nullable: true),
                SkillId = table.Column<Guid>(type: "uuid", nullable: true),
                EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                IsActive = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_template_rules", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_schedule_blocks_OwnerId_Date_IsDraft",
            schema: "planning",
            table: "schedule_blocks",
            columns: new[] { "OwnerId", "Date", "IsDraft" });

        migrationBuilder.CreateIndex(
            name: "IX_schedule_blocks_OwnerId_LogicalBlockId",
            schema: "planning",
            table: "schedule_blocks",
            columns: new[] { "OwnerId", "LogicalBlockId" });

        migrationBuilder.CreateIndex(
            name: "IX_plans_OwnerId_Status_StartDate",
            schema: "planning",
            table: "plans",
            columns: new[] { "OwnerId", "Status", "StartDate" });

        migrationBuilder.CreateIndex(
            name: "IX_block_actual_links_OwnerId_ScheduleBlockId_SourceType_Sourc~",
            schema: "planning",
            table: "block_actual_links",
            columns: new[] { "OwnerId", "ScheduleBlockId", "SourceType", "SourceId" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_daily_priority_links_OwnerId_Date_Rank",
            schema: "planning",
            table: "daily_priority_links",
            columns: new[] { "OwnerId", "Date", "Rank" });

        migrationBuilder.CreateIndex(
            name: "IX_schedule_overrides_OwnerId_TemplateRuleId_OccurrenceDate",
            schema: "planning",
            table: "schedule_overrides",
            columns: new[] { "OwnerId", "TemplateRuleId", "OccurrenceDate" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_schedule_templates_OwnerId_Status",
            schema: "planning",
            table: "schedule_templates",
            columns: new[] { "OwnerId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_template_rules_OwnerId_TemplateId",
            schema: "planning",
            table: "template_rules",
            columns: new[] { "OwnerId", "TemplateId" });

        migrationBuilder.Sql("""
            UPDATE planning.plans
            SET "Status" = 'published',
                "PublishedAtUtc" = COALESCE("PublishedAtUtc", "CreatedAtUtc")
            WHERE "Status" = '';

            UPDATE planning.schedule_blocks
            SET "Status" = 'Scheduled',
                "BlockKind" = CASE WHEN "BlockKind" = '' THEN 'Flexible' ELSE "BlockKind" END,
                "TimezoneId" = CASE WHEN "TimezoneId" = '' THEN 'UTC' ELSE "TimezoneId" END,
                "LogicalBlockId" = CASE WHEN "LogicalBlockId" = '00000000-0000-0000-0000-000000000000' THEN "Id" ELSE "LogicalBlockId" END,
                "PlannedDurationMinutes" = CASE
                    WHEN "PlannedDurationMinutes" = 0 AND "EndTime" > "StartTime"
                        THEN CAST(EXTRACT(EPOCH FROM ("EndTime" - "StartTime")) / 60 AS integer)
                    ELSE "PlannedDurationMinutes"
                END
            WHERE "Status" = '';
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "block_actual_links",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "daily_priority_links",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "schedule_overrides",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "schedule_templates",
            schema: "planning");

        migrationBuilder.DropTable(
            name: "template_rules",
            schema: "planning");

        migrationBuilder.DropIndex(
            name: "IX_schedule_blocks_OwnerId_Date_IsDraft",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropIndex(
            name: "IX_schedule_blocks_OwnerId_LogicalBlockId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropIndex(
            name: "IX_plans_OwnerId_Status_StartDate",
            schema: "planning",
            table: "plans");

        migrationBuilder.DropColumn(
            name: "BlockKind",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "CategoryId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "GoalId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "HabitId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "IsDraft",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "LogicalBlockId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "OccurrenceKey",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "OriginTemplateRuleId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "PlannedDurationMinutes",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "ProjectId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "RescheduledFromBlockId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "SkillId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "Status",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "StatusReason",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "TaskId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "TimezoneId",
            schema: "planning",
            table: "schedule_blocks");

        migrationBuilder.DropColumn(
            name: "PredecessorPlanId",
            schema: "planning",
            table: "plans");

        migrationBuilder.DropColumn(
            name: "PublishedAtUtc",
            schema: "planning",
            table: "plans");

        migrationBuilder.DropColumn(
            name: "Status",
            schema: "planning",
            table: "plans");

        migrationBuilder.CreateIndex(
            name: "IX_schedule_blocks_OwnerId_Date",
            schema: "planning",
            table: "schedule_blocks",
            columns: new[] { "OwnerId", "Date" });

        migrationBuilder.CreateIndex(
            name: "IX_plans_OwnerId",
            schema: "planning",
            table: "plans",
            column: "OwnerId");
    }
}
