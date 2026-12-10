using CaloriesCounter.Domain;

namespace CaloriesCounter.Tests.Domain;

public class QuantityTests
{
    [Theory]
    [InlineData(0.1)]
    [InlineData(10000)]
    public void Values_above_0_and_up_to_10000_are_accepted(decimal value)
    {
        new Quantity(value).Value.Should().Be(value);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(-1)]
    [InlineData(10000.5)]
    public void Values_outside_that_range_are_rejected_in_French(decimal value)
    {
        var act = () => new Quantity(value);

        act.Should().Throw<InvalidValueException>()
            .WithMessage("La quantité doit être supérieure à 0 et au plus égale à 10000.");
    }
}

public class UnitTests
{
    [Fact]
    public void The_stored_symbols_map_to_the_units()
    {
        Unit.Parse("g").Should().Be(Unit.Weighed);
        Unit.Parse("piece").Should().Be(Unit.Counted);
        Unit.Parse("ml").Should().Be(Unit.Volume);
    }

    [Fact]
    public void An_unknown_symbol_is_rejected()
    {
        var act = () => Unit.Parse("kg");

        act.Should().Throw<InvalidValueException>();
    }

    [Fact]
    public void A_weighed_food_scales_per_100_grams()
    {
        Unit.Weighed.FactorFor(new Quantity(150)).Should().Be(1.5m);
    }

    [Fact]
    public void A_volume_food_scales_per_100_milliliters()
    {
        Unit.Volume.FactorFor(new Quantity(250)).Should().Be(2.5m);
    }

    [Fact]
    public void A_counted_food_scales_per_piece()
    {
        Unit.Counted.FactorFor(new Quantity(2)).Should().Be(2m);
    }
}

public class NutritionalValuesTests
{
    private static readonly NutritionalValues Egg = new(75, 6.5m, 0.5m, 5, 0);

    [Fact]
    public void Scaling_multiplies_every_value()
    {
        Egg.Scale(2).Should().Be(new NutritionalValues(150, 13m, 1m, 10m, 0));
    }

    [Fact]
    public void Adding_sums_every_value()
    {
        Egg.Add(Egg).Should().Be(new NutritionalValues(150, 13m, 1m, 10m, 0));
    }

    [Fact]
    public void Zero_is_the_neutral_element_of_the_sum()
    {
        Egg.Add(NutritionalValues.Zero).Should().Be(Egg);
    }
}
