using CaloriesCounter.Repositories;

namespace CaloriesCounter.Services;

/// <summary>One row of History: a recorded day with its totals.</summary>
public record HistoryRow(DateOnly Date, decimal Calories, decimal Expenditure, string Note);

/// <summary>History rows, newest first. Which days appear, and their totals, come from the Day aggregate.</summary>
public class HistoryService(IDayRepository days)
{
    public async Task<IReadOnlyList<HistoryRow>> Rows() =>
        (await days.ListAll())
            .Where(d => d.IsRecorded)
            .OrderByDescending(d => d.Date)
            .Select(d => new HistoryRow(d.Date, d.Total.Calories, d.ExerciseExpenditure, d.HungerNote))
            .ToList();
}
