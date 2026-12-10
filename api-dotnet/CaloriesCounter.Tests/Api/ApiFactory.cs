using CaloriesCounter.Data;
using CaloriesCounter.Domain;
using Microsoft.AspNetCore.Hosting;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Data.SqlClient;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.Configuration;
using Microsoft.Extensions.DependencyInjection;

namespace CaloriesCounter.Tests.Api;

/// <summary>
/// Runs the whole application in memory. The database is a throwaway one, created for this factory
/// and deleted when it is disposed, so the application's own database is never touched.
/// When <paramref name="ratesYaml"/> is given, the application reads that content instead of its own file. When <paramref name="images"/> is given (file name to content), the application's images
/// folder holds those files instead of the shipped illustrations. When <paramref name="withReactApp"/> is set, the application serves a stand-in React app
/// (a wwwroot folder with an index.html). All use a throwaway content folder, deleted with the factory.
/// </summary>
public class ApiFactory(string? password = null, string? ratesYaml = null, bool withReactApp = false,
    Dictionary<string, string>? images = null) : WebApplicationFactory<Program>
{
    private readonly string connectionString = CreateConnectionString();

    private readonly string? contentFolder = ratesYaml is null && !withReactApp && images is null
        ? null
        : CreateContentFolder(ratesYaml, withReactApp, images);

    protected override void ConfigureWebHost(IWebHostBuilder builder)
    {
        var settings = new Dictionary<string, string?> { ["ConnectionStrings:Journal"] = connectionString };
        if (password is not null)
        {
            settings["CALORIES_COUNTER_PASSWORD"] = password;
        }
        builder.ConfigureAppConfiguration(config => config.AddInMemoryCollection(settings));
        if (contentFolder is not null)
        {
            builder.UseContentRoot(contentFolder);
            if (withReactApp)
            {
                builder.UseWebRoot(Path.Combine(contentFolder, "wwwroot"));
            }
        }
    }

    /// <summary>Runs a change on the application's database, as another program or an old version would.</summary>
    public async Task ChangeDatabase(Func<AppDbContext, Task> change)
    {
        await using var db = await Services.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContextAsync();
        await change(db);
    }

    /// <summary>Adds a food to the application's database, next to the seeded ones.</summary>
    public async Task AddFood(Food food)
    {
        await using var db = await Services.GetRequiredService<IDbContextFactory<AppDbContext>>().CreateDbContextAsync();
        db.Foods.Add(food);
        await db.SaveChangesAsync();
    }

    protected override void Dispose(bool disposing)
    {
        base.Dispose(disposing);
        if (disposing)
        {
            var options = new DbContextOptionsBuilder<AppDbContext>().UseSqlServer(connectionString).Options;
            using var db = new AppDbContext(options);
            db.Database.EnsureDeleted();
            if (contentFolder is not null && Directory.Exists(contentFolder))
            {
                Directory.Delete(contentFolder, recursive: true);
            }
        }
    }

    // The reference files that are not replaced are copied from the shipped ones.
    private static string CreateContentFolder(string? ratesYaml, bool withReactApp, Dictionary<string, string>? images)
    {
        var folder = Directory.CreateTempSubdirectory("calories-content").FullName;
        CopyOrWrite("exercise_rates.yaml", ratesYaml, folder);
        CopyOrWriteImages(images, folder);
        if (withReactApp)
        {
            var wwwroot = Directory.CreateDirectory(Path.Combine(folder, "wwwroot")).FullName;
            Directory.CreateDirectory(Path.Combine(wwwroot, "assets"));
            File.WriteAllText(Path.Combine(wwwroot, "index.html"), "<!doctype html><title>Compteur de calories</title>");
            File.WriteAllText(Path.Combine(wwwroot, "assets", "app.js"), "console.log('app');");
        }
        return folder;
    }

    private static void CopyOrWriteImages(Dictionary<string, string>? images, string folder)
    {
        var target = Directory.CreateDirectory(Path.Combine(folder, "images")).FullName;
        if (images is null)
        {
            foreach (var shipped in Directory.GetFiles(Path.Combine(AppContext.BaseDirectory, "images")))
            {
                File.Copy(shipped, Path.Combine(target, Path.GetFileName(shipped)));
            }
            return;
        }
        foreach (var (file, content) in images)
        {
            File.WriteAllText(Path.Combine(target, file), content);
        }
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

    private static string CreateConnectionString()
    {
        var configuredConnectionString = Environment.GetEnvironmentVariable("ConnectionStrings__Journal")
            ?? @"Server=(localdb)\MSSQLLocalDB;Database=CaloriesCounter;Trusted_Connection=True";
        var connectionString = new SqlConnectionStringBuilder(configuredConnectionString)
        {
            InitialCatalog = $"CaloriesCounter_Tests_{Guid.NewGuid():N}"
        };
        return connectionString.ConnectionString;
    }
}
