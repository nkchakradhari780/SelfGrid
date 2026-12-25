using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225093624_Phase8Administration : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "administration");

        migrationBuilder.CreateTable(
            name: "audit_logs",
            schema: "administration",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Action = table.Column<string>(type: "text", nullable: false),
                ResourceType = table.Column<string>(type: "text", nullable: false),
                ResourceId = table.Column<string>(type: "text", nullable: true),
                OccurredAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_audit_logs", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "export_requests",
            schema: "administration",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                CompletedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_export_requests", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "feature_flags",
            schema: "administration",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                Key = table.Column<string>(type: "text", nullable: false),
                IsEnabled = table.Column<bool>(type: "boolean", nullable: false),
                Description = table.Column<string>(type: "text", nullable: true),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_feature_flags", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_audit_logs_OwnerId_OccurredAtUtc",
            schema: "administration",
            table: "audit_logs",
            columns: new[] { "OwnerId", "OccurredAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_export_requests_OwnerId",
            schema: "administration",
            table: "export_requests",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_feature_flags_Key",
            schema: "administration",
            table: "feature_flags",
            column: "Key",
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "audit_logs",
            schema: "administration");

        migrationBuilder.DropTable(
            name: "export_requests",
            schema: "administration");

        migrationBuilder.DropTable(
            name: "feature_flags",
            schema: "administration");
    }
}
