using CaloriesCounter.Domain;
using YamlDotNet.Core;
using YamlDotNet.Serialization;
using YamlDotNet.Serialization.NamingConventions;

namespace CaloriesCounter.Repositories;

/// <summary>Content of exercise_rates.yaml.</summary>
public record ExerciseRates(decimal CaloriesPer60MinutesSwimming, decimal CaloriesPer10000Steps)
{
    // Used by the YAML reader, which then sets each field.
    public ExerciseRates() : this(0, 0) { }

    public decimal Expenditure(Activity activity) =>
        CaloriesPer60MinutesSwimming * activity.SwimmingMinutes / 60 + CaloriesPer10000Steps * activity.Steps / 10000;
}

/// <summary>Reads the YAML file in a folder on each call, and locates the illustrations of the foods (ADR 0011).</summary>
public class ReferenceRepository(string folder) : IReferenceRepository
{
    private const string ImagesFolder = "images";

    public string ImagePath(string imageFile) => Path.Combine(folder, ImagesFolder, Path.GetFileName(imageFile));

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
