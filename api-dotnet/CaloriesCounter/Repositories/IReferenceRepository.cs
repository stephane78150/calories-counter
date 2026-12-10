namespace CaloriesCounter.Repositories;

/// <summary>Reference data kept in files: the exercise rates and the illustrations of the foods.</summary>
public interface IReferenceRepository
{
    /// <summary>The full path of an illustration, from the file name a food holds (ADR 0011).</summary>
    string ImagePath(string imageFile);

    ExerciseRates Rates();
}
