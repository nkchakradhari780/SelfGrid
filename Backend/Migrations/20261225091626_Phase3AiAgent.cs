using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225091626_Phase3AiAgent : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.EnsureSchema(
            name: "ai_agent");

        migrationBuilder.CreateTable(
            name: "ai_conversations",
            schema: "ai_agent",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Title = table.Column<string>(type: "text", nullable: false),
                ModelId = table.Column<string>(type: "text", nullable: false),
                IsArchived = table.Column<bool>(type: "boolean", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ai_conversations", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ai_memories",
            schema: "ai_agent",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                Content = table.Column<string>(type: "text", nullable: false),
                SourceType = table.Column<string>(type: "text", nullable: false),
                ModelVersion = table.Column<string>(type: "text", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ai_memories", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ai_messages",
            schema: "ai_agent",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ConversationId = table.Column<Guid>(type: "uuid", nullable: false),
                Role = table.Column<string>(type: "text", nullable: false),
                Content = table.Column<string>(type: "text", nullable: false),
                ModelId = table.Column<string>(type: "text", nullable: true),
                TokensUsed = table.Column<int>(type: "integer", nullable: false),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ai_messages", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ai_proposals",
            schema: "ai_agent",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ConversationId = table.Column<Guid>(type: "uuid", nullable: false),
                ProposalType = table.Column<string>(type: "text", nullable: false),
                Summary = table.Column<string>(type: "text", nullable: false),
                DiffJson = table.Column<string>(type: "text", nullable: false),
                PayloadJson = table.Column<string>(type: "text", nullable: false),
                PayloadHash = table.Column<string>(type: "text", nullable: false),
                ExpectedVersion = table.Column<int>(type: "integer", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                ExpiresAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                ApprovedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                ExecutedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: true),
                CreatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                UpdatedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false),
                Version = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ai_proposals", x => x.Id);
            });

        migrationBuilder.CreateTable(
            name: "ai_tool_executions",
            schema: "ai_agent",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                ConversationId = table.Column<Guid>(type: "uuid", nullable: false),
                ProposalId = table.Column<Guid>(type: "uuid", nullable: true),
                ToolName = table.Column<string>(type: "text", nullable: false),
                IdempotencyKey = table.Column<string>(type: "text", nullable: false),
                Status = table.Column<string>(type: "text", nullable: false),
                ResultJson = table.Column<string>(type: "text", nullable: false),
                ExecutedAtUtc = table.Column<DateTimeOffset>(type: "timestamp with time zone", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_ai_tool_executions", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_ai_conversations_OwnerId_UpdatedAtUtc",
            schema: "ai_agent",
            table: "ai_conversations",
            columns: new[] { "OwnerId", "UpdatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_ai_memories_OwnerId",
            schema: "ai_agent",
            table: "ai_memories",
            column: "OwnerId");

        migrationBuilder.CreateIndex(
            name: "IX_ai_messages_ConversationId_CreatedAtUtc",
            schema: "ai_agent",
            table: "ai_messages",
            columns: new[] { "ConversationId", "CreatedAtUtc" });

        migrationBuilder.CreateIndex(
            name: "IX_ai_proposals_OwnerId_Status",
            schema: "ai_agent",
            table: "ai_proposals",
            columns: new[] { "OwnerId", "Status" });

        migrationBuilder.CreateIndex(
            name: "IX_ai_tool_executions_OwnerId_IdempotencyKey",
            schema: "ai_agent",
            table: "ai_tool_executions",
            columns: new[] { "OwnerId", "IdempotencyKey" },
            unique: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "ai_conversations",
            schema: "ai_agent");

        migrationBuilder.DropTable(
            name: "ai_memories",
            schema: "ai_agent");

        migrationBuilder.DropTable(
            name: "ai_messages",
            schema: "ai_agent");

        migrationBuilder.DropTable(
            name: "ai_proposals",
            schema: "ai_agent");

        migrationBuilder.DropTable(
            name: "ai_tool_executions",
            schema: "ai_agent");
    }
}
