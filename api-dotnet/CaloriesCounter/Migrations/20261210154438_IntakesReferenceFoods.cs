using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CaloriesCounter.Migrations;

/// <inheritdoc />
public partial class _20261210154438_IntakesReferenceFoods : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        // The existing intakes only hold the name of their food and copied values: they cannot point to a Food,
        // and the data has no value (ADR 0019).
        migrationBuilder.Sql("DELETE FROM Intakes");

        migrationBuilder.DropColumn(
            name: "Food",
            table: "Intakes");

        migrationBuilder.AlterColumn<decimal>(
            name: "Protein",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2);

        migrationBuilder.AlterColumn<decimal>(
            name: "Fiber",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2);

        migrationBuilder.AlterColumn<decimal>(
            name: "Fat",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2);

        migrationBuilder.AlterColumn<decimal>(
            name: "Carbs",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2);

        migrationBuilder.AlterColumn<decimal>(
            name: "Calories",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: true,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2);

        migrationBuilder.AddColumn<int>(
            name: "FoodId",
            table: "Intakes",
            type: "int",
            nullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Label",
            table: "Intakes",
            type: "nvarchar(100)",
            maxLength: 100,
            nullable: true);

        migrationBuilder.CreateIndex(
            name: "IX_Intakes_FoodId",
            table: "Intakes",
            column: "FoodId");

        migrationBuilder.AddForeignKey(
            name: "FK_Intakes_Foods_FoodId",
            table: "Intakes",
            column: "FoodId",
            principalTable: "Foods",
            principalColumn: "Id",
            onDelete: ReferentialAction.Cascade);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropForeignKey(
            name: "FK_Intakes_Foods_FoodId",
            table: "Intakes");

        migrationBuilder.DropIndex(
            name: "IX_Intakes_FoodId",
            table: "Intakes");

        migrationBuilder.DropColumn(
            name: "FoodId",
            table: "Intakes");

        migrationBuilder.DropColumn(
            name: "Label",
            table: "Intakes");

        migrationBuilder.AlterColumn<decimal>(
            name: "Protein",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2,
            oldNullable: true);

        migrationBuilder.AlterColumn<decimal>(
            name: "Fiber",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2,
            oldNullable: true);

        migrationBuilder.AlterColumn<decimal>(
            name: "Fat",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2,
            oldNullable: true);

        migrationBuilder.AlterColumn<decimal>(
            name: "Carbs",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2,
            oldNullable: true);

        migrationBuilder.AlterColumn<decimal>(
            name: "Calories",
            table: "Intakes",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: false,
            defaultValue: 0m,
            oldClrType: typeof(decimal),
            oldType: "decimal(12,2)",
            oldPrecision: 12,
            oldScale: 2,
            oldNullable: true);

        migrationBuilder.AddColumn<string>(
            name: "Food",
            table: "Intakes",
            type: "nvarchar(max)",
            nullable: false,
            defaultValue: "");
    }
}
