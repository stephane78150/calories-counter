using CaloriesCounter.Domain;

namespace CaloriesCounter.Repositories;

/// <summary>Stores days. Saving replaces the stored day of the same date.</summary>
public interface IDayRepository
{
    Task<Day?> Find(DateOnly date);
    Task Save(Day day);
}
