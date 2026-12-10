using CaloriesCounter.Domain;

namespace CaloriesCounter.Repositories;

/// <summary>Stores the reference foods.</summary>
public interface IFoodRepository
{
    /// <summary>Every food, ordered by name.</summary>
    Task<List<Food>> ListAll();

    Task<Food?> Find(string name);

    Task Add(Food food);
}
