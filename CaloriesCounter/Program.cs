using System.Diagnostics;
using System.Globalization;
using CaloriesCounter.Components;
using CaloriesCounter.Data;
using CaloriesCounter.Repositories;
using CaloriesCounter.Services;
using Microsoft.EntityFrameworkCore;

CultureInfo.DefaultThreadCurrentCulture = CultureInfo.DefaultThreadCurrentUICulture = new CultureInfo("fr-FR");

var builder = WebApplication.CreateBuilder(args);

builder.Services.AddRazorComponents()
    .AddInteractiveServerComponents();
builder.Services.AddDbContextFactory<AppDbContext>(options =>
    options.UseSqlServer(builder.Configuration.GetConnectionString("Journal")));
builder.Services.AddSingleton<IReferenceRepository>(new ReferenceRepository(builder.Environment.ContentRootPath));
builder.Services.AddScoped<IDayRepository, DayRepository>();
builder.Services.AddScoped<DayService>();
builder.Services.AddScoped<HistoryService>();

var app = builder.Build();

// Creates the database on first launch.
using (var db = app.Services.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContext())
{
    db.Database.EnsureCreated();
}

if (!app.Environment.IsDevelopment())
{
    app.UseExceptionHandler("/Error", createScopeForErrors: true);
}
app.UseStatusCodePagesWithReExecute("/not-found", createScopeForStatusCodePages: true);

app.UseAntiforgery();

app.MapStaticAssets();
app.MapRazorComponents<App>()
    .AddInteractiveServerRenderMode();

// Used by start.cmd.
if (args.Contains("--open"))
{
    app.Lifetime.ApplicationStarted.Register(() =>
        Process.Start(new ProcessStartInfo(app.Urls.First()) { UseShellExecute = true }));
}

app.Run();
