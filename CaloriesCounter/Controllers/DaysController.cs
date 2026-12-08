using System.Globalization;
using CaloriesCounter.Domain;
using CaloriesCounter.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaloriesCounter.Controllers;

/// <summary>
/// Days and their intakes. The controllers only check the shape of the input (ADR 0003); the day rules stay in the
/// domain and the service. Every endpoint requires a session (ADR 0004).
/// </summary>
[ApiController]
[Route("api/days")]
public class DaysController(DayService days) : ControllerBase
{
    /// <summary>The body of an intake to add: the meal name, the food name and the quantity.</summary>
    public record IntakeRequest(string? Meal, string? Food, decimal? Quantity);

    [HttpGet("{date}")]
    public async Task<IActionResult> GetDay(string date)
    {
        if (!TryParseDate(date, out var parsed))
        {
            return BadDate();
        }

        return Ok(DayView.From(await days.GetDay(parsed)));
    }

    [HttpPost("{date}/intakes")]
    public async Task<IActionResult> AddIntake(string date, [FromBody] IntakeRequest request)
    {
        if (!TryParseDate(date, out var parsed))
        {
            return BadDate();
        }

        if (request.Meal is null || request.Food is null || request.Quantity is null)
        {
            return BadRequest(new ErrorBody("Renseignez le repas, l'aliment et la quantité."));
        }

        if (!Enum.GetNames<Meal>().Contains(request.Meal))
        {
            return BadRequest(new ErrorBody("Choisissez un repas dans la liste."));
        }

        var day = await days.AddIntake(parsed, Enum.Parse<Meal>(request.Meal), request.Food, request.Quantity.Value);
        return Ok(DayView.From(day));
    }

    [HttpDelete("{date}/intakes/{intakeId:int}")]
    public async Task<IActionResult> DeleteIntake(string date, int intakeId)
    {
        if (!TryParseDate(date, out var parsed))
        {
            return BadDate();
        }

        return Ok(DayView.From(await days.DeleteIntake(parsed, intakeId)));
    }

    private static bool TryParseDate(string date, out DateOnly parsed) =>
        DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out parsed);

    private BadRequestObjectResult BadDate() =>
        BadRequest(new ErrorBody("La date doit être au format aaaa-mm-jj."));
}
