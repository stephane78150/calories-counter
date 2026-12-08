using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.Extensions.DependencyInjection;

namespace CaloriesCounter.Tests.Api;

public class ActivityApiTests
{
    private const string DefaultPassword = "local-test-only";
    private const string Date = "2026-12-09";

    [Fact]
    public async Task Recording_an_activity_answers_the_day_with_its_exercise_expenditure()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PutAsJsonAsync($"/api/days/{Date}/activity", new { swimmingMinutes = 60, steps = 10000 });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("activity").GetProperty("swimmingMinutes").GetInt32().Should().Be(60);
        body.GetProperty("activity").GetProperty("steps").GetInt32().Should().Be(10000);
        body.GetProperty("exerciseExpenditure").GetDecimal().Should().Be(900);
    }

    [Theory]
    [InlineData(1441, 0, "Les minutes de natation doivent être comprises entre 0 et 1440.")]
    [InlineData(0, 200001, "Le nombre de pas doit être compris entre 0 et 200000.")]
    public async Task A_rejected_activity_is_answered_with_its_French_message_and_nothing_is_saved(int minutes, int steps, string message)
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PutAsJsonAsync($"/api/days/{Date}/activity", new { swimmingMinutes = minutes, steps });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString().Should().Be(message);
        var day = await GetDay(client);
        day.GetProperty("exerciseExpenditure").GetDecimal().Should().Be(0);
    }

    [Fact]
    public async Task An_activity_with_a_missing_field_is_rejected_with_400()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PutAsJsonAsync($"/api/days/{Date}/activity", new { swimmingMinutes = 60 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString()
            .Should().Be("Renseignez les minutes de natation et le nombre de pas.");
    }

    [Fact]
    public async Task A_broken_rates_file_is_answered_with_its_French_message_and_nothing_is_saved()
    {
        using var factory = new ApiFactory(ratesYaml: "- 1\n- 2\n");
        using var client = await SignedInClient(factory);

        var response = await client.PutAsJsonAsync($"/api/days/{Date}/activity", new { swimmingMinutes = 60, steps = 10000 });

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString()
            .Should().StartWith("exercise_rates.yaml est");
        var day = await GetDay(client);
        day.GetProperty("activity").GetProperty("swimmingMinutes").GetInt32().Should().Be(0);
    }

    [Fact]
    public async Task A_hunger_note_is_saved_and_read_back_with_the_day()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PutAsJsonAsync($"/api/days/{Date}/hunger-note", new { note = "Fringale à 17h" });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await GetDay(client)).GetProperty("hungerNote").GetString().Should().Be("Fringale à 17h");
    }

    [Fact]
    public async Task Saving_the_hunger_note_keeps_the_stored_activity_and_does_not_read_the_rates()
    {
        using var factory = new ApiFactory(ratesYaml: "- 1\n- 2\n");
        var recorded = new Day(DateOnly.Parse(Date, System.Globalization.CultureInfo.InvariantCulture));
        recorded.RecordActivity(new Activity(60, 10_000), 900);
        using (var scope = factory.Services.CreateScope())
        {
            await scope.ServiceProvider.GetRequiredService<IDayRepository>().Save(recorded);
        }
        using var client = await SignedInClient(factory);

        var response = await client.PutAsJsonAsync($"/api/days/{Date}/hunger-note", new { note = "Fringale à 17h" });

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var day = await GetDay(client);
        day.GetProperty("activity").GetProperty("swimmingMinutes").GetInt32().Should().Be(60);
        day.GetProperty("exerciseExpenditure").GetDecimal().Should().Be(900);
        day.GetProperty("hungerNote").GetString().Should().Be("Fringale à 17h");
    }

    [Fact]
    public async Task A_hunger_note_longer_than_1000_characters_is_rejected_with_400()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PutAsJsonAsync($"/api/days/{Date}/hunger-note", new { note = new string('a', 1001) });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString()
            .Should().Be("La note de faim ne peut pas dépasser 1000 caractères.");
    }

    [Fact]
    public async Task A_hunger_note_without_a_note_field_is_rejected_with_400()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PutAsJsonAsync($"/api/days/{Date}/hunger-note", new { });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString()
            .Should().Be("Renseignez la note de faim.");
    }

    [Fact]
    public async Task Recording_the_activity_or_the_note_without_a_session_is_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var activity = await client.PutAsJsonAsync($"/api/days/{Date}/activity", new { swimmingMinutes = 60, steps = 10000 });
        var note = await client.PutAsJsonAsync($"/api/days/{Date}/hunger-note", new { note = "Fringale" });

        activity.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        note.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static async Task<HttpClient> SignedInClient(ApiFactory factory)
    {
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/session", new { password = DefaultPassword });
        return client;
    }

    private static async Task<JsonElement> GetDay(HttpClient client)
    {
        var response = await client.GetAsync($"/api/days/{Date}");
        return await response.Content.ReadFromJsonAsync<JsonElement>();
    }
}
