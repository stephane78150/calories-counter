using CaloriesCounter.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CaloriesCounter.Tests.Api;

/// <summary>
/// Runs the whole application in memory. The database is a throwaway one, created for this factory
/// and deleted when it is disposed, so the application's own database is never touched.
/// </summary>
public class ApiFactory(string? password = null) : WebApplicationFactory<Program>
{
    private readonly string connectionString =
        $"Server=(localdb)\\MSSQLLocalDB;Database=CaloriesCounter_Tests_{Guid.NewGuid():N};Trusted_Connection=True";

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var settings = new Dictionary<string, string?> { ["ConnectionStrings:Journal"] = connectionString };
        if (password is not null)
        {
            settings["CALORIES_COUNTER_PASSWORD"] = password;
        }
        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(settings));
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connectionString).Options;
            using var db = new AppDbContext(options);
            db.Database.EnsureDeleted();
        }
    }
}
