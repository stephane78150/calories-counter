using System.Reflection;
using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;
using CaloriesCounter.Services;

namespace CaloriesCounter.Tests.Services;

public class DayIntakeServiceTests
{
    private static readonly DateOnly Monday = new(2026, 12, 7);
    private static readonly Food Egg = new("Œuf", Unit.Counted, new Quantity(1), new NutritionalValues(75, 6.5m, 0.5m, 5, 0));

    private readonly IDayRepository days = Substitute.For<IDayRepository>();
    private readonly IFoodRepository foods = Substitute.For<IFoodRepository>();
    private readonly IReferenceRepository reference = Substitute.For<IReferenceRepository>();
    private readonly DayService service;

    public DayIntakeServiceTests()
    {
        reference.Rates().Returns(new ExerciseRates(500, 400));
        foods.ListAll().Returns([Egg]);
        foods.Find("Œuf").Returns(Egg);
        days.Find(Arg.Any<DateOnly>()).Returns(Task.FromResult<Day?>(null));
        service = new DayService(days, foods, reference);
    }

    private static Intake WithId(Intake intake, int id)
    {
        typeof(Intake).GetProperty(nameof(Intake.Id))!.GetSetMethod(nonPublic: true)!.Invoke(intake, [id]);
        return intake;
    }

    [Fact]
    public async Task Adding_an_intake_saves_it_with_the_values_of_its_quantity()
    {
        await service.AddIntake(Monday, Meal.Lunch, "Œuf", 2);

        await days.Received(1).Save(Arg.Is<Day>(d =>
            d.Intakes.Count == 1
            && d.Intakes[0].Meal == Meal.Lunch
            && d.Intakes[0].Name == "Œuf"
            && d.Intakes[0].Values == new NutritionalValues(150, 13m, 1m, 10m, 0)));
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10001)]
    public async Task A_quantity_outside_the_range_is_rejected_in_French_and_nothing_is_saved(decimal quantity)
    {
        var act = () => service.AddIntake(Monday, Meal.Lunch, "Œuf", quantity);

        await act.Should().ThrowAsync<InvalidValueException>()
            .WithMessage("La quantité doit être supérieure à 0 et au plus égale à 10000.");
        await days.DidNotReceive().Save(Arg.Any<Day>());
    }

    [Fact]
    public async Task A_food_that_is_not_in_the_list_is_rejected_and_nothing_is_saved()
    {
        var act = () => service.AddIntake(Monday, Meal.Lunch, "Inconnu", 1);

        await act.Should().ThrowAsync<InvalidValueException>();
        await days.DidNotReceive().Save(Arg.Any<Day>());
    }

    [Fact]
    public async Task Deleting_an_intake_saves_the_day_without_it()
    {
        var stored = new Day(Monday);
        stored.AddIntake(WithId(new Intake(Meal.Breakfast, "Œuf", Unit.Counted, new Quantity(1), new NutritionalValues(75, 6.5m, 0.5m, 5, 0)), 7));
        days.Find(Monday).Returns(Task.FromResult<Day?>(stored));

        await service.DeleteIntake(Monday, 7);

        await days.Received(1).Save(Arg.Is<Day>(d => d.Intakes.Count == 0));
    }

    [Fact]
    public async Task The_food_list_comes_from_the_food_repository()
    {
        (await service.Foods()).Should().ContainSingle().Which.Should().Be(Egg);
    }
}
