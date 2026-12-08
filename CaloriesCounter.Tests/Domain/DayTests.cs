using CaloriesCounter.Domain;

namespace CaloriesCounter.Tests.Domain;

public class DayTests
{
    private static readonly DateOnly Monday = new(2026, 12, 7);

    [Fact]
    public void Recording_an_activity_keeps_it_with_its_exercise_expenditure()
    {
        var day = new Day(Monday);

        day.RecordActivity(new Activity(60, 10_000), 900);

        day.Activity.Should().Be(new Activity(60, 10_000));
        day.ExerciseExpenditure.Should().Be(900);
    }

    [Fact]
    public void A_hunger_note_of_1000_characters_is_accepted()
    {
        var day = new Day(Monday);
        var note = new string('a', 1000);

        day.RecordHungerNote(note);

        day.HungerNote.Should().Be(note);
    }

    [Fact]
    public void A_hunger_note_longer_than_1000_characters_is_rejected_and_the_previous_note_kept()
    {
        var day = new Day(Monday);
        day.RecordHungerNote("Fringale à 17h");

        var act = () => day.RecordHungerNote(new string('a', 1001));

        act.Should().Throw<InvalidValueException>()
            .WithMessage("La note de faim ne peut pas dépasser 1000 caractères.");
        day.HungerNote.Should().Be("Fringale à 17h");
    }

    [Fact]
    public void A_new_day_has_no_activity_and_no_note()
    {
        var day = new Day(Monday);

        day.Activity.Should().Be(Activity.None);
        day.ExerciseExpenditure.Should().Be(0);
        day.HungerNote.Should().Be("");
    }
}
