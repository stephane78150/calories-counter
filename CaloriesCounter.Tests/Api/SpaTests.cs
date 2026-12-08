using System.Net;

namespace CaloriesCounter.Tests.Api;

/// <summary>
/// The application serves the React app (ADR 0009): every address that is not an API address answers its index.html,
/// so reloads and deep links work, while an unknown API address is a plain 404.
/// </summary>
public class SpaTests
{
    [Theory]
    [InlineData("/")]
    [InlineData("/sign-in")]
    [InlineData("/day")]
    [InlineData("/day/2026-12-08")]
    [InlineData("/history")]
    public async Task A_page_address_answers_the_React_app_so_that_reloads_and_deep_links_work(string address)
    {
        using var factory = new ApiFactory(withReactApp: true);
        using var client = factory.CreateClient();

        var response = await client.GetAsync(address);

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        response.Content.Headers.ContentType!.MediaType.Should().Be("text/html");
        (await response.Content.ReadAsStringAsync()).Should().Contain("<title>Compteur de calories</title>");
    }

    [Fact]
    public async Task A_file_of_the_React_app_is_served_as_it_is()
    {
        using var factory = new ApiFactory(withReactApp: true);
        using var client = factory.CreateClient();

        var response = await client.GetAsync("/assets/app.js");

        response.StatusCode.Should().Be(HttpStatusCode.OK);
        (await response.Content.ReadAsStringAsync()).Should().Be("console.log('app');");
    }

    [Theory]
    [InlineData("/api")]
    [InlineData("/api/unknown")]
    [InlineData("/api/days")]
    public async Task An_unknown_API_address_answers_404_and_not_the_React_app(string address)
    {
        using var factory = new ApiFactory(withReactApp: true);
        using var client = factory.CreateClient(new Microsoft.AspNetCore.Mvc.Testing.WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync(address);

        response.StatusCode.Should().Be(HttpStatusCode.NotFound);
        (await response.Content.ReadAsStringAsync()).Should().NotContain("<title>Compteur de calories</title>");
    }
}
