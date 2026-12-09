using System.Net;
using System.Net.Http.Json;
using Microsoft.AspNetCore.Mvc.Testing;

namespace CaloriesCounter.Tests.Api;

public class SessionApiTests
{
    private const string DefaultPassword = "local-test-only";

    [Fact]
    public async Task Signing_in_with_the_default_password_sets_an_HttpOnly_SameSite_Strict_session_cookie()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();

        var response = await SignIn(client, DefaultPassword);

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
        var cookie = response.Headers.GetValues("Set-Cookie").Single();
        cookie.Should().ContainEquivalentOf("httponly");
        cookie.Should().ContainEquivalentOf("samesite=strict");
    }

    [Fact]
    public async Task A_wrong_password_is_refused_with_401_and_no_session_is_created()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();

        var response = await SignIn(client, "not-the-password");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        response.Headers.Contains("Set-Cookie").Should().BeFalse();
        (await client.GetAsync("/api/session")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task A_custom_password_replaces_the_default_one()
    {
        using var factory = new ApiFactory(password: "a-custom-password");
        using var client = factory.CreateClient();

        (await SignIn(client, DefaultPassword)).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
        (await SignIn(client, "a-custom-password")).StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Without_a_session_am_I_signed_in_answers_401_and_does_not_redirect()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient(new WebApplicationFactoryClientOptions { AllowAutoRedirect = false });

        var response = await client.GetAsync("/api/session");

        response.StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    [Fact]
    public async Task Once_signed_in_am_I_signed_in_answers_204()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();
        await SignIn(client, DefaultPassword);

        var response = await client.GetAsync("/api/session");

        response.StatusCode.Should().Be(HttpStatusCode.NoContent);
    }

    [Fact]
    public async Task Signing_out_ends_the_session()
    {
        using var factory = new ApiFactory();
        using var client = factory.CreateClient();
        await SignIn(client, DefaultPassword);

        var signOut = await client.DeleteAsync("/api/session");

        signOut.StatusCode.Should().Be(HttpStatusCode.NoContent);
        (await client.GetAsync("/api/session")).StatusCode.Should().Be(HttpStatusCode.Unauthorized);
    }

    private static Task<HttpResponseMessage> SignIn(HttpClient client, string password) =>
        client.PostAsJsonAsync("/api/session", new { password });
}
