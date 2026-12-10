using Microsoft.EntityFrameworkCore.Migrations;

#nullable disable

namespace CaloriesCounter.Migrations;

/// <inheritdoc />
public partial class _20261210151734_AddFoods : Migration
{
    /// <inheritdoc />
    protected override void Up(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.CreateTable(
            name: "Foods",
            columns: table => new
            {
                Id = table.Column<int>(type: "int", nullable: false)
                    .Annotation("SqlServer:Identity", "1, 1"),
                Name = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: false),
                Unit = table.Column<string>(type: "nvarchar(10)", maxLength: 10, nullable: false),
                Calories = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Protein = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Carbs = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Fat = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Fiber = table.Column<decimal>(type: "decimal(12,2)", precision: 12, scale: 2, nullable: false),
                Image = table.Column<string>(type: "nvarchar(100)", maxLength: 100, nullable: true)
            },
            constraints: table =>
            {
                table.PrimaryKey("PK_Foods", x => x.Id);
            });

        migrationBuilder.CreateIndex(
            name: "IX_Foods_Name",
            table: "Foods",
            column: "Name",
            unique: true);

        // The reference foods that foods.yaml held: it was a one-off seed (ADR 0018).
        migrationBuilder.InsertData(
            table: "Foods",
            columns: ["Name", "Unit", "Image", "Calories", "Protein", "Carbs", "Fat", "Fiber"],
            values: new object?[,]
            {
                { "Lait demi-écrémé (mug)", "piece", "milk-mug.svg", 121m, 8.7m, 12.5m, 4m, 0m },
                { "Flocons d'avoine", "g", "oat-flakes.svg", 367m, 13.3m, 57.9m, 6.5m, 10.2m },
                { "Soupe à la tomate Liebig", "g", "tomato-soup.svg", 36m, 1m, 6.4m, 0.6m, 0.6m },
                { "Carottes râpées Pierre Martinet", "g", "grated-carrots.svg", 79m, 1.1m, 5.6m, 5.2m, 2.8m },
                { "Betteraves rouges Pierre Martinet", "g", "beetroot.svg", 66m, 1.1m, 5.3m, 3.9m, 2.4m },
                { "Œuf dur", "piece", "hard-boiled-egg.svg", 67m, 6.8m, 0.3m, 4.3m, 0m },
                { "Filet de poulet (cru)", "g", "chicken-breast.svg", 110m, 23.4m, 0m, 1.5m, 0m },
                { "Steak haché 5 % (cru)", "g", "ground-beef.svg", 130m, 21.9m, 0.3m, 4.6m, 0m },
                { "Pavé de saumon (cru)", "g", "salmon-fillet.svg", 194m, 20.5m, 0m, 12.4m, 0m },
                { "Thon au naturel (boîte)", "piece", "canned-tuna.svg", 155m, 37.5m, 0m, 0.6m, 0m },
                { "Riz complet (sec)", "g", "brown-rice.svg", 350m, 7m, 71.4m, 2.8m, 5m },
                { "Riz basmati (sec)", "g", "basmati-rice.svg", 353m, 7.7m, 77.8m, 0.8m, 0.9m },
                { "Pâtes complètes (sèches)", "g", "whole-wheat-pasta.svg", 353m, 11.8m, 67.6m, 2.2m, 6.1m },
                { "Haricots rouges (secs)", "g", "kidney-beans.svg", 314m, 22.5m, 46.1m, 1.1m, 15.2m },
                { "Lentilles (sèches)", "g", "lentils.svg", 331m, 25.4m, 50.6m, 1.3m, 7.6m },
                { "Flageolets (secs)", "g", "flageolet-beans.svg", 315m, 19.1m, 42.1m, 2.6m, 23.4m },
                { "Yaourt nature", "piece", "plain-yogurt.svg", 57m, 5m, 3.3m, 1.9m, 0m },
                { "Fromage blanc 3 %", "g", "fromage-blanc.svg", 77m, 8m, 3.5m, 3.3m, 0m },
                { "Faisselle", "piece", "faisselle.svg", 84m, 4.5m, 3.6m, 5.5m, 0m },
                { "Compote de pomme sans sucres ajoutés", "piece", "apple-compote.svg", 57m, 0.5m, 12m, 0.6m, 1.3m },
                { "Banane", "piece", "banana.svg", 109m, 1.3m, 23.6m, 0.3m, 3.2m },
                { "Mangue en morceaux", "g", "mango-pieces.svg", 74m, 0.6m, 14.3m, 0.3m, 1.6m },
                { "Framboises", "g", "raspberries.svg", 49m, 1.2m, 5.8m, 0.8m, 4.3m },
                { "Ananas en morceaux", "g", "pineapple-pieces.svg", 54m, 0.4m, 11.7m, 0.3m, 1.2m }
            });
    }

    /// <inheritdoc />
    protected override void Down(MigrationBuilder migrationBuilder)
    {
        migrationBuilder.DropTable(
            name: "Foods");
    }
}
