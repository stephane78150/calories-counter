using Microsoft.Playwright;

namespace CaloriesCounter.Blazor.Tests.Support;

/// <summary>What a scenario works with: the browser page, the address of the front and the fake API behind it.</summary>
public sealed class Scenario
{
    public IBrowserContext Context { get; set; } = default!;

    public IPage Page { get; set; } = default!;

    public string BaseUrl { get; set; } = "";

    public FakeApi Api { get; set; } = default!;

    /// <summary>The message of the last confirmation dialog the page asked.</summary>
    public string? Confirmation { get; set; }
}
