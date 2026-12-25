using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225093301_Phase6LifeModules : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "knowledge");

        migrationBuilder.EnsureSchema(
            name: "journal");

        migrationBuilder.EnsureSchema(
            name: "health");

        migrationBuilder.CreateTable(
            name: "books",
            schema: "knowledge",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Author = table.Column<string>(type: "text", nullable: true),
                TotalPages = table.Column<int>(type: "integer", nullable: false),
                PagesRead = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_books", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "entries",
            schema: "journal",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                PeriodType = table.Column<string>(type: "text", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                Content = table.Column<string>(type: "text", nullable: false),
                MoodScore = table.Column<int>(type: "integer", nullable: true),
                EnergyScore = table.Column<int>(type: "integer", nullable: true),
                IsPrivate = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_entries", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "meal_logs",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                MealType = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: false),
                Calories = table.Column<int>(type: "integer", nullable: true),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_meal_logs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "notes",
            schema: "knowledge",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Content = table.Column<string>(type: "text", nullable: false),
                TagsCsv = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_notes", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "reading_sessions",
            schema: "knowledge",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                BookId = table.Column<Guid>(type: "uuid", nullable: false),
                PagesRead = table.Column<int>(type: "integer", nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_reading_sessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "sleep_logs",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                SleepStartUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                SleepEndUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                QualityRating = table.Column<int>(type: "integer", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_sleep_logs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "water_logs",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Milliliters = table.Column<int>(type: "integer", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_water_logs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "workout_logs",
            schema: "health",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                WorkoutType = table.Column<string>(type: "text", nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_workout_logs", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_books_OwnerId",
            schema: "knowledge",
            table: "books",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_entries_OwnerId_LocalDate",
            schema: "journal",
            table: "entries",
            columns: new[] { "OwnerId", "LocalDate" });

        migrationBuilder.CreateIndex(
            name: "IX_meal_logs_OwnerId_OccurredAtUtc",
            schema: "health",
            table: "meal_logs",
            columns: new[] { "OwnerId", "OccurredAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_notes_OwnerId",
            schema: "knowledge",
            table: "notes",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_reading_sessions_OwnerId_BookId",
            schema: "knowledge",
            table: "reading_sessions",
            columns: new[] { "OwnerId", "BookId" });

        migrationBuilder.CreateIndex(
            name: "IX_sleep_logs_OwnerId_SleepEndUtc",
            schema: "health",
            table: "sleep_logs",
            columns: new[] { "OwnerId", "SleepEndUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_water_logs_OwnerId_LocalDate",
            schema: "health",
            table: "water_logs",
            columns: new[] { "OwnerId", "LocalDate" });

        migrationBuilder.CreateIndex(
            name: "IX_workout_logs_OwnerId_OccurredAtUtc",
            schema: "health",
            table: "workout_logs",
            columns: new[] { "OwnerId", "OccurredAtUtc" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "books",
            schema: "knowledge");

        migrationBuilder.DropTable(
            name: "entries",
            schema: "journal");

        migrationBuilder.DropTable(
            name: "meal_logs",
            schema: "health");

        migrationBuilder.DropTable(
            name: "notes",
            schema: "knowledge");

        migrationBuilder.DropTable(
            name: "reading_sessions",
            schema: "knowledge");

        migrationBuilder.DropTable(
            name: "sleep_logs",
            schema: "health");

        migrationBuilder.DropTable(
            name: "water_logs",
            schema: "health");

        migrationBuilder.DropTable(
            name: "workout_logs",
            schema: "health");
    }
}
