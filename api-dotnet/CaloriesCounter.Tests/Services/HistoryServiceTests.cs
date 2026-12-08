using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;
using CaloriesCounter.Services;

namespace CaloriesCounter.Tests.Services;

public class HistoryServiceTests
{
    private static readonly DateOnly Monday = new(2026, 12, 7);
    private static readonly DateOnly Tuesday = new(2026, 12, 8);
    private static readonly DateOnly Wednesday = new(2026, 12, 9);
    private static readonly DateOnly Thursday = new(2026, 12, 10);

    private readonly IDayRepository days = Substitute.For<IDayRepository>();
    private readonly HistoryService service;

    public HistoryServiceTests()
    {
        service = new HistoryService(days);
    }

    private static Intake WithId(Intake intake, int id)
    {
        typeof(Intake).GetProperty(nameof(Intake.Id))!.GetSetMethod(nonPublic: true)!.Invoke(intake, [id]);
        return intake;
    }

    [Fact]
    public async Task Only_recorded_days_appear_newest_first_with_their_totals()
    {
        var egg = new NutritionalValues(75, 6.5m, 0.5m, 5, 0);
        var monday = new Day(Monday);
        monday.AddIntake(new Intake(Meal.Breakfast, "Œuf", Unit.Counted, new Quantity(2), egg));

        var tuesday = new Day(Tuesday);

        var wednesday = new Day(Wednesday);
        wednesday.RecordActivity(new Activity(60, 10_000), 900);
        wednesday.RecordHungerNote("Fringale à 17h");

        var thursday = new Day(Thursday);
        thursday.AddIntake(WithId(new Intake(Meal.Lunch, "Œuf", Unit.Counted, new Quantity(1), egg), 9));
        thursday.RemoveIntake(9);

        days.ListAll().Returns([monday, tuesday, wednesday, thursday]);

        var rows = await service.Rows();

        rows.Should().Equal(
            new HistoryRow(Wednesday, 0, 900, "Fringale à 17h"),
            new HistoryRow(Monday, 150, 0, ""));
    }

    [Fact]
    public async Task With_nothing_recorded_there_are_no_rows()
    {
        days.ListAll().Returns([new Day(Monday)]);

        (await service.Rows()).Should().BeEmpty();
    }
}
