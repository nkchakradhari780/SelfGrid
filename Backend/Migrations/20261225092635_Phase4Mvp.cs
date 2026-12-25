using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225092635_Phase4Mvp : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "finance");

        migrationBuilder.EnsureSchema(
            name: "learning");

        migrationBuilder.EnsureSchema(
            name: "gamification");

        migrationBuilder.CreateTable(
            name: "accounts",
            schema: "finance",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                AccountType = table.Column<string>(type: "text", nullable: false),
                CurrencyCode = table.Column<string>(type: "text", nullable: false),
                Balance = table.Column<decimal>(type: "numeric", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_accounts", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "budgets",
            schema: "finance",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Category = table.Column<string>(type: "text", nullable: false),
                Year = table.Column<int>(type: "integer", nullable: false),
                Month = table.Column<int>(type: "integer", nullable: false),
                LimitAmount = table.Column<decimal>(type: "numeric", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_budgets", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "learning_sessions",
            schema: "learning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                SkillId = table.Column<Guid>(type: "uuid", nullable: false),
                Topic = table.Column<string>(type: "text", nullable: false),
                DurationMinutes = table.Column<int>(type: "integer", nullable: false),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_learning_sessions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "skills",
            schema: "learning",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Name = table.Column<string>(type: "text", nullable: false),
                Category = table.Column<string>(type: "text", nullable: false),
                TargetHours = table.Column<int>(type: "integer", nullable: false),
                TotalMinutesLogged = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_skills", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "transactions",
            schema: "finance",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                AccountId = table.Column<Guid>(type: "uuid", nullable: false),
                Kind = table.Column<string>(type: "text", nullable: false),
                Category = table.Column<string>(type: "text", nullable: false),
                Amount = table.Column<decimal>(type: "numeric", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true),
                TransferGroupId = table.Column<Guid>(type: "uuid", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_transactions", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "xp_entries",
            schema: "gamification",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                SourceModule = table.Column<string>(type: "text", nullable: false),
                SourceId = table.Column<Guid>(type: "uuid", nullable: false),
                RewardKey = table.Column<string>(type: "text", nullable: false),
                Amount = table.Column<int>(type: "integer", nullable: false),
                Reason = table.Column<string>(type: "text", nullable: false),
                IsReversal = table.Column<bool>(type: "boolean", nullable: false),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_xp_entries", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_accounts_OwnerId",
            schema: "finance",
            table: "accounts",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_budgets_OwnerId_Category_Year_Month",
            schema: "finance",
            table: "budgets",
            columns: new[] { "OwnerId", "Category", "Year", "Month" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_learning_sessions_OwnerId_SkillId",
            schema: "learning",
            table: "learning_sessions",
            columns: new[] { "OwnerId", "SkillId" });

        migrationBuilder.CreateIndex(
            name: "IX_skills_OwnerId",
            schema: "learning",
            table: "skills",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_transactions_OwnerId_LocalDate",
            schema: "finance",
            table: "transactions",
            columns: new[] { "OwnerId", "LocalDate" });

        migrationBuilder.CreateIndex(
            name: "IX_xp_entries_OwnerId_RewardKey",
            schema: "gamification",
            table: "xp_entries",
            columns: new[] { "OwnerId", "RewardKey" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "accounts",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "budgets",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "learning_sessions",
            schema: "learning");

        migrationBuilder.DropTable(
            name: "skills",
            schema: "learning");

        migrationBuilder.DropTable(
            name: "transactions",
            schema: "finance");

        migrationBuilder.DropTable(
            name: "xp_entries",
            schema: "gamification");
    }
}
