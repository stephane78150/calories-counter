using CaloriesCounter.Domain;

namespace CaloriesCounter.Repositories;

/// <summary>Stores days. Saving replaces the stored day of the same date, with its intakes.</summary>
public interface IDayRepository
{
    Task<Day?> Find(DateOnly date);

    /// <summary>Every stored day, with its intakes. Used by History.</summary>
    Task<List<Day>> ListAll();

    Task Save(Day day);
}
