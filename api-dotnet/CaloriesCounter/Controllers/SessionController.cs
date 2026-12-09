using System.Security.Claims;
using CaloriesCounter.Services;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Mvc;

namespace CaloriesCounter.Controllers;

/// <summary>
/// Sign in, sign out and "am I signed in". Every other controller requires a session (ADR 0004).
/// </summary>
[ApiController]
[Route("api/session")]
public class SessionController(SessionService sessions) : ControllerBase
{
    public record SignInRequest(string? Password);

    [HttpPost]
    [AllowAnonymous]
    public async Task<IActionResult> SignIn([FromBody] SignInRequest request)
    {
        if (request.Password is null || !sessions.IsCorrectPassword(request.Password))
        {
            return Unauthorized();
        }

        var identity = new ClaimsIdentity([new Claim(ClaimTypes.Name, "owner")], CookieAuthenticationDefaults.AuthenticationScheme);
        await HttpContext.SignInAsync(CookieAuthenticationDefaults.AuthenticationScheme, new ClaimsPrincipal(identity));
        return NoContent();
    }

    [HttpDelete]
    public async Task<IActionResult> SignOut()
    {
        await HttpContext.SignOutAsync(CookieAuthenticationDefaults.AuthenticationScheme);
        return NoContent();
    }

    [HttpGet]
    public IActionResult GetSession() => NoContent();
}
