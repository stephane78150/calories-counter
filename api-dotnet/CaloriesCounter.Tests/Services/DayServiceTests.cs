using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;
using CaloriesCounter.Services;

namespace CaloriesCounter.Tests.Services;

public class DayServiceTests
{
    private static readonly DateOnly Monday = new(2026, 12, 7);

    private readonly IDayRepository days = Substitute.For<IDayRepository>();
    private readonly IFoodRepository foods = Substitute.For<IFoodRepository>();
    private readonly IReferenceRepository reference = Substitute.For<IReferenceRepository>();
    private readonly DayService service;

    public DayServiceTests()
    {
        reference.Rates().Returns(new ExerciseRates(500, 400));
        days.Find(Arg.Any<DateOnly>()).Returns(Task.FromResult<Day?>(null));
        service = new DayService(days, foods, reference);
    }

    [Fact]
    public async Task Recording_an_activity_saves_it_with_its_exercise_expenditure()
    {
        await service.RecordActivity(Monday, 60, 10_000);

        await days.Received(1).Save(Arg.Is<Day>(d =>
            d.Date == Monday && d.Activity == new Activity(60, 10_000) && d.ExerciseExpenditure == 900));
    }

    [Fact]
    public async Task An_out_of_range_activity_is_rejected_in_French_and_nothing_is_saved()
    {
        var act = () => service.RecordActivity(Monday, 1441, 0);

        await act.Should().ThrowAsync<InvalidValueException>()
            .WithMessage("Les minutes de natation doivent être comprises entre 0 et 1440.");
        await days.DidNotReceive().Save(Arg.Any<Day>());
    }

    [Fact]
    public async Task With_a_broken_rates_file_an_activity_is_not_saved()
    {
        reference.Rates().Returns<ExerciseRates>(_ => throw new InvalidDataException("exercise_rates.yaml est mal formé (ligne 3)."));

        var act = () => service.RecordActivity(Monday, 60, 10_000);

        await act.Should().ThrowAsync<InvalidDataException>();
        await days.DidNotReceive().Save(Arg.Any<Day>());
    }

    [Fact]
    public async Task A_hunger_note_is_saved_and_keeps_the_stored_activity_and_expenditure()
    {
        var stored = new Day(Monday);
        stored.RecordActivity(new Activity(60, 10_000), 900);
        days.Find(Monday).Returns(Task.FromResult<Day?>(stored));
        reference.Rates().Returns<ExerciseRates>(_ => throw new InvalidDataException("exercise_rates.yaml est mal formé (ligne 3)."));

        await service.RecordHungerNote(Monday, "Fringale à 17h");

        await days.Received(1).Save(Arg.Is<Day>(d =>
            d.HungerNote == "Fringale à 17h" && d.Activity == new Activity(60, 10_000) && d.ExerciseExpenditure == 900));
    }

    [Fact]
    public async Task A_hunger_note_longer_than_1000_characters_is_rejected_and_nothing_is_saved()
    {
        var act = () => service.RecordHungerNote(Monday, new string('a', 1001));

        await act.Should().ThrowAsync<InvalidValueException>();
        await days.DidNotReceive().Save(Arg.Any<Day>());
    }

    [Fact]
    public async Task A_day_with_nothing_stored_is_a_new_empty_day()
    {
        var day = await service.GetDay(Monday);

        day.Date.Should().Be(Monday);
        day.Activity.Should().Be(Activity.None);
        day.HungerNote.Should().Be("");
    }
}
