using System.Net;
using System.Net.Http.Json;
using System.Text.Json;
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
    public async Task Without_a_session_the_foods_are_refused_with_401()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        (await client.GetAsync("/api/foods")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task A_broken_foods_file_is_answered_with_its_French_message()
    {
        using var factory = new ApiFactory(foodsYaml: "- name: Pomme\n  unit: kg\n");
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync("/api/foods");

        response.StatusCode.Should().Be(HttpStatusCode.InternalServerError);
        (await response.Content.ReadFromJsonAsync<JsonElement>()).GetProperty("message").GetString()
            .Should().Be("foods.yaml : « Pomme » doit avoir un champ \"name\" renseigné et un champ \"unit\" valant \"g\" ou \"piece\".");
    }

    private static async Task<HttpClient> SignedInClient(ApiFactory factory)
    {
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/session", new { password = DefaultPassword });
        return client;
    }
}
