using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CaloriesCounter.Tests.Api;

public class HistoryApiTests
{
    private const string DefaultPassword = "local-test-only";

    [Fact]
    public async Task History_lists_the_recorded_days_newest_first_with_their_totals()
    {
        using var factory = new ApiFactory();
        var monday = new Day(new DateOnly(2026, 12, 7));
        monday.AddIntake(new Intake(Meal.Breakfast, "Œuf dur", Unit.Counted, new Quantity(2), new NutritionalValues(67, 6.8m, 0.3m, 4.3m, 0)));
        var wednesday = new Day(new DateOnly(2026, 12, 9));
        wednesday.RecordActivity(new Activity(60, 10_000), 900);
        wednesday.RecordHungerNote("Fringale à 17h");
        var tuesdayEmpty = new Day(new DateOnly(2026, 12, 8));
        await Seed(factory, monday, wednesday, tuesdayEmpty);
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync("/api/history");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var rows = (await response.Content.ReadFromJsonAsync<JsonElement>()).EnumerateArray()
            .Select(row => (
                Date: row.GetProperty("date").GetString(),
                Calories: row.GetProperty("calories").GetDecimal(),
                Expenditure: row.GetProperty("expenditure").GetDecimal(),
                Note: row.GetProperty("note").GetString()))
            .ToList();
        rows.Should().Equal(
            ("2026-12-09", 0m, 900m, "Fringale à 17h"),
            ("2026-12-07", 134m, 0m, ""));
    }

    [Fact]
    public async Task With_no_recorded_day_history_is_empty()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync("/api/history");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetArrayLength().Should().Be(0);
    }

    [Fact]
    public async Task Without_a_session_history_is_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        (await client.GetAsync("/api/history")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static async Task Seed(ApiFactory factory, params Day[] days)
    {
        using var scope = factory.Services.CreateScope();
        var repository = scope.ServiceProvider.GetRequiredService<IDayRepository>();
        foreach (var day in days)
        {
            await repository.Save(day);
        }
    }

    private static async Task<HttpClient> SignedInClient(ApiFactory factory)
    {
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/session", new { password = DefaultPassword });
        return client;
    }
}
