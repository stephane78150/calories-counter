using CaloriesCounter.Services;
using Microsoft.AspNetCore.Mvc;

namespace CaloriesCounter.Controllers;

/// <summary>The History rows, newest first. Requires a session (ADR 0004).</summary>
[ApiController]
[Route("api/history")]
public class HistoryController(HistoryService history) : ControllerBase
{
    [HttpGet]
    public async Task<IActionResult> ListRows() => Ok(await history.Rows());
}
