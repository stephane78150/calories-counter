using CaloriesCounter.Data;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;

namespace CaloriesCounter.Tests.Api;

/// <summary>
/// Runs the whole application in memory. The database is a throwaway one, created for this factory
/// and deleted when it is disposed, so the application's own database is never touched.
/// When <paramref name="foodsYaml"/> or <paramref name="ratesYaml"/> is given, the application reads that content
/// instead of its own file, from a throwaway folder that is deleted with the factory.
/// </summary>
public class ApiFactory(string? password = null, string? foodsYaml = null, string? ratesYaml = null) : WebApplicationFactory<Program>
{
    private readonly string connectionString =
        $"Server=(localdb)\\MSSQLLocalDB;Database=CaloriesCounter_Tests_{Guid.NewGuid():N};Trusted_Connection=True";

    private readonly string? referenceFolder = foodsYaml is null && ratesYaml is null
        ? null
        : CreateReferenceFolder(foodsYaml, ratesYaml);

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

    // The files that are not replaced are copied from the shipped ones.
    private static string CreateReferenceFolder(string? foodsYaml, string? ratesYaml)
    {
        var folder = Directory.CreateTempSubdirectory("calories-reference").FullName;
        CopyOrWrite("foods.yaml", foodsYaml, folder);
        CopyOrWrite("exercise_rates.yaml", ratesYaml, folder);
        return folder;
    }

    private static void CopyOrWrite(string file, string? content, string folder)
    {
        var target = Path.Combine(folder, file);
        if (content is null)
        {
            File.Copy(Path.Combine(AppContext.BaseDirectory, file), target);
        }
        else
        {
            File.WriteAllText(target, content);
        }
    }
}
