using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CaloriesCounter.Migrations;

/// <inheritdoc />
public partial class _20261210152010_VolumeUnitAndDefaultQuantity : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.AddColumn<decimal>(
            name: "DefaultQuantity",
            table: "Foods",
            type: "decimal(12,2)",
            precision: 12,
            scale: 2,
            nullable: false,
            defaultValue: 0m);

        // Every food starts from 100 g or one piece, except the mug of milk, which becomes a volume food:
        // its values per piece (a 250 ml mug) are divided by 2.5 to get them per 100 ml.
        migrationBuilder.Sql("UPDATE Foods SET DefaultQuantity = 100 WHERE Unit = 'g'");
        migrationBuilder.Sql("UPDATE Foods SET DefaultQuantity = 1 WHERE Unit = 'piece'");
        migrationBuilder.Sql("""
            UPDATE Foods SET Unit = 'ml', DefaultQuantity = 250,
                Calories = Calories / 2.5, Protein = Protein / 2.5, Carbs = Carbs / 2.5, Fat = Fat / 2.5, Fiber = Fiber / 2.5
            WHERE Name = N'Lait demi-écrémé (mug)'
            """);
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropColumn(
            name: "DefaultQuantity",
            table: "Foods");
    }
}
