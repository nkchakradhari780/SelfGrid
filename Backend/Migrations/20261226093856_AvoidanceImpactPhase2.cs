using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261226093856_AvoidanceImpactPhase2 : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "discipline");

        migrationBuilder.AddColumn<Guid>(
            name: "AssessmentId",
            schema: "gamification",
            table: "xp_entries",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<DateOnly>(
            name: "AttributedLocalDate",
            schema: "gamification",
            table: "xp_entries",
            type: "date",
            nullable: false,
            defaultValue: new DateOnly(1, 1, 1));

        migrationBuilder.AddColumn<int>(
            name: "CalculationRevision",
            schema: "gamification",
            table: "xp_entries",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "ChargeGroupKey",
            schema: "gamification",
            table: "xp_entries",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "CorrectionRefEntryId",
            schema: "gamification",
            table: "xp_entries",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "EntryType",
            schema: "gamification",
            table: "xp_entries",
            type: "text",
            nullable: false,
            defaultValue: "");

        migrationBuilder.AddColumn<int>(
            name: "PolicyVersion",
            schema: "gamification",
            table: "xp_entries",
            type: "integer",
            nullable: true);

        migrationBuilder.AddColumn<int>(
            name: "RuleVersion",
            schema: "gamification",
            table: "xp_entries",
            type: "integer",
            nullable: true);

        migrationBuilder.CreateTable(
            name: "avoidance_occurrences",
            schema: "discipline",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                RuleId = table.Column<Guid>(type: "uuid", nullable: false),
                RuleVersion = table.Column<int>(type: "integer", nullable: false),
                OccurrenceKey = table.Column<string>(type: "text", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                ObservedMinutes = table.Column<int>(type: "integer", nullable: true),
                ObservedCount = table.Column<int>(type: "integer", nullable: true),
                SourceRefsJson = table.Column<string>(type: "text", nullable: true),
                Notes = table.Column<string>(type: "text", nullable: true),
                CheckedInAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_avoidance_occurrences", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "avoidance_rules",
            schema: "discipline",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                Purpose = table.Column<string>(type: "text", nullable: true),
                LifeArea = table.Column<string>(type: "text", nullable: false),
                RuleType = table.Column<string>(type: "text", nullable: false),
                TargetMinutes = table.Column<int>(type: "integer", nullable: true),
                TargetCount = table.Column<int>(type: "integer", nullable: true),
                WindowStartTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                WindowEndTime = table.Column<TimeOnly>(type: "time without time zone", nullable: true),
                WeekdaysCsv = table.Column<string>(type: "text", nullable: false),
                TimezoneId = table.Column<string>(type: "text", nullable: false),
                EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                EvidenceSourcesCsv = table.Column<string>(type: "text", nullable: false),
                ConfirmationRequired = table.Column<bool>(type: "boolean", nullable: false),
                ReplacementAction = table.Column<string>(type: "text", nullable: true),
                PenaltyEnabled = table.Column<bool>(type: "boolean", nullable: false),
                PenaltyMode = table.Column<string>(type: "text", nullable: false),
                RuleVersion = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                ClientId = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_avoidance_rules", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "breach_assessments",
            schema: "discipline",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ChargeGroupKey = table.Column<string>(type: "text", nullable: false),
                PrimaryIncidentId = table.Column<Guid>(type: "uuid", nullable: true),
                PrimaryOccurrenceId = table.Column<Guid>(type: "uuid", nullable: true),
                RuleId = table.Column<Guid>(type: "uuid", nullable: false),
                RuleVersion = table.Column<int>(type: "integer", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                EvidenceHash = table.Column<string>(type: "text", nullable: false),
                RawCandidateXp = table.Column<int>(type: "integer", nullable: false),
                AppliedXp = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                PenaltyStatus = table.Column<string>(type: "text", nullable: false),
                PolicyVersion = table.Column<int>(type: "integer", nullable: false),
                CalculationRevision = table.Column<int>(type: "integer", nullable: false),
                ConfirmedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                DismissReason = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_breach_assessments", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "daily_impact_reconciliations",
            schema: "gamification",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                PolicyVersion = table.Column<int>(type: "integer", nullable: false),
                GrossEarnedXp = table.Column<int>(type: "integer", nullable: false),
                RawEligibleXp = table.Column<int>(type: "integer", nullable: false),
                CapXp = table.Column<int>(type: "integer", nullable: false),
                AppliedDeductionXp = table.Column<int>(type: "integer", nullable: false),
                NetXp = table.Column<int>(type: "integer", nullable: false),
                CalculationRevision = table.Column<int>(type: "integer", nullable: false),
                AllocationTraceJson = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_daily_impact_reconciliations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "disruption_incidents",
            schema: "discipline",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                LocalDate = table.Column<DateOnly>(type: "date", nullable: false),
                TimezoneAtOccurrence = table.Column<string>(type: "text", nullable: false),
                PrecisionMode = table.Column<string>(type: "text", nullable: false),
                StartUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                EndUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                DurationMinutes = table.Column<int>(type: "integer", nullable: true),
                Title = table.Column<string>(type: "text", nullable: false),
                Category = table.Column<string>(type: "text", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                TriggerNotes = table.Column<string>(type: "text", nullable: true),
                Classification = table.Column<string>(type: "text", nullable: false),
                ReviewStatus = table.Column<string>(type: "text", nullable: false),
                RuleId = table.Column<Guid>(type: "uuid", nullable: true),
                SourceType = table.Column<string>(type: "text", nullable: true),
                SourceId = table.Column<Guid>(type: "uuid", nullable: true),
                EvidenceType = table.Column<string>(type: "text", nullable: false),
                ClientId = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_disruption_incidents", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "impact_links",
            schema: "discipline",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                IncidentId = table.Column<Guid>(type: "uuid", nullable: false),
                TargetType = table.Column<string>(type: "text", nullable: false),
                TargetId = table.Column<Guid>(type: "uuid", nullable: false),
                AffectedDate = table.Column<DateOnly>(type: "date", nullable: false),
                Outcome = table.Column<string>(type: "text", nullable: false),
                VerifiedStartUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                VerifiedEndUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ConfirmedMinutes = table.Column<int>(type: "integer", nullable: true),
                EstimatedMinutes = table.Column<int>(type: "integer", nullable: true),
                EvidenceType = table.Column<string>(type: "text", nullable: false),
                Notes = table.Column<string>(type: "text", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_impact_links", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "xp_impact_policy_versions",
            schema: "gamification",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                PolicyVersion = table.Column<int>(type: "integer", nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                MaxDailyDeductionXp = table.Column<int>(type: "integer", nullable: false),
                MaxDailyFractionPercent = table.Column<int>(type: "integer", nullable: false),
                MaxGroupDeductionXp = table.Column<int>(type: "integer", nullable: false),
                EffectiveFrom = table.Column<DateOnly>(type: "date", nullable: false),
                EffectiveTo = table.Column<DateOnly>(type: "date", nullable: true),
                ConsentedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_xp_impact_policy_versions", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_xp_entries_OwnerId_AttributedLocalDate_EntryType",
            schema: "gamification",
            table: "xp_entries",
            columns: new[] { "OwnerId", "AttributedLocalDate", "EntryType" });

        migrationBuilder.CreateIndex(
            name: "IX_avoidance_occurrences_OwnerId_LocalDate",
            schema: "discipline",
            table: "avoidance_occurrences",
            columns: new[] { "OwnerId", "LocalDate" });

        migrationBuilder.CreateIndex(
            name: "IX_avoidance_occurrences_OwnerId_OccurrenceKey",
            schema: "discipline",
            table: "avoidance_occurrences",
            columns: new[] { "OwnerId", "OccurrenceKey" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_avoidance_rules_OwnerId_Status",
            schema: "discipline",
            table: "avoidance_rules",
            columns: new[] { "OwnerId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_breach_assessments_OwnerId_LocalDate_ChargeGroupKey",
            schema: "discipline",
            table: "breach_assessments",
            columns: new[] { "OwnerId", "LocalDate", "ChargeGroupKey" });

        migrationBuilder.CreateIndex(
            name: "IX_daily_impact_reconciliations_OwnerId_LocalDate",
            schema: "gamification",
            table: "daily_impact_reconciliations",
            columns: new[] { "OwnerId", "LocalDate" },
            unique: true);

        migrationBuilder.CreateIndex(
            name: "IX_disruption_incidents_OwnerId_LocalDate_Classification",
            schema: "discipline",
            table: "disruption_incidents",
            columns: new[] { "OwnerId", "LocalDate", "Classification" });

        migrationBuilder.CreateIndex(
            name: "IX_impact_links_OwnerId_IncidentId",
            schema: "discipline",
            table: "impact_links",
            columns: new[] { "OwnerId", "IncidentId" });

        migrationBuilder.CreateIndex(
            name: "IX_impact_links_OwnerId_TargetType_TargetId",
            schema: "discipline",
            table: "impact_links",
            columns: new[] { "OwnerId", "TargetType", "TargetId" });

        migrationBuilder.CreateIndex(
            name: "IX_xp_impact_policy_versions_OwnerId_EffectiveFrom",
            schema: "gamification",
            table: "xp_impact_policy_versions",
            columns: new[] { "OwnerId", "EffectiveFrom" });

        migrationBuilder.CreateIndex(
            name: "IX_xp_impact_policy_versions_OwnerId_PolicyVersion",
            schema: "gamification",
            table: "xp_impact_policy_versions",
            columns: new[] { "OwnerId", "PolicyVersion" },
            unique: true);

        migrationBuilder.Sql("""
            UPDATE gamification.xp_entries
            SET "EntryType" = CASE WHEN "IsReversal" THEN 'EarnedReversal' ELSE 'Earned' END,
                "AttributedLocalDate" = CASE
                    WHEN "AttributedLocalDate" = DATE '0001-01-01' THEN ("OccurredAtUtc" AT TIME ZONE 'UTC')::date
                    ELSE "AttributedLocalDate"
                END
            WHERE "EntryType" = '';
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "avoidance_occurrences",
            schema: "discipline");

        migrationBuilder.DropTable(
            name: "avoidance_rules",
            schema: "discipline");

        migrationBuilder.DropTable(
            name: "breach_assessments",
            schema: "discipline");

        migrationBuilder.DropTable(
            name: "daily_impact_reconciliations",
            schema: "gamification");

        migrationBuilder.DropTable(
            name: "disruption_incidents",
            schema: "discipline");

        migrationBuilder.DropTable(
            name: "impact_links",
            schema: "discipline");

        migrationBuilder.DropTable(
            name: "xp_impact_policy_versions",
            schema: "gamification");

        migrationBuilder.DropIndex(
            name: "IX_xp_entries_OwnerId_AttributedLocalDate_EntryType",
            schema: "gamification",
            table: "xp_entries");

        migrationBuilder.DropColumn(
            name: "AssessmentId",
            schema: "gamification",
            table: "xp_entries");

        migrationBuilder.DropColumn(
            name: "AttributedLocalDate",
            schema: "gamification",
            table: "xp_entries");

        migrationBuilder.DropColumn(
            name: "CalculationRevision",
            schema: "gamification",
            table: "xp_entries");

        migrationBuilder.DropColumn(
            name: "ChargeGroupKey",
            schema: "gamification",
            table: "xp_entries");

        migrationBuilder.DropColumn(
            name: "CorrectionRefEntryId",
            schema: "gamification",
            table: "xp_entries");

        migrationBuilder.DropColumn(
            name: "EntryType",
            schema: "gamification",
            table: "xp_entries");

        migrationBuilder.DropColumn(
            name: "PolicyVersion",
            schema: "gamification",
            table: "xp_entries");

        migrationBuilder.DropColumn(
            name: "RuleVersion",
            schema: "gamification",
            table: "xp_entries");
    }
}
