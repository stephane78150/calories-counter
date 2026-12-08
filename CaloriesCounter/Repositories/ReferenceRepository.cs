using CaloriesCounter.Data;
using CaloriesCounter.Domain;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CaloriesCounter.Repositories;

/// <summary>Entry of foods.yaml. Values per 100 g (unit "g") or per piece (unit "piece").</summary>
public record Food(string Name, string Unit, decimal Calories, decimal Protein, decimal Carbs, decimal Fat, decimal Fiber)
{
    // Used by the YAML reader, which then sets each field.
    public Food() : this("", "", 0, 0, 0, 0, 0) { }

    public bool IsWeighed => Unit == "g";

    public Intake Consume(DateOnly date, Meal meal, decimal quantity)
    {
        var factor = IsWeighed ? quantity / 100 : quantity;
        return new Intake
        {
            Date = date,
            Meal = meal,
            Food = Name,
            Unit = Unit,
            Quantity = quantity,
            Calories = Calories * factor,
            Protein = Protein * factor,
            Carbs = Carbs * factor,
            Fat = Fat * factor,
            Fiber = Fiber * factor,
        };
    }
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
    public List<Food> Foods()
    {
        var foods = ReadYaml<List<Food>>("foods.yaml");
        if (foods.Any(f => f is null))
            throw new InvalidDataException("foods.yaml contient un aliment vide (un tiret seul).");
        var invalid = foods.FirstOrDefault(f => string.IsNullOrWhiteSpace(f.Name) || f.Unit is not ("g" or "piece"));
        if (invalid is not null)
            throw new InvalidDataException($"foods.yaml : « {invalid.Name} » doit avoir un champ \"name\" renseigné et un champ \"unit\" valant \"g\" ou \"piece\".");
        return foods.OrderBy(f => f.Name, StringComparer.CurrentCultureIgnoreCase).ToList();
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
