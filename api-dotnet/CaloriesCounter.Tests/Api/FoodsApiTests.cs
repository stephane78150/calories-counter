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

    [Fact]
    public async Task The_image_of_a_food_is_returned_as_SVG()
    {
        using var factory = new ApiFactory(
            foodsYaml: "- name: Fromage blanc 3 %\n  unit: g\n  image: bowl.svg\n",
            images: new() { ["bowl.svg"] = Svg });
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync($"/api/foods/{Uri.EscapeDataString("Fromage blanc 3 %")}/image");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("image/svg+xml");
        (await response.Content.ReadAsStringAsync()).Should().Be(Svg);
    }

    [Fact]
    public async Task The_image_of_a_food_with_a_slash_in_its_name_is_found()
    {
        using var factory = new ApiFactory(
            foodsYaml: "- name: Lait 1/2 écrémé\n  unit: g\n  image: milk.svg\n",
            images: new() { ["milk.svg"] = Svg });
        using var client = await SignedInClient(factory);

        var response = await client.GetAsync($"/api/foods/{Uri.EscapeDataString("Lait 1/2 écrémé")}/image");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
    }

    [Theory]
    [InlineData("Poire")]
    [InlineData("Pomme")]
    public async Task An_unknown_food_or_a_food_without_an_image_has_no_image_404(string name)
    {
        using var factory = new ApiFactory(foodsYaml: "- name: Pomme\n  unit: piece\n");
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
        using var factory = new ApiFactory(
            foodsYaml: "- name: Banane\n  unit: piece\n  image: banana.svg\n- name: Pomme\n  unit: piece\n",
            images: new() { ["banana.svg"] = Svg });
        using var client = await SignedInClient(factory);

        var foods = await client.GetFromJsonAsync<JsonElement>("/api/foods");

        foods.EnumerateArray().Select(f => (f.GetProperty("name").GetString(), f.GetProperty("hasImage").GetBoolean()))
            .Should().Equal(("Banane", true), ("Pomme", false));
    }

    private const string Svg = "<svg xmlns=\"http://www.w3.org/2000/svg\"/>";

    private static async Task<HttpClient> SignedInClient(ApiFactory factory)
    {
        var client = factory.CreateClient();
        await client.PostAsJsonAsync("/api/session", new { password = DefaultPassword });
        return client;
    }
}
