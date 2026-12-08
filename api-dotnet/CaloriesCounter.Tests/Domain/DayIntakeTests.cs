using System.Reflection;
using CaloriesCounter.Domain;

namespace CaloriesCounter.Tests.Domain;

public class DayIntakeTests
{
    private static readonly DateOnly Monday = new(2026, 12, 7);
    private static readonly NutritionalValues Egg = new(75, 6.5m, 0.5m, 5, 0);
    private static readonly NutritionalValues Rice = new(350, 7, 78, 1, 1.5m);

    private static Intake Egg2(Meal meal, int id) => WithId(new Intake(meal, "Œuf", Unit.Counted, new Quantity(2), Egg), id);

    // Ids are given by the database; the tests set them the same way EF Core would have.
    private static Intake WithId(Intake intake, int id)
    {
        typeof(Intake).GetProperty(nameof(Intake.Id))!.GetSetMethod(nonPublic: true)!.Invoke(intake, [id]);
        return intake;
    }

    [Fact]
    public void A_counted_intake_has_the_values_of_its_quantity()
    {
        var intake = new Intake(Meal.Breakfast, "Œuf", Unit.Counted, new Quantity(2), Egg);

        intake.Values.Should().Be(Egg.Scale(2));
        intake.Quantity.Value.Should().Be(2);
    }

    [Fact]
    public void A_weighed_intake_scales_its_values_per_100_grams()
    {
        var intake = new Intake(Meal.Lunch, "Riz (sec)", Unit.Weighed, new Quantity(150), Rice);

        intake.Values.Should().Be(Rice.Scale(1.5m));
    }

    [Fact]
    public void Totals_are_per_meal_and_for_the_day()
    {
        var day = new Day(Monday);
        day.AddIntake(Egg2(Meal.Breakfast, 1));
        day.AddIntake(Egg2(Meal.Breakfast, 2));
        day.AddIntake(Egg2(Meal.Dinner, 3));

        day.TotalFor(Meal.Breakfast).Should().Be(Egg.Scale(4));
        day.TotalFor(Meal.Lunch).Should().Be(NutritionalValues.Zero);
        day.Total.Should().Be(Egg.Scale(6));
    }

    [Fact]
    public void Removing_an_intake_takes_only_that_intake_out()
    {
        var day = new Day(Monday);
        day.AddIntake(Egg2(Meal.Breakfast, 1));
        day.AddIntake(Egg2(Meal.Breakfast, 2));

        day.RemoveIntake(1);

        day.Intakes.Should().ContainSingle().Which.Id.Should().Be(2);
    }

    [Fact]
    public void A_new_day_with_nothing_recorded_is_not_recorded()
    {
        new Day(Monday).IsRecorded.Should().BeFalse();
    }

    [Fact]
    public void A_day_with_an_intake_is_recorded()
    {
        var day = new Day(Monday);
        day.AddIntake(Egg2(Meal.Breakfast, 1));

        day.IsRecorded.Should().BeTrue();
    }

    [Fact]
    public void A_day_with_activity_or_a_hunger_note_is_recorded()
    {
        var withActivity = new Day(Monday);
        withActivity.RecordActivity(new Activity(30, 0), 250);
        var withNote = new Day(Monday);
        withNote.RecordHungerNote("Fringale");

        withActivity.IsRecorded.Should().BeTrue();
        withNote.IsRecorded.Should().BeTrue();
    }

    [Fact]
    public void A_day_whose_intakes_were_all_removed_is_no_longer_recorded()
    {
        var day = new Day(Monday);
        day.AddIntake(Egg2(Meal.Breakfast, 1));

        day.RemoveIntake(1);

        day.IsRecorded.Should().BeFalse();
    }
}

public class DayRemovedIntakeTests
{
    private static readonly DateOnly Monday = new(2026, 12, 7);

    [Fact]
    public void Removing_a_stored_intake_remembers_its_id_so_the_save_deletes_only_that_row()
    {
        var day = new Day(Monday);
        var intake = new Intake(Meal.Snack, "Œuf", Unit.Counted, new Quantity(1), new NutritionalValues(75, 6.5m, 0.5m, 5, 0));
        typeof(Intake).GetProperty(nameof(Intake.Id))!.GetSetMethod(nonPublic: true)!.Invoke(intake, [5]);
        day.AddIntake(intake);

        day.RemoveIntake(5);

        day.RemovedIntakeIds.Should().ContainSingle().Which.Should().Be(5);
    }

    [Fact]
    public void Removing_an_intake_not_yet_saved_remembers_nothing()
    {
        var day = new Day(Monday);
        day.AddIntake(new Intake(Meal.Snack, "Œuf", Unit.Counted, new Quantity(1), new NutritionalValues(75, 6.5m, 0.5m, 5, 0)));

        day.RemoveIntake(0);

        day.RemovedIntakeIds.Should().BeEmpty();
    }
}
