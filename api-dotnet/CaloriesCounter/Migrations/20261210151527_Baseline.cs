using System;
using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CaloriesCounter.Migrations;

/// <inheritdoc />
public partial class _20261210151527_Baseline : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Days",
            columns: table => new
            {
                Date = table.Column<DateOnly>(type: "date", nullable: false),
                SwimmingMinutes = table.Column<int>(type: "int", nullable: false),
                Steps = table.Column<int>(type: "int", nullable: false),
                ExerciseExpenditure = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                HungerNote = table.Column<string>(type: "nvarchar(max)", nullable: false)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Days", x => x.Date);
            });

        migrationBuilder.CreateTable(
            name: "Intakes",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Meal = table.Column<int>(type: "int", nullable: false),
                Food = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Unit = table.Column<string>(type: "nvarchar(max)", nullable: false),
                Quantity = table.Column<decimal>(type: "decimal(18,2)", nullable: false),
                Calories = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Protein = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Carbs = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Fat = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Fiber = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Date = table.Column<DateOnly>(type: "date", nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Intakes", x => x.Id);
                table.ForeignKey(
                    name: "FK_Intakes_Days_Date",
                    column: x => x.Date,
                    principalTable: "Days",
                    principalColumn: "Date",
                    onDelete: ReferentialAction.Cascade);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Intakes_Date",
            table: "Intakes",
            column: "Date");
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Intakes");

        migrationBuilder.DropTable(
            name: "Days");
    }
}
