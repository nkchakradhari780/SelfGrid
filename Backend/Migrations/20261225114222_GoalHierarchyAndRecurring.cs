using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace Backend.Migrations;

/// <inheritdoc />
public partial class _20261225114222_GoalHierarchyAndRecurring : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<bool>(
            name: "IsRecurring",
            schema: "tasks",
            table: "tasks",
            type: "boolean",
            nullable: false,
            defaultValue: false);

        migrationBuilder.AddColumn<string>(
            name: "RecurrenceRule",
            schema: "tasks",
            table: "tasks",
            type: "text",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "GoalId",
            schema: "habits",
            table: "habits",
            type: "uuid",
            nullable: true);

        migrationBuilder.AddColumn<Guid>(
            name: "ParentGoalId",
            schema: "goals",
            table: "goals",
            type: "uuid",
            nullable: true);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "IsRecurring",
            schema: "tasks",
            table: "tasks");

        migrationBuilder.DropColumn(
            name: "RecurrenceRule",
            schema: "tasks",
            table: "tasks");

        migrationBuilder.DropColumn(
            name: "GoalId",
            schema: "habits",
            table: "habits");

        migrationBuilder.DropColumn(
            name: "ParentGoalId",
            schema: "goals",
            table: "goals");
    }
}
