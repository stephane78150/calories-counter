using CaloriesCounter.Domain;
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
    public readonly record struct FoodView(
        string Name, string Unit, decimal DefaultQuantity, decimal Calories, decimal Protein, decimal Carbs, decimal Fat, decimal Fiber, bool HasImage)
    {
        public static FoodView From(Food food) => new(
            food.Name, food.Unit.Symbol, food.DefaultQuantity.Value,
            food.Values.Calories, food.Values.Protein, food.Values.Carbs, food.Values.Fat, food.Values.Fiber, food.HasImage);
    }

    /// <summary>The body of a food to add: its name, unit, default quantity and nutritional values.</summary>
    public readonly record struct FoodRequest(
        string? Name, string? Unit, decimal? DefaultQuantity, decimal? Calories, decimal? Protein, decimal? Carbs, decimal? Fat, decimal? Fiber);

    [HttpGet]
    public async Task<IActionResult> ListFoods() =>
        Ok((await days.Foods()).Select(FoodView.From));

    [HttpPost]
    public async Task<IActionResult> AddFood([FromBody] FoodRequest request)
    {
        if (request.Name is null || request.Unit is null || request.DefaultQuantity is null
            || request.Calories is null || request.Protein is null || request.Carbs is null || request.Fat is null || request.Fiber is null)
        {
            return BadRequest(new ErrorBody("Renseignez le nom, l'unité, la quantité par défaut et les valeurs nutritionnelles."));
        }

        var food = await days.AddFood(request.Name, request.Unit, request.DefaultQuantity.Value, ValuesOf(request.Calories.Value, request.Protein.Value, request.Carbs.Value, request.Fat.Value, request.Fiber.Value));
        return Ok(FoodView.From(food));
    }

    /// <summary>The body of a food to edit: its default quantity and nutritional values. Its name and unit do not change.</summary>
    public readonly record struct FoodEditRequest(
        decimal? DefaultQuantity, decimal? Calories, decimal? Protein, decimal? Carbs, decimal? Fat, decimal? Fiber);

    /// <summary>Edits a food: its intakes are kept, and the days and the history show the new values at once.</summary>
    [HttpPut("{name}")]
    public async Task<IActionResult> EditFood(string name, [FromBody] FoodEditRequest request)
    {
        if (request.DefaultQuantity is null || request.Calories is null || request.Protein is null
            || request.Carbs is null || request.Fat is null || request.Fiber is null)
        {
            return BadRequest(new ErrorBody("Renseignez la quantité par défaut et les valeurs nutritionnelles."));
        }

        var food = await days.ReviseFood(FoodName(name), request.DefaultQuantity.Value,
            ValuesOf(request.Calories.Value, request.Protein.Value, request.Carbs.Value, request.Fat.Value, request.Fiber.Value));
        return food is null ? NotFound() : Ok(FoodView.From(food));
    }

    /// <summary>Deletes a food and its intakes: the totals of the days and the history no longer count them.</summary>
    [HttpDelete("{name}")]
    public async Task<IActionResult> DeleteFood(string name) =>
        await days.DeleteFood(FoodName(name)) ? NoContent() : NotFound();

    private static NutritionalValues ValuesOf(decimal calories, decimal protein, decimal carbs, decimal fat, decimal fiber) =>
        new(calories, protein, carbs, fat, fiber);

    // Routing decodes every escape of a path segment except the slash, which a food name may hold.
    private static string FoodName(string segment) => segment.Replace("%2F", "/", StringComparison.OrdinalIgnoreCase);

    /// <summary>The illustration of a food (ADR 0011).</summary>
    [HttpGet("{name}/image")]
    public async Task<IActionResult> GetFoodImage(string name)
    {
        var path = await days.FoodImagePath(FoodName(name));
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
