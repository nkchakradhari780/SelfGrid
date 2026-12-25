using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225111657_Step5FocusLinks : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<Guid>(
            name: "ProjectId",
            schema: "focus",
            table: "focus_sessions",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "SkillId",
            schema: "focus",
            table: "focus_sessions",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "TaskId",
            schema: "focus",
            table: "focus_sessions",
            type: "uuid",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "ProjectId",
            schema: "focus",
            table: "focus_sessions");

        migrationBuilder.DropColumn(
            name: "SkillId",
            schema: "focus",
            table: "focus_sessions");

        migrationBuilder.DropColumn(
            name: "TaskId",
            schema: "focus",
            table: "focus_sessions");
    }
}
