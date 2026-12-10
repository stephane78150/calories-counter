using Microsoft.AspNetCore.Mvc.Testing;

namespace CaloriesCounter.Blazor.Tests.Support;

/// <summary>
/// The Blazor front, started by the tests on a real port so that a browser can open it. Its API is the fake one
/// (ADR 0021): the front is configured with the address of WireMock, as it would be with the address of the real API.
/// </summary>
public sealed class BlazorApp(string apiAddress) : WebApplicationFactory<Program>
{
    protected override void ConfigureWebHost(Microsoft.AspNetCore.Hosting.IWebHostBuilder builder)
    {
        builder.UseSetting("Api:BaseAddress", apiAddress);
    }
}
