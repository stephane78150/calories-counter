using System.Security.Claims;
using CaloriesCounter.Blazor.Api;
using CaloriesCounter.Blazor.Components;
using Microsoft.AspNetCore.Authentication;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Components.Authorization;

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();

// The front's own session (ADR 0021): a cookie that holds, encrypted, the session cookie the API gave at sign in.
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "CaloriesCounter.Blazor.Session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        // A visitor without a session is sent to the sign-in page (always the Journée page after it: no return address).
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.Redirect("/sign-in");
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
builder.Services.AddCascadingAuthenticationState();

// The API is called by this server, never by the browser: no CORS. Its address comes from configuration.
var apiBaseAddress = new Uri(builder.Configuration["Api:BaseAddress"] ?? "http://localhost:5053");
var apiConnections = new SocketsHttpHandler();
builder.Services.AddScoped(services =>
{
    var handler = new SessionCookieHandler(services.GetRequiredService<AuthenticationStateProvider>()) { InnerHandler = apiConnections };
    return new ApiClient(new HttpClient(handler, disposeHandler: false) { BaseAddress = apiBaseAddress });
});

var app = builder.Build();

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}

app.UseAuthentication();
app.UseAuthorization();
app.UseAntiforgery();

app.MapStaticAssets();

// Ends the API session, then the front's. The front's cookie is SameSite=Strict, so another site cannot post here with it.
app.MapPost("/sign-out", async (HttpContext context, ApiClient api) =>
{
    if (context.User.FindFirst(SessionCookieHandler.ClaimType)?.Value is { } sessionCookie)
    {
        try
        {
            await api.SignOutAsync(sessionCookie);
        }
        catch (HttpRequestException)
        {
            // The API cannot be reached: the front's session ends all the same.
        }
    }

    await context.SignOutAsync();
    return Results.Redirect("/sign-in");
}).DisableAntiforgery();

// Where a 401 from the API sends the user: the front's session ends too, then the sign-in page shows.
app.MapGet("/session-expired", async (HttpContext context) =>
{
    await context.SignOutAsync();
    return Results.Redirect("/sign-in");
});

app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

app.Run();

public partial class Program { }
