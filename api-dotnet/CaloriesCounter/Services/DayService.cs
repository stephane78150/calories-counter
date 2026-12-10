using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;

namespace CaloriesCounter.Services;

/// <summary>Use cases on a day. Pages call this class only, never the repositories or Day directly.</summary>
public class DayService(IDayRepository days, IFoodRepository foods, IReferenceRepository reference)
{
    public async Task<Day> GetDay(DateOnly date) => await days.Find(date) ?? new Day(date);

    public Task<List<Food>> Foods() => foods.ListAll();

    /// <summary>The file of a food's illustration, or null for an unknown food, one without an image or a missing file.</summary>
    public async Task<string?> FoodImagePath(string foodName)
    {
        var food = await foods.Find(foodName);
        if (food is not { HasImage: true })
            return null;
        var path = reference.ImagePath(food.Image!);
        return File.Exists(path) ? path : null;
    }

    /// <summary>
    /// Checks the food and the quantity before loading the day, so a rejected intake saves nothing.
    /// The values are copied from the reference food when the intake is recorded.
    /// </summary>
    public async Task<Day> AddIntake(DateOnly date, Meal meal, string foodName, decimal quantity)
    {
        var food = await foods.Find(foodName)
            ?? throw new InvalidValueException("Choisissez un aliment dans la liste.");
        var amount = new Quantity(quantity);

        var day = await GetDay(date);
        day.AddIntake(new Intake(meal, food.Name, food.Unit, amount, food.Values));
        await days.Save(day);
        return day;
    }

    public async Task<Day> DeleteIntake(DateOnly date, int intakeId)
    {
        var day = await GetDay(date);
        day.RemoveIntake(intakeId);
        await days.Save(day);
        return day;
    }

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
