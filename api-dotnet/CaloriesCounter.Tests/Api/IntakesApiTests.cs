using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CaloriesCounter.Domain;
using CaloriesCounter.Repositories;
using Microsoft.AspNetCore.Mvc.Testing;
using Microsoft.EntityFrameworkCore;
using Microsoft.Extensions.DependencyInjection;

namespace CaloriesCounter.Tests.Api;

public class IntakesApiTests
{
    private const string DefaultPassword = "local-test-only";
    private const string Date = "2026-12-09";
    private const string QuantityMessage = "La quantité doit être supérieure à 0 et au plus égale à 10000.";

    [Fact]
    public async Task Adding_a_weighed_food_records_it_at_its_meal_with_its_values_and_updates_the_totals()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "Lunch", food = "Riz complet (sec)", quantity = 150 });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var lunch = body.GetProperty("meals")[1];
        lunch.GetProperty("meal").GetString().Should().Be("Lunch");
        lunch.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(525);
        var intake = lunch.GetProperty("intakes")[0];
        intake.GetProperty("food").GetString().Should().Be("Riz complet (sec)");
        intake.GetProperty("quantity").GetDecimal().Should().Be(150);
        intake.GetProperty("unit").GetString().Should().Be("g");
        body.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(525);
    }

    [Fact]
    public async Task Adding_a_volume_food_records_its_values_per_100_milliliters()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "Breakfast", food = "Lait demi-écrémé (mug)", quantity = 250 });

        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        var intake = body.GetProperty("meals")[0].GetProperty("intakes")[0];
        intake.GetProperty("unit").GetString().Should().Be("ml");
        intake.GetProperty("values").GetProperty("calories").GetDecimal().Should().Be(121);
        intake.GetProperty("values").GetProperty("protein").GetDecimal().Should().Be(8.7m);
    }

    [Fact]
    public async Task Changing_a_food_changes_the_totals_of_the_day_and_the_history()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);
        await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "Breakfast", food = "Œuf dur", quantity = 2 });

        await factory.ChangeDatabase(db => db.Foods.Where(f => f.Name == "Œuf dur")
            .ExecuteUpdateAsync(s => s.SetProperty(f => f.Values.Calories, 100m)));

        var day = await client.GetFromJsonAsync<JsonElement>($"/api/days/{Date}");
        var history = await client.GetFromJsonAsync<JsonElement>("/api/history");
        day.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(200);
        day.GetProperty("meals")[0].GetProperty("intakes")[0].GetProperty("values").GetProperty("calories").GetDecimal().Should().Be(200);
        history[0].GetProperty("calories").GetDecimal().Should().Be(200);
    }

    [Fact]
    public async Task An_off_list_intake_keeps_its_own_values_when_foods_change()
    {
        using var factory = new ApiFactory();
        using var scope = factory.Services.CreateScope();
        var cake = new Day(DateOnly.Parse(Date, System.Globalization.CultureInfo.InvariantCulture));
        cake.AddIntake(new Intake(Meal.Snack, "Part de gâteau", Unit.Counted, new Quantity(1), new NutritionalValues(250, 3, 30, 12, 1)));
        await scope.ServiceProvider.GetRequiredService<IDayRepository>().Save(cake);
        await factory.ChangeDatabase(db => db.Foods.ExecuteUpdateAsync(s => s.SetProperty(f => f.Values.Calories, 1m)));
        using var client = await SignedInClient(factory);

        var day = await client.GetFromJsonAsync<JsonElement>($"/api/days/{Date}");

        var intake = day.GetProperty("meals")[3].GetProperty("intakes")[0];
        intake.GetProperty("food").GetString().Should().Be("Part de gâteau");
        day.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(250);
    }

    [Fact]
    public async Task An_added_intake_is_still_there_when_the_day_is_read_again()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);
        await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "Breakfast", food = "Œuf dur", quantity = 2 });

        var body = await (await client.GetAsync($"/api/days/{Date}")).Content.ReadFromJsonAsync<JsonElement>();

        var breakfast = body.GetProperty("meals")[0];
        breakfast.GetProperty("intakes")[0].GetProperty("food").GetString().Should().Be("Œuf dur");
        breakfast.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(134);
    }

    [Fact]
    public async Task Deleting_an_intake_removes_it_and_updates_the_totals()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);
        var added = await (await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "Breakfast", food = "Œuf dur", quantity = 2 }))
            .Content.ReadFromJsonAsync<JsonElement>();
        var intakeId = added.GetProperty("meals")[0].GetProperty("intakes")[0].GetProperty("id").GetInt32();

        var response = await client.DeleteAsync($"/api/days/{Date}/intakes/{intakeId}");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var body = await response.Content.ReadFromJsonAsync<JsonElement>();
        body.GetProperty("meals")[0].GetProperty("intakes").GetArrayLength().Should().Be(0);
        body.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(0);
        var reloaded = await (await client.GetAsync($"/api/days/{Date}")).Content.ReadFromJsonAsync<JsonElement>();
        reloaded.GetProperty("meals")[0].GetProperty("intakes").GetArrayLength().Should().Be(0);
    }

    [Theory]
    [InlineData(0)]
    [InlineData(10001)]
    public async Task A_rejected_quantity_is_answered_with_its_French_message_and_nothing_is_saved(decimal quantity)
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "Lunch", food = "Riz complet (sec)", quantity });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString().Should().Be(QuantityMessage);
        var day = await (await client.GetAsync($"/api/days/{Date}")).Content.ReadFromJsonAsync<JsonElement>();
        day.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(0);
    }

    [Fact]
    public async Task An_unknown_food_is_rejected_with_400_and_its_French_message()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "Lunch", food = "Biscuit inconnu", quantity = 1 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString()
            .Should().Be("Choisissez un aliment dans la liste.");
    }

    [Fact]
    public async Task An_unknown_meal_is_rejected_with_400()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "brunch", food = "Œuf dur", quantity = 1 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString()
            .Should().Be("Choisissez un repas dans la liste.");
    }

    [Fact]
    public async Task A_missing_field_is_rejected_with_400()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "Lunch", food = "Œuf dur" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString()
            .Should().Be("Renseignez le repas, l'aliment et la quantité.");
    }

    [Fact]
    public async Task A_badly_formed_date_is_rejected_with_400_when_adding_an_intake()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync("/api/days/8-12-2026/intakes", new { meal = "Lunch", food = "Œuf dur", quantity = 1 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Adding_and_deleting_without_a_session_are_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var add = await client.PostAsJsonAsync($"/api/days/{Date}/intakes", new { meal = "Lunch", food = "Œuf dur", quantity = 1 });
        var delete = await client.DeleteAsync($"/api/days/{Date}/intakes/1");

        add.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        delete.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static async Task<HttpClient> SignedInClient(ApiFactory factory)
    {
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/session", new { password = DefaultPassword });
        return client;
    }
}
