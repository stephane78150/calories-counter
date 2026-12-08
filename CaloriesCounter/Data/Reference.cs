using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CaloriesCounter.Data;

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

    public decimal Expenditure(int swimmingMinutes, int steps) =>
        CaloriesPer60MinutesSwimming * swimmingMinutes / 60 + CaloriesPer10000Steps * steps / 10000;
}

/// <summary>Reads the YAML files on each call: a change is picked up by reloading the page.</summary>
public class Reference(IWebHostEnvironment environment)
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

    private T ReadYaml<T>(string file)
    {
        var deserializer = new DeserializerBuilder()
            .WithNamingConvention(CamelCaseNamingConvention.Instance)
            .Build();
        var content = File.ReadAllText(Path.Combine(environment.ContentRootPath, file));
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
