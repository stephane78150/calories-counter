using System.Diagnostics;
using System.Globalization;
using CaloriesCounter.Controllers;
using CaloriesCounter.Data;
using CaloriesCounter.Repositories;
using CaloriesCounter.Services;
using Microsoft.AspNetCore.Authentication.Cookies;
using Microsoft.AspNetCore.Authorization;
using Microsoft.AspNetCore.Http;
using Microsoft.AspNetCore.Mvc.Authorization;
using Microsoft.EntityFrameworkCore;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("fr-FR");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Journal")));
builder.Services.AddSingleton<IReferenceRepository>(new ReferenceRepository(builder.Environment.ContentRootPath));
builder.Services.AddScoped<IDayRepository, DayRepository>();
builder.Services.AddScoped<IFoodRepository, FoodRepository>();
builder.Services.AddScoped<DayService>();
builder.Services.AddScoped<HistoryService>();
builder.Services.AddSingleton<SessionService>();

// The API answers 401 instead of redirecting to a sign-in page (ADR 0004).
builder.Services.AddAuthentication(CookieAuthenticationDefaults.AuthenticationScheme)
    .AddCookie(options =>
    {
        options.Cookie.Name = "CaloriesCounter.Session";
        options.Cookie.HttpOnly = true;
        options.Cookie.SameSite = SameSiteMode.Strict;
        options.Events.OnRedirectToLogin = context =>
        {
            context.Response.StatusCode = StatusCodes.Status401Unauthorized;
            return Task.CompletedTask;
        };
        options.Events.OnRedirectToAccessDenied = context =>
        {
            context.Response.StatusCode = StatusCodes.Status403Forbidden;
            return Task.CompletedTask;
        };
    });
builder.Services.AddAuthorization();
// Controllers require a session by default; only the ones marked [AllowAnonymous] are open.
builder.Services.AddControllers(options =>
{
    options.Filters.Add(new AuthorizeFilter());
    options.Filters.Add<ApiErrorFilter>();
});

var app = builder.Build();

// Creates the database on first launch and applies the pending migrations (ADR 0017).
using (var db = app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext())
{
    db.Database.Migrate();
}

// The React app, built into wwwroot (ADR 0009). Its files are served before routing, as they are: they are public.
app.UseDefaultFiles();
app.UseStaticFiles();

app.UseAuthentication();
app.UseAuthorization();

app.MapControllers();

// Every page address answers the React app, so that reloads and deep links work (ADR 0009). It is an address
// without a dot and outside the API: a file address (with a dot) is left to the static files, and an unknown
// API address keeps its 404.
app.MapFallbackToFile("{*path:regex(^(?!api(/|$))[^.]*$)}", "index.html");

// Used by start.cmd.
if (args.Contains("--open"))
{
    app.Lifetime.ApplicationStarted.Register(() =>
        Process.Start(new ProcessStartInfo(app.Urls.First()) { UseShellExecute = true }));
}

app.Run();

public partial class Program { }
