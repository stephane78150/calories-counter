namespace CaloriesCounter.Repositories;

/// <summary>Reference data: foods and exercise rates, read from files.</summary>
public interface IReferenceRepository
{
    List<Food> Foods();
    ExerciseRates Rates();
}
