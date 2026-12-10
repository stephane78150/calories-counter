using CaloriesCounter.Domain;

namespace CaloriesCounter.Repositories;

/// <summary>Stores the reference foods.</summary>
public interface IFoodRepository
{
    /// <summary>Every food, ordered by name.</summary>
    Task<List<Food>> ListAll();

    Task<Food?> Find(string name);

    Task Add(Food food);

    /// <summary>Writes the default quantity and the values of a food read from this repository. Its intakes are kept.</summary>
    Task Update(Food food);

    /// <summary>Deletes the food; the database deletes its intakes with it (ADR 0019). False when there is no such food.</summary>
    Task<bool> Delete(string name);
}
