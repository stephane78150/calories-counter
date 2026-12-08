namespace CaloriesCounter.Data;

public enum Meal { Breakfast, Lunch, Dinner, Snack }

/// <summary>Quantity of a food taken at a meal. Nutritional values are copied when recorded.</summary>
public class Intake
{
    public int Id { get; set; }
    public DateOnly Date { get; set; }
    public Meal Meal { get; set; }
    public string Food { get; set; } = "";
    public string Unit { get; set; } = "";
    public decimal Quantity { get; set; }
    public decimal Calories { get; set; }
    public decimal Protein { get; set; }
    public decimal Carbs { get; set; }
    public decimal Fat { get; set; }
    public decimal Fiber { get; set; }
}

/// <summary>Activity and hunger note of a date.</summary>
public class Day
{
    public DateOnly Date { get; set; }
    public int SwimmingMinutes { get; set; }
    public int Steps { get; set; }
    public decimal ExerciseExpenditure { get; set; }
    public string HungerNote { get; set; } = "";
}
