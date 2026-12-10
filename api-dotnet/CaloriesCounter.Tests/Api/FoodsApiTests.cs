using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
using CaloriesCounter.Domain;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CaloriesCounter.Tests.Api;

public class FoodsApiTests
{
    private const string DefaultPassword = "local-test-only";

    [Fact]
    public async Task The_foods_are_listed_by_name_with_their_unit()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync("/api/foods");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var foods = await response.Content.ReadFromJsonAsync<JsonElement>();
        var food = foods.EnumerateArray().Select(f => (Name: f.GetProperty("name").GetString(), Unit: f.GetProperty("unit").GetString()));
        food.Should().Contain(("Œuf dur", "piece"));
        food.Should().Contain(("Riz complet (sec)", "g"));
    }

    [Fact]
    public async Task Every_food_has_a_default_quantity_and_the_mug_of_milk_is_counted_in_milliliters()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var foods = (await client.GetFromJsonAsync<JsonElement>("/api/foods")).EnumerateArray().ToList();

        JsonElement Food(string name) => foods.Single(f => f.GetProperty("name").GetString() == name);
        Food("Lait demi-écrémé (mug)").GetProperty("unit").GetString().Should().Be("ml");
        Food("Lait demi-écrémé (mug)").GetProperty("defaultQuantity").GetDecimal().Should().Be(250);
        Food("Riz complet (sec)").GetProperty("defaultQuantity").GetDecimal().Should().Be(100);
        Food("Œuf dur").GetProperty("defaultQuantity").GetDecimal().Should().Be(1);
    }

    [Fact]
    public async Task The_list_carries_the_nutritional_values_of_each_food()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var foods = (await client.GetFromJsonAsync<JsonElement>("/api/foods")).EnumerateArray().ToList();

        var egg = foods.Single(f => f.GetProperty("name").GetString() == "Œuf dur");
        (egg.GetProperty("calories").GetDecimal(), egg.GetProperty("protein").GetDecimal(), egg.GetProperty("carbs").GetDecimal(),
            egg.GetProperty("fat").GetDecimal(), egg.GetProperty("fiber").GetDecimal()).Should().Be((67, 6.8m, 0.3m, 4.3m, 0));
    }

    [Fact]
    public async Task A_food_is_added_to_the_list_and_can_be_recorded_in_a_day()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync("/api/foods", NewFood("Skyr nature"));

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var added = await response.Content.ReadFromJsonAsync<JsonElement>();
        added.GetProperty("name").GetString().Should().Be("Skyr nature");
        added.GetProperty("hasImage").GetBoolean().Should().BeFalse();
        var foods = (await client.GetFromJsonAsync<JsonElement>("/api/foods")).EnumerateArray().Select(f => f.GetProperty("name").GetString());
        foods.Should().Contain("Skyr nature");
        var intake = await client.PostAsJsonAsync("/api/days/2026-12-09/intakes", new { meal = "Snack", food = "Skyr nature", quantity = 200 });
        (await intake.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(120);
    }

    [Theory]
    [InlineData("skyr nature")]
    [InlineData("Œuf dur")]
    public async Task A_duplicate_name_is_refused_with_a_French_message(string name)
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);
        await client.PostAsJsonAsync("/api/foods", NewFood("Skyr nature"));

        var response = await client.PostAsJsonAsync("/api/foods", NewFood(name));

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString().Should().Be("Un aliment porte déjà ce nom.");
    }

    [Theory]
    [InlineData("", "g", 100, 60, "Le nom de l'aliment est obligatoire.")]
    [InlineData("Skyr", "kg", 100, 60, "Unité inconnue : « kg ».")]
    [InlineData("Skyr", "g", 0, 60, "La quantité doit être supérieure à 0 et au plus égale à 10000.")]
    [InlineData("Skyr", "g", 100, -1, "Les valeurs nutritionnelles doivent être comprises entre 0 et 10000.")]
    public async Task An_invalid_food_is_refused_with_its_French_message_and_not_added(string name, string unit, decimal quantity, decimal calories, string message)
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync("/api/foods", new { name, unit, defaultQuantity = quantity, calories, protein = 0, carbs = 0, fat = 0, fiber = 0 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString().Should().Be(message);
        (await client.GetFromJsonAsync<JsonElement>("/api/foods")).GetArrayLength().Should().Be(24);
    }

    [Fact]
    public async Task A_food_with_a_missing_field_is_refused_with_400()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PostAsJsonAsync("/api/foods", new { name = "Skyr", unit = "g" });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Editing_a_food_keeps_its_intakes_and_changes_the_totals_of_the_day_and_the_history()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);
        await client.PostAsJsonAsync("/api/days/2026-12-09/intakes", new { meal = "Breakfast", food = "Œuf dur", quantity = 2 });

        var response = await client.PutAsJsonAsync($"/api/foods/{Uri.EscapeDataString("Œuf dur")}",
            new { defaultQuantity = 2, calories = 80, protein = 7, carbs = 1, fat = 5, fiber = 0 });

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        var edited = await response.Content.ReadFromJsonAsync<JsonElement>();
        edited.GetProperty("calories").GetDecimal().Should().Be(80);
        edited.GetProperty("defaultQuantity").GetDecimal().Should().Be(2);
        edited.GetProperty("unit").GetString().Should().Be("piece");
        var day = await client.GetFromJsonAsync<JsonElement>("/api/days/2026-12-09");
        day.GetProperty("meals")[0].GetProperty("intakes").GetArrayLength().Should().Be(1);
        day.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(160);
        (await client.GetFromJsonAsync<JsonElement>("/api/history"))[0].GetProperty("calories").GetDecimal().Should().Be(160);
        (await client.GetFromJsonAsync<JsonElement>("/api/foods")).EnumerateArray()
            .Single(f => f.GetProperty("name").GetString() == "Œuf dur").GetProperty("protein").GetDecimal().Should().Be(7);
    }

    [Theory]
    [InlineData(0, 80, "La quantité doit être supérieure à 0 et au plus égale à 10000.")]
    [InlineData(1, -1, "Les valeurs nutritionnelles doivent être comprises entre 0 et 10000.")]
    public async Task An_invalid_edit_is_refused_with_its_French_message_and_changes_nothing(decimal quantity, decimal calories, string message)
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var response = await client.PutAsJsonAsync($"/api/foods/{Uri.EscapeDataString("Œuf dur")}",
            new { defaultQuantity = quantity, calories, protein = 0, carbs = 0, fat = 0, fiber = 0 });

        response.StatusCode.Should().Be(HttpStatusCode.BadRequest);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString().Should().Be(message);
        (await client.GetFromJsonAsync<JsonElement>("/api/foods")).EnumerateArray()
            .Single(f => f.GetProperty("name").GetString() == "Œuf dur").GetProperty("calories").GetDecimal().Should().Be(67);
    }

    [Fact]
    public async Task Editing_an_unknown_food_is_a_404_and_a_missing_field_a_400()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var unknown = await client.PutAsJsonAsync("/api/foods/Inconnu", new { defaultQuantity = 1, calories = 1, protein = 0, carbs = 0, fat = 0, fiber = 0 });
        var missing = await client.PutAsJsonAsync($"/api/foods/{Uri.EscapeDataString("Œuf dur")}", new { calories = 1 });

        unknown.StatusCode.Should().Be(HttpStatusCode.NotFound);
        missing.StatusCode.Should().Be(HttpStatusCode.BadRequest);
    }

    [Fact]
    public async Task Without_a_session_editing_a_food_is_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        (await client.PutAsJsonAsync("/api/foods/Banane", new { calories = 1 })).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Deleting_a_food_removes_it_and_its_intakes_from_the_days_and_the_history()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);
        await client.PostAsJsonAsync("/api/days/2026-12-09/intakes", new { meal = "Breakfast", food = "Œuf dur", quantity = 2 });
        await client.PostAsJsonAsync("/api/days/2026-12-09/intakes", new { meal = "Lunch", food = "Riz complet (sec)", quantity = 100 });

        var response = await client.DeleteAsync($"/api/foods/{Uri.EscapeDataString("Œuf dur")}");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var foods = (await client.GetFromJsonAsync<JsonElement>("/api/foods")).EnumerateArray().Select(f => f.GetProperty("name").GetString());
        foods.Should().NotContain("Œuf dur");
        var day = await client.GetFromJsonAsync<JsonElement>("/api/days/2026-12-09");
        day.GetProperty("meals")[0].GetProperty("intakes").GetArrayLength().Should().Be(0);
        day.GetProperty("total").GetProperty("calories").GetDecimal().Should().Be(350);
        (await client.GetFromJsonAsync<JsonElement>("/api/history"))[0].GetProperty("calories").GetDecimal().Should().Be(350);
    }

    [Fact]
    public async Task Deleting_the_only_food_of_a_day_removes_the_day_from_the_history()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);
        await client.PostAsJsonAsync("/api/days/2026-12-09/intakes", new { meal = "Breakfast", food = "Œuf dur", quantity = 2 });

        await client.DeleteAsync($"/api/foods/{Uri.EscapeDataString("Œuf dur")}");

        (await client.GetFromJsonAsync<JsonElement>("/api/history")).GetArrayLength().Should().Be(0);
    }

    [Fact]
    public async Task Deleting_an_unknown_food_is_a_404()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        (await client.DeleteAsync("/api/foods/Inconnu")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Without_a_session_deleting_a_food_is_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        (await client.DeleteAsync("/api/foods/Banane")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Without_a_session_adding_a_food_is_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        (await client.PostAsJsonAsync("/api/foods", NewFood("Skyr"))).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Without_a_session_the_foods_are_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        (await client.GetAsync("/api/foods")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task The_shipped_foods_are_seeded_with_an_existing_image_each()
    {
        using var factory = new ApiFactory();
        using var client = await SignedInClient(factory);

        var foods = (await client.GetFromJsonAsync<JsonElement>("/api/foods")).EnumerateArray().ToList();

        foods.Should().HaveCount(24);
        foods.Should().AllSatisfy(food => food.GetProperty("hasImage").GetBoolean().Should().BeTrue());
        foreach (var food in foods)
        {
            var image = await client.GetAsync($"/api/foods/{Uri.EscapeDataString(food.GetProperty("name").GetString()!)}/image");
            image.StatusCode.Should().Be(HttpStatusCode.OK, food.GetProperty("name").GetString());
        }
    }

    [Fact]
    public async Task The_image_of_a_food_is_returned_as_SVG()
    {
        using var factory = new ApiFactory(images: new() { ["bowl.svg"] = Svg });
        await factory.AddFood(new Food("Skyr 3 %", Unit.Weighed, new Quantity(100), NutritionalValues.Zero, "bowl.svg"));
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync($"/api/foods/{Uri.EscapeDataString("Skyr 3 %")}/image");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("image/svg+xml");
        (await response.Content.ReadAsStringAsync()).Should().Be(Svg);
    }

    [Fact]
    public async Task The_image_of_a_food_with_a_slash_in_its_name_is_found()
    {
        using var factory = new ApiFactory(images: new() { ["milk.svg"] = Svg });
        await factory.AddFood(new Food("Lait 1/2 écrémé", Unit.Weighed, new Quantity(100), NutritionalValues.Zero, "milk.svg"));
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync($"/api/foods/{Uri.EscapeDataString("Lait 1/2 écrémé")}/image");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("Poire")]
    [InlineData("Pomme")]
    public async Task An_unknown_food_or_a_food_without_an_image_has_no_image_404(string name)
    {
        using var factory = new ApiFactory();
        await factory.AddFood(new Food("Pomme", Unit.Counted, new Quantity(1), NutritionalValues.Zero));
        using var client = await SignedInClient(factory);

        (await client.GetAsync($"/api/foods/{name}/image")).StatusCode.Should().Be(HttpStatusCode.NotFound);
    }

    [Fact]
    public async Task Without_a_session_the_image_of_a_food_is_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        (await client.GetAsync("/api/foods/Banane/image")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task The_list_tells_whether_each_food_has_an_image()
    {
        using var factory = new ApiFactory();
        await factory.AddFood(new Food("Pomme", Unit.Counted, new Quantity(1), NutritionalValues.Zero));
        using var client = await SignedInClient(factory);

        var foods = await client.GetFromJsonAsync<JsonElement>("/api/foods");

        var hasImage = foods.EnumerateArray().Select(f => (f.GetProperty("name").GetString(), f.GetProperty("hasImage").GetBoolean())).ToList();
        hasImage.Should().Contain(("Banane", true)).And.Contain(("Pomme", false));
    }

    private static object NewFood(string name) =>
        new { name, unit = "g", defaultQuantity = 150, calories = 60, protein = 11, carbs = 4, fat = 0.2m, fiber = 0 };

    private const string Svg = "<svg xmlns=\"http://www.w3.org/2000/svg\"/>";

    private static async Task<HttpClient> SignedInClient(ApiFactory factory)
    {
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/session", new { password = DefaultPassword });
        return client;
    }
}
