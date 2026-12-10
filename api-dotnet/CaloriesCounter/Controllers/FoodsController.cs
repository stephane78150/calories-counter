using CaloriesCounter.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaloriesCounter.Controllers;

/// <summary>The reference foods a meal can take, by name. Requires a session (ADR 0004).</summary>
[ApiController]
[Route("api/foods")]
public class FoodsController(DayService days) : ControllerBase
{
    /// <summary>
    /// A food as the SPA lists it: its name, its unit ("g" for grams, "ml" for milliliters, "piece" for whole units), its default quantity, and whether
    /// it has an image to ask for.
    /// </summary>
    public readonly record struct FoodView(string Name, string Unit, decimal DefaultQuantity, bool HasImage);

    [HttpGet]
    public async Task<IActionResult> ListFoods() =>
        Ok((await days.Foods()).Select(food => new FoodView(food.Name, food.Unit.Symbol, food.DefaultQuantity.Value, food.HasImage)));

    /// <summary>The illustration of a food (ADR 0011).</summary>
    [HttpGet("{name}/image")]
    public async Task<IActionResult> GetFoodImage(string name)
    {
        // Routing decodes every escape of a path segment except the slash, which a food name may hold.
        var path = await days.FoodImagePath(name.Replace("%2F", "/", StringComparison.OrdinalIgnoreCase));
        if (path is null)
        {
            return NotFound();
        }

        // The browser asks again each time, so a changed image shows on the next page load. The bytes are sent
        // without a date: a file swapped for an older one would otherwise be answered "not modified".
        Response.Headers.CacheControl = "no-cache";
        return File(System.IO.File.ReadAllBytes(path), "image/svg+xml");
    }
}
