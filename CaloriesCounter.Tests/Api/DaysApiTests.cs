using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;
using Microsoft.Extensions.DependencyInjection;

namespace CaloriesCounter.Tests.Api;

public class DaysApiTests
{
    private const string DefaultPassword = "local-test-only";
    private static readonly DateOnly Tuesday = new(2026, 12, 8);

    [Fact]
    public async Task A_recorded_day_is_returned_with_its_meals_totals_activity_and_hunger_note()
    {
        using var factory = new ApiFactory();
        var day = new Day(Tuesday);
        day.AddIntake(new Intake(Meal.Breakfast, "Œuf dur", Unit.Counted, new Quantity(2), new NutritionalValues(67, 6.8m, 0.3m, 4.3m, 0)));
        day.AddIntake(new Intake(Meal.Lunch, "Riz complet (sec)", Unit.Weighed, new Quantity(150), new NutritionalValues(350, 7, 71.4m, 2.8m, 5)));
        day.RecordActivity(new Activity(60, 10_000), 900);
        day.RecordHungerNote("Fringale à 17h");
        await Seed(factory, day);
        using var client = await SignedInClient(factory);

        var body = await GetDay(client, "2026-12-08");

        var meals = body.GetProperty("meals");
        meals.GetArrayLength().Should().Be(4);
        meals[0].GetProperty("meal").GetString().Should().Be("Breakfast");
        meals[0].GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(134);
        meals[0].GetProperty("intakes")[0].GetProperty("food").GetString().Should().Be("Œuf dur");
        meals[0].GetProperty("intakes")[0].GetProperty("unit").GetString().Should().Be("piece");
        meals[1].GetProperty("meal").GetString().Should().Be("Lunch");
        meals[1].GetProperty("intakes")[0].GetProperty("quantity").GetDecimal().Should().Be(150);
        meals[1].GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(525);
        body.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(659);
        body.GetProperty("activity").GetProperty("swimmingMinutes").GetInt32().Should().Be(60);
        body.GetProperty("activity").GetProperty("steps").GetInt32().Should().Be(10_000);
        body.GetProperty("exerciseExpenditure").GetDecimal().Should().Be(900);
        body.GetProperty("hungerNote").GetString().Should().Be("Fringale à 17h");
    }

    [Fact]
    public async Task A_date_with_nothing_recorded_returns_an_empty_day()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync("/api/days/2026-12-09");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("meals").EnumerateArray().Should().AllSatisfy(meal =>
            meal.GetProperty("intakes").GetArrayLength().Should().Be(0));
        body.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(0);
        body.GetProperty("hungerNote").GetString().Should().BeEmpty();
    }

    [Theory]
    [InlineData("8-12-2026")]
    [InlineData("2026-02-30")]
    [InlineData("demain")]
    public async Task A_badly_formed_date_is_rejected_with_400(string date)
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync($"/api/days/{date}");

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Without_a_session_a_day_is_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync("/api/days/2026-12-08");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static async Task Seed(ApiFactory factory, Day day)
    {
        using var scope = factory.Services.CreateScope();
        await scope.ServiceProvider.GetRequiredService<IDayRepository>().Save(day);
    }

    private static async Task<HttpClient> SignedInClient(ApiFactory factory)
    {
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/session", new { password = DefaultPassword });
        return client;
    }

    private static async Task<JsonElement> GetDay(HttpClient client, string date)
    {
        var response = await client.GetAsync($"/api/days/{date}");
        response.StatusCode.Should().Be(HttpStatusCode.OK);
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
