namespace CaloriesCounter.Repositories;

/// <summary>Reference data: foods and exercise rates, read from files.</summary>
public interface IReferenceRepository
{
    List<Food> Foods();

    /// <summary>The full path of a food's illustration, or null when the food has none.</summary>
    string? ImagePath(Food food);

    ExerciseRates Rates();
}
