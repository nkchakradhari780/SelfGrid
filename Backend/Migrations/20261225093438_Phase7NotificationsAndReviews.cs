using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225093438_Phase7NotificationsAndReviews : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "reviews");

        migrationBuilder.EnsureSchema(
            name: "notifications");

        migrationBuilder.CreateTable(
            name: "improvement_actions",
            schema: "reviews",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ReviewId = table.Column<Guid>(type: "uuid", nullable: false),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                ProblemSummary = table.Column<string>(type: "text", nullable: false),
                BaselineMetric = table.Column<string>(type: "text", nullable: true),
                TargetMetric = table.Column<string>(type: "text", nullable: true),
                DueDate = table.Column<DateOnly>(type: "date", nullable: true),
                Status = table.Column<string>(type: "text", nullable: false),
                OutcomeNotes = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_improvement_actions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "notifications",
            schema: "notifications",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Body = table.Column<string>(type: "text", nullable: false),
                Channel = table.Column<string>(type: "text", nullable: false),
                DeduplicationKey = table.Column<string>(type: "text", nullable: false),
                IsRead = table.Column<bool>(type: "boolean", nullable: false),
                ReadAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notifications", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "period_reviews",
            schema: "reviews",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                PeriodType = table.Column<string>(type: "text", nullable: false),
                PeriodStart = table.Column<DateOnly>(type: "date", nullable: false),
                PeriodEnd = table.Column<DateOnly>(type: "date", nullable: false),
                TimezoneId = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                ReviewVersion = table.Column<int>(type: "integer", nullable: false),
                MetricsSnapshotJson = table.Column<string>(type: "text", nullable: false),
                UserReflection = table.Column<string>(type: "text", nullable: true),
                FinalizedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_period_reviews", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "preferences",
            schema: "notifications",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                QuietHoursStart = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                QuietHoursEnd = table.Column<TimeOnly>(type: "time without time zone", nullable: false),
                InAppEnabled = table.Column<bool>(type: "boolean", nullable: false),
                EmailEnabled = table.Column<bool>(type: "boolean", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_preferences", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_improvement_actions_OwnerId_ReviewId",
            schema: "reviews",
            table: "improvement_actions",
            columns: new[] { "OwnerId", "ReviewId" });

        migrationBuilder.CreateIndex(
            name: "IX_notifications_OwnerId_DeduplicationKey",
            schema: "notifications",
            table: "notifications",
            columns: new[] { "OwnerId", "DeduplicationKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_period_reviews_OwnerId_PeriodType_PeriodStart_ReviewVersion",
            schema: "reviews",
            table: "period_reviews",
            columns: new[] { "OwnerId", "PeriodType", "PeriodStart", "ReviewVersion" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_preferences_OwnerId",
            schema: "notifications",
            table: "preferences",
            column: "OwnerId",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "improvement_actions",
            schema: "reviews");

        migrationBuilder.DropTable(
            name: "notifications",
            schema: "notifications");

        migrationBuilder.DropTable(
            name: "period_reviews",
            schema: "reviews");

        migrationBuilder.DropTable(
            name: "preferences",
            schema: "notifications");
    }
}
