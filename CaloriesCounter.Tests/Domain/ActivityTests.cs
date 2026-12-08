using CaloriesCounter.Domain;

namespace CaloriesCounter.Tests.Domain;

public class ActivityTests
{
    [Theory]
    [InlineData(0, 0)]
    [InlineData(1440, 200_000)]
    public void Values_at_the_limits_are_accepted(int swimmingMinutes, int steps)
    {
        var activity = new Activity(swimmingMinutes, steps);

        activity.SwimmingMinutes.Should().Be(swimmingMinutes);
        activity.Steps.Should().Be(steps);
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(1441)]
    public void Swimming_minutes_out_of_range_are_rejected_in_French(int swimmingMinutes)
    {
        var act = () => new Activity(swimmingMinutes, 0);

        act.Should().Throw<InvalidValueException>()
            .WithMessage("Les minutes de natation doivent être comprises entre 0 et 1440.");
    }

    [Theory]
    [InlineData(-1)]
    [InlineData(200_001)]
    public void Steps_out_of_range_are_rejected_in_French(int steps)
    {
        var act = () => new Activity(0, steps);

        act.Should().Throw<InvalidValueException>()
            .WithMessage("Le nombre de pas doit être compris entre 0 et 200000.");
    }
}
