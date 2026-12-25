using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225111059_Step3TasksEnhancements : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "task_checklist_items",
            schema: "tasks",
            columns: table => new
            {
                Id = table.Column<Guid>(type: "uuid", nullable: false),
                OwnerId = table.Column<Guid>(type: "uuid", nullable: false),
                TaskId = table.Column<Guid>(type: "uuid", nullable: false),
                Text = table.Column<string>(type: "text", nullable: false),
                IsDone = table.Column<bool>(type: "boolean", nullable: false),
                OrderIndex = table.Column<int>(type: "integer", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_task_checklist_items", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_task_checklist_items_OwnerId_TaskId",
            schema: "tasks",
            table: "task_checklist_items",
            columns: new[] { "OwnerId", "TaskId" });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "task_checklist_items",
            schema: "tasks");
    }
}
