using System.Globalization;
using CaloriesCounter.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaloriesCounter.Controllers;

/// <summary>
/// Days. The controller only checks the shape of the input (ADR 0003); the day rules stay in the domain and the service.
/// Every endpoint requires a session (ADR 0004).
/// </summary>
[ApiController]
[Route("api/days")]
public class DaysController(DayService days) : ControllerBase
{
    [HttpGet("{date}")]
    public async Task<IActionResult> GetDay(string date)
    {
        if (!DateOnly.TryParseExact(date, "yyyy-MM-dd", CultureInfo.InvariantCulture, DateTimeStyles.None, out var parsed))
        {
            return BadRequest();
        }

        return Ok(DayView.From(await days.GetDay(parsed)));
    }
}
