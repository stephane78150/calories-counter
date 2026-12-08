using System.Globalization;
using CaloriesCounter.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.Extensions.FileProviders;

namespace CaloriesCounter.Tests;

public sealed class ReferenceTests : IDisposable
{
    private readonly string folder = Directory.CreateTempSubdirectory("reference").FullName;
    private readonly Reference reference;

    public ReferenceTests()
    {
        // Same culture as the application, where the decimal separator is a comma.
        CultureInfo.CurrentCulture = new CultureInfo("fr-FR");
        reference = new Reference(new ContentRoot(folder));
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

        var food = Assert.Single(reference.Foods());

        Assert.Equal(new Food("Pâtes (sèches)", "g", 360, 12, 72, 1.5m, 3), food);
    }

    [Fact]
    public void Exercise_rates_are_read_from_the_yaml_file()
    {
        Write("exercise_rates.yaml", """
            # Calories burned.
            caloriesPer60MinutesSwimming: 500
            caloriesPer10000Steps: 400
            """);

        Assert.Equal(new ExerciseRates(500, 400), reference.Rates());
    }

    [Fact]
    public void A_malformed_file_is_reported_in_French_with_its_name_and_line()
    {
        Write("foods.yaml", """
            - name: Pomme
              unit: piece
               calories: 80
            """);

        var error = Assert.Throws<InvalidDataException>(() => reference.Foods());

        Assert.Equal("foods.yaml est mal formé (ligne 3).", error.Message);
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

        var error = Assert.Throws<InvalidDataException>(() => reference.Foods());

        Assert.Equal("foods.yaml est mal formé (ligne 3).", error.Message);
    }

    [Fact]
    public void A_comma_cannot_cut_a_decimal_short_in_the_one_line_style()
    {
        Write("foods.yaml", "- { name: Pomme, unit: piece, fat: 1,5 }");

        var error = Assert.Throws<InvalidDataException>(() => reference.Foods());

        Assert.Equal("foods.yaml est mal formé (ligne 1).", error.Message);
    }

    [Theory]
    [InlineData("")]
    [InlineData("# Only a comment.")]
    public void An_empty_file_is_reported(string content)
    {
        Write("exercise_rates.yaml", content);

        var error = Assert.Throws<InvalidDataException>(() => reference.Rates());

        Assert.Equal("exercise_rates.yaml est vide.", error.Message);
    }

    [Fact]
    public void A_food_with_an_unknown_unit_is_reported()
    {
        Write("foods.yaml", """
            - name: Pomme
              unit: kg
            """);

        var error = Assert.Throws<InvalidDataException>(() => reference.Foods());

        Assert.Equal("""foods.yaml : « Pomme » doit avoir un champ "name" renseigné et un champ "unit" valant "g" ou "piece".""", error.Message);
    }

    [Fact]
    public void A_stray_dash_in_the_food_list_is_reported()
    {
        Write("foods.yaml", """
            - name: Pomme
              unit: piece
            -
            """);

        var error = Assert.Throws<InvalidDataException>(() => reference.Foods());

        Assert.Equal("foods.yaml contient un aliment vide (un tiret seul).", error.Message);
    }

    [Fact]
    public void A_change_to_a_file_is_picked_up_by_the_next_read()
    {
        Write("exercise_rates.yaml", "caloriesPer60MinutesSwimming: 500");
        reference.Rates();

        Write("exercise_rates.yaml", "caloriesPer60MinutesSwimming: 600");

        Assert.Equal(600, reference.Rates().CaloriesPer60MinutesSwimming);
    }

    [Fact]
    public void The_shipped_files_hold_the_reference_data()
    {
        var shipped = new Reference(new ContentRoot(AppContext.BaseDirectory));

        var foods = shipped.Foods();

        Assert.Equal(12, foods.Count);
        Assert.Contains(new Food("Œuf", "piece", 75, 6.5m, 0.5m, 5, 0), foods);
        Assert.Contains(new Food("Riz (sec)", "g", 350, 7, 78, 1, 1.5m), foods);
        Assert.Equal(new ExerciseRates(500, 400), shipped.Rates());
    }

    private sealed class ContentRoot(string path) : IWebHostEnvironment
    {
        public string ContentRootPath { get; set; } = path;
        public string ApplicationName { get; set; } = "";
        public string EnvironmentName { get; set; } = "";
        public string WebRootPath { get; set; } = "";
        public IFileProvider ContentRootFileProvider { get; set; } = new NullFileProvider();
        public IFileProvider WebRootFileProvider { get; set; } = new NullFileProvider();
    }
}
