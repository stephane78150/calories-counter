using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;

namespace CaloriesCounter.Services;

/// <summary>Use cases on a day. Pages call this class only, never the repositories or Day directly.</summary>
public class DayService(IDayRepository days, IReferenceRepository reference)
{
    public async Task<Day> GetDay(DateOnly date) => await days.Find(date) ?? new Day(date);

    /// <summary>
    /// Validates the activity first, then reads the rates: a rejected value or a broken rates file
    /// leaves the stored day untouched.
    /// </summary>
    public async Task<Day> RecordActivity(DateOnly date, int swimmingMinutes, int steps)
    {
        var activity = new Activity(swimmingMinutes, steps);
        var expenditure = reference.Rates().Expenditure(activity);

        var day = await GetDay(date);
        day.RecordActivity(activity, expenditure);
        await days.Save(day);
        return day;
    }

    /// <summary>
    /// Changes only the note of the stored day. The activity the page is showing may be unsaved,
    /// so it is never written here, and the rates are not read.
    /// </summary>
    public async Task RecordHungerNote(DateOnly date, string note)
    {
        var day = await GetDay(date);
        day.RecordHungerNote(note);
        await days.Save(day);
    }
}
