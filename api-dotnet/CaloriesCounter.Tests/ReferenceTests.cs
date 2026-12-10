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
        Directory.CreateDirectory(Path.Combine(folder, "exercise_rates.yaml"));

        var act = () => reference.Rates();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("exercise_rates.yaml est illisible.");
    }

    [Fact]
    public void A_malformed_file_is_reported_in_French_with_its_name_and_line()
    {
        Write("exercise_rates.yaml", """
            caloriesPer60MinutesSwimming: 500
              caloriesPer10000Steps: 400
            """);

        var act = () => reference.Rates();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("exercise_rates.yaml est mal formé (ligne 2).");
    }

    [Theory]
    [InlineData("1,5")]
    [InlineData("1.000,5")]
    [InlineData("1,000")]
    public void A_decimal_written_with_a_comma_is_rejected(string written)
    {
        Write("exercise_rates.yaml", $"""
            caloriesPer60MinutesSwimming: 500
            caloriesPer10000Steps: {written}
            """);

        var act = () => reference.Rates();

        act.Should().Throw<InvalidDataException>()
            .WithMessage("exercise_rates.yaml est mal formé (ligne 2).");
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
    public void A_change_to_a_file_is_picked_up_by_the_next_read()
    {
        Write("exercise_rates.yaml", "caloriesPer60MinutesSwimming: 500");
        reference.Rates();

        Write("exercise_rates.yaml", "caloriesPer60MinutesSwimming: 600");

        reference.Rates().CaloriesPer60MinutesSwimming.Should().Be(600);
    }

    [Fact]
    public void The_shipped_file_holds_the_exercise_rates()
    {
        new ReferenceRepository(AppContext.BaseDirectory).Rates().Should().Be(new ExerciseRates(500, 400));
    }

    [Fact]
    public void The_image_path_keeps_only_the_file_name()
    {
        reference.ImagePath("../secret.svg").Should().Be(Path.Combine(folder, "images", "secret.svg"));
    }
}
