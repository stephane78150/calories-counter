using CaloriesCounter.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CaloriesCounter.Tests.Api;

/// <summary>
/// Runs the whole application in memory. The database is a throwaway one, created for this factory
/// and deleted when it is disposed, so the application's own database is never touched.
/// When <paramref name="foodsYaml"/> is given, the application reads that foods file instead of its own,
/// from a throwaway folder that is deleted with the factory.
/// </summary>
public class ApiFactory(string? password = null, string? foodsYaml = null) : WebApplicationFactory<Program>
{
    private readonly string connectionString =
        $"Server=(localdb)\\MSSQLLocalDB;Database=CaloriesCounter_Tests_{Guid.NewGuid():N};Trusted_Connection=True";

    private readonly string? referenceFolder = foodsYaml is null ? null : CreateReferenceFolder(foodsYaml);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var settings = new Dictionary<string, string?> { ["ConnectionStrings:Journal"] = connectionString };
        if (password is not null)
        {
            settings["CALORIES_COUNTER_PASSWORD"] = password;
        }
        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(settings));
        if (referenceFolder is not null)
        {
            builder.UseContentRoot(referenceFolder);
        }
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connectionString).Options;
            using var db = new AppDbContext(options);
            db.Database.EnsureDeleted();
            if (referenceFolder is not null && Directory.Exists(referenceFolder))
            {
                Directory.Delete(referenceFolder, recursive: true);
            }
        }
    }

    // The exercise rates are copied from the shipped files; only the foods file is replaced.
    private static string CreateReferenceFolder(string foodsYaml)
    {
        var folder = Directory.CreateTempSubdirectory("calories-reference").FullName;
        File.Copy(Path.Combine(AppContext.BaseDirectory, "exercise_rates.yaml"), Path.Combine(folder, "exercise_rates.yaml"));
        File.WriteAllText(Path.Combine(folder, "foods.yaml"), foodsYaml);
        return folder;
    }
}
