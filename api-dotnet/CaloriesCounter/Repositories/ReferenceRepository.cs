using CaloriesCounter.Domain;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CaloriesCounter.Repositories;

/// <summary>
/// Entry of foods.yaml. Values per 100 g (unit "g") or per piece (unit "piece"). The image, when there is one,
/// is the file name of an SVG in the images folder (ADR 0011).
/// </summary>
public record Food(string Name, string Unit, decimal Calories, decimal Protein, decimal Carbs, decimal Fat, decimal Fiber, string? Image = null)
{
    // Used by the YAML reader, which then sets each field.
    public Food() : this("", "", 0, 0, 0, 0, 0) { }

    public bool IsWeighed => Unit == "g";

    public bool HasImage => !string.IsNullOrEmpty(Image);

    /// <summary>The nutritional values per 100 g or per piece, as the domain uses them.</summary>
    public NutritionalValues Values => new(Calories, Protein, Carbs, Fat, Fiber);

    /// <summary>The unit as the domain uses it.</summary>
    public CaloriesCounter.Domain.Unit Measure => CaloriesCounter.Domain.Unit.Parse(Unit);
}

/// <summary>Content of exercise_rates.yaml.</summary>
public record ExerciseRates(decimal CaloriesPer60MinutesSwimming, decimal CaloriesPer10000Steps)
{
    // Used by the YAML reader, which then sets each field.
    public ExerciseRates() : this(0, 0) { }

    public decimal Expenditure(Activity activity) =>
        CaloriesPer60MinutesSwimming * activity.SwimmingMinutes / 60 + CaloriesPer10000Steps * activity.Steps / 10000;
}

/// <summary>Reads the YAML files in a folder on each call: a change is picked up by reloading the page.</summary>
public class ReferenceRepository(string folder) : IReferenceRepository
{
    private const string ImagesFolder = "images";

    public List<Food> Foods()
    {
        var foods = ReadYaml<List<Food>>("foods.yaml");
        if (foods.Any(f => f is null))
            throw new InvalidDataException("foods.yaml contient un aliment vide (un tiret seul).");
        var invalid = foods.FirstOrDefault(f => string.IsNullOrWhiteSpace(f.Name) || f.Unit is not ("g" or "piece"));
        if (invalid is not null)
            throw new InvalidDataException($"foods.yaml : « {invalid.Name} » doit avoir un champ \"name\" renseigné et un champ \"unit\" valant \"g\" ou \"piece\".");
        foreach (var food in foods.Where(f => f.HasImage))
            CheckImage(food);
        return foods.OrderBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
    }

    public string? ImagePath(Food food) => food.HasImage ? Path.Combine(folder, ImagesFolder, food.Image!) : null;

    // A bare file name only, so that foods.yaml cannot make the application serve a file from elsewhere.
    private void CheckImage(Food food)
    {
        if (food.Image != Path.GetFileName(food.Image) || !food.Image!.EndsWith(".svg", StringComparison.OrdinalIgnoreCase))
            throw new InvalidDataException($"foods.yaml : l'image de « {food.Name} » doit être le nom d'un fichier .svg du dossier {ImagesFolder}.");
        if (!File.Exists(ImagePath(food)))
            throw new InvalidDataException($"foods.yaml : l'image « {food.Image} » de « {food.Name} » est introuvable dans le dossier {ImagesFolder}.");
    }

    public ExerciseRates Rates() => ReadYaml<ExerciseRates>("exercise_rates.yaml");

    // Every problem with a file is reported the same way: an InvalidDataException with a French message.
    private T ReadYaml<T>(string file)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();
        string content;
        try
        {
            content = File.ReadAllText(Path.Combine(folder, file));
        }
        catch (Exception e) when (e is FileNotFoundException or DirectoryNotFoundException)
        {
            throw new InvalidDataException($"{file} est introuvable.", e);
        }
        catch (Exception e) when (e is IOException or UnauthorizedAccessException)
        {
            throw new InvalidDataException($"{file} est illisible.", e);
        }

        try
        {
            return deserializer.Deserialize<T>(content) ?? throw new InvalidDataException($"{file} est vide.");
        }
        catch (YamlException e)
        {
            throw new InvalidDataException($"{file} est mal formé (ligne {e.Start.Line}).", e);
        }
    }
}
