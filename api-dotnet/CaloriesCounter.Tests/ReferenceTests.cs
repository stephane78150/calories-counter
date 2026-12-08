using System.Globalization;
using CaloriesCounter.Repositories;

namespace CaloriesCounter.Tests;

public sealed class ReferenceTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("reference").FullName;
    private readonly IReferenceRepository reference;

    public ReferenceTests()
    {
        // Same culture as the application, where the decimal separator is a comma.
        CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
        reference = new ReferenceRepository(folder);
    }

    public void Dispose() => Directory.Delete(folder, recursive: true);

    private void Write(string file, string content) => File.WriteAllText(Path.Combine(folder, file), content);

    [Fact]
    public void Foods_are_read_from_the_yaml_file()
    {
        Write("foods.yaml", """
            # Values per 100 g or per piece.
            - name: Pâtes (sèches)
              unit: g
              calories: 360
              protein: 12
              carbs: 72
              fat: 1.5
              fiber: 3
            """);

        reference.Foods().Should().ContainSingle()
            .Which.Should().Be(new Food("Pâtes (sèches)", "g", 360, 12, 72, 1.5m, 3));
    }

    [Fact]
    public void Exercise_rates_are_read_from_the_yaml_file()
    {
        Write("exercise_rates.yaml", """
            # Calories burned.
            caloriesPer60MinutesSwimming: 500
            caloriesPer10000Steps: 400
            """);

        reference.Rates().Should().Be(new ExerciseRates(500, 400));
    }

    [Fact]
    public void A_missing_file_is_reported_in_French_with_its_name()
    {
        var act = () => reference.Rates();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("exercise_rates.yaml est introuvable.");
    }

    [Fact]
    public void A_missing_folder_is_reported_as_a_missing_file_in_French()
    {
        var missingFolder = new ReferenceRepository(Path.Combine(folder, "absent"));

        var act = () => missingFolder.Rates();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("exercise_rates.yaml est introuvable.");
    }

    [Fact]
    public void A_file_that_cannot_be_read_is_reported_in_French_with_its_name()
    {
        // A folder where the file should be cannot be read as a file.
        Directory.CreateDirectory(Path.Combine(folder, "foods.yaml"));

        var act = () => reference.Foods();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("foods.yaml est illisible.");
    }

    [Fact]
    public void A_malformed_file_is_reported_in_French_with_its_name_and_line()
    {
        Write("foods.yaml", """
            - name: Pomme
              unit: piece
               calories: 80
            """);

        var act = () => reference.Foods();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("foods.yaml est mal formé (ligne 3).");
    }

    [Theory]
    [InlineData("1,5")]
    [InlineData("1.000,5")]
    [InlineData("1,000")]
    public void A_decimal_written_with_a_comma_is_rejected(string written)
    {
        Write("foods.yaml", $"""
            - name: Pomme
              unit: piece
              fat: {written}
            """);

        var act = () => reference.Foods();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("foods.yaml est mal formé (ligne 3).");
    }

    [Fact]
    public void A_comma_cannot_cut_a_decimal_short_in_the_one_line_style()
    {
        Write("foods.yaml", "- { name: Pomme, unit: piece, fat: 1,5 }");

        var act = () => reference.Foods();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("foods.yaml est mal formé (ligne 1).");
    }

    [Theory]
    [InlineData("")]
    [InlineData("# Only a comment.")]
    public void An_empty_file_is_reported(string content)
    {
        Write("exercise_rates.yaml", content);

        var act = () => reference.Rates();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("exercise_rates.yaml est vide.");
    }

    [Fact]
    public void A_food_with_an_unknown_unit_is_reported()
    {
        Write("foods.yaml", """
            - name: Pomme
              unit: kg
            """);

        var act = () => reference.Foods();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("""foods.yaml : « Pomme » doit avoir un champ "name" renseigné et un champ "unit" valant "g" ou "piece".""");
    }

    [Fact]
    public void An_image_that_is_not_in_the_images_folder_is_reported()
    {
        Write("foods.yaml", """
            - name: Pomme
              unit: piece
              image: apple.svg
            """);

        var act = () => reference.Foods();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("foods.yaml : l'image « apple.svg » de « Pomme » est introuvable dans le dossier images.");
    }

    [Theory]
    [InlineData("../foods.yaml")]
    [InlineData("../apple.svg")]
    [InlineData("apple.png")]
    public void An_image_that_is_not_the_name_of_an_svg_file_is_reported(string image)
    {
        Write("foods.yaml", $"""
            - name: Pomme
              unit: piece
              image: {image}
            """);

        var act = () => reference.Foods();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("foods.yaml : l'image de « Pomme » doit être le nom d'un fichier .svg du dossier images.");
    }

    [Fact]
    public void A_stray_dash_in_the_food_list_is_reported()
    {
        Write("foods.yaml", """
            - name: Pomme
              unit: piece
            -
            """);

        var act = () => reference.Foods();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("foods.yaml contient un aliment vide (un tiret seul).");
    }

    [Fact]
    public void A_change_to_a_file_is_picked_up_by_the_next_read()
    {
        Write("exercise_rates.yaml", "caloriesPer60MinutesSwimming: 500");
        reference.Rates();

        Write("exercise_rates.yaml", "caloriesPer60MinutesSwimming: 600");

        reference.Rates().CaloriesPer60MinutesSwimming.Should().Be(600);
    }

    [Fact]
    public void The_shipped_files_hold_the_reference_data()
    {
        var shipped = new ReferenceRepository(AppContext.BaseDirectory);

        var foods = shipped.Foods();

        foods.Should().HaveCount(24);
        foods.Should().Contain(new Food("Œuf dur", "piece", 67, 6.8m, 0.3m, 4.3m, 0, "hard-boiled-egg.svg"));
        foods.Should().Contain(new Food("Riz complet (sec)", "g", 350, 7, 71.4m, 2.8m, 5, "brown-rice.svg"));
        shipped.Rates().Should().Be(new ExerciseRates(500, 400));
    }

    [Fact]
    public void Every_shipped_food_has_an_existing_image()
    {
        var shipped = new ReferenceRepository(AppContext.BaseDirectory);

        shipped.Foods().Should().NotBeEmpty().And.AllSatisfy(food =>
            File.Exists(shipped.ImagePath(food)).Should().BeTrue($"« {food.Name} » must have an image"));
    }
}
