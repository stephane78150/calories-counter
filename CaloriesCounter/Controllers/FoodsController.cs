using CaloriesCounter.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaloriesCounter.Controllers;

/// <summary>The reference foods a meal can take, by name. Requires a session (ADR 0004).</summary>
[ApiController]
[Route("api/foods")]
public class FoodsController(DayService days) : ControllerBase
{
    /// <summary>A food as the SPA lists it: its name, and its unit ("g" for grams, "piece" for whole units).</summary>
    public record FoodView(string Name, string Unit);

    [HttpGet]
    public IActionResult ListFoods() =>
        Ok(days.Foods().Select(food => new FoodView(food.Name, food.Unit)));
}
