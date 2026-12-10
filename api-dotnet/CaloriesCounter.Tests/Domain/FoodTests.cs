using CaloriesCounter.Domain;

namespace CaloriesCounter.Tests.Domain;

public class FoodTests
{
    private static readonly NutritionalValues Values = new(75, 6.5m, 0.5m, 5, 0);

    [Fact]
    public void A_valid_food_keeps_its_fields()
    {
        var food = new Food("Œuf", Unit.Counted, new Quantity(1), Values);

        food.Name.Should().Be("Œuf");
        food.Unit.Should().Be(Unit.Counted);
        food.DefaultQuantity.Should().Be(new Quantity(1));
        food.Values.Should().Be(Values);
        food.HasImage.Should().BeFalse();
    }

    [Fact]
    public void The_name_is_trimmed()
    {
        new Food("  Œuf ", Unit.Counted, new Quantity(1), Values).Name.Should().Be("Œuf");
    }

    [Theory]
    [InlineData("")]
    [InlineData("   ")]
    public void A_blank_name_is_rejected_in_French(string name)
    {
        var act = () => new Food(name, Unit.Counted, new Quantity(1), Values);

        act.Should().Throw<InvalidValueException>().WithMessage("Le nom de l'aliment est obligatoire.");
    }

    [Fact]
    public void A_name_longer_than_100_characters_is_rejected_in_French()
    {
        var act = () => new Food(new string('a', 101), Unit.Counted, new Quantity(1), Values);

        act.Should().Throw<InvalidValueException>().WithMessage("Le nom de l'aliment ne peut pas dépasser 100 caractères.");
    }

    [Theory]
    [InlineData(-1, 0, 0, 0, 0)]
    [InlineData(0, -0.1, 0, 0, 0)]
    [InlineData(0, 0, 10001, 0, 0)]
    [InlineData(0, 0, 0, -5, 0)]
    [InlineData(0, 0, 0, 0, 10001)]
    public void Values_outside_0_to_10000_are_rejected_in_French(decimal calories, decimal protein, decimal carbs, decimal fat, decimal fiber)
    {
        var act = () => new Food("Œuf", Unit.Counted, new Quantity(1), new NutritionalValues(calories, protein, carbs, fat, fiber));

        act.Should().Throw<InvalidValueException>()
            .WithMessage("Les valeurs nutritionnelles doivent être comprises entre 0 et 10000.");
    }

    [Fact]
    public void Revising_a_food_replaces_its_default_quantity_and_values_and_validates_them()
    {
        var food = new Food("Œuf", Unit.Counted, new Quantity(1), Values);

        food.Revise(new Quantity(2), new NutritionalValues(80, 7, 1, 6, 0));

        food.DefaultQuantity.Should().Be(new Quantity(2));
        food.Values.Should().Be(new NutritionalValues(80, 7, 1, 6, 0));
        var act = () => food.Revise(new Quantity(2), new NutritionalValues(-1, 0, 0, 0, 0));
        act.Should().Throw<InvalidValueException>();
        food.Values.Calories.Should().Be(80);
    }
}
