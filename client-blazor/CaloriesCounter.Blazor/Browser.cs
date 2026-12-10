using Microsoft.JSInterop;

namespace CaloriesCounter.Blazor;

/// <summary>
/// What the pages ask of the browser: today's date, a confirmation and the theme. Today is the date on the user's computer,
/// as in the React app, not the server's: the user's day may not be the server's.
/// </summary>
public sealed class Browser(IJSRuntime js) : IAsyncDisposable
{
    private IJSObjectReference? module;

    /// <summary>Today's date on the user's computer, as yyyy-mm-dd.</summary>
    public async Task<string> TodayAsync() => await (await Module()).InvokeAsync<string>("today");

    /// <summary>Asks the user to confirm with the browser's own dialog. Answers whether they accepted.</summary>
    public async Task<bool> ConfirmAsync(string message) => await (await Module()).InvokeAsync<bool>("confirmation", message);

    /// <summary>The theme in use: "light" or "dark".</summary>
    public async Task<string> ThemeAsync() => await (await Module()).InvokeAsync<string>("theme");

    /// <summary>Switches to the other theme and answers it.</summary>
    public async Task<string> ToggleThemeAsync() => await (await Module()).InvokeAsync<string>("toggleTheme");

    private async Task<IJSObjectReference> Module() => module ??= await js.InvokeAsync<IJSObjectReference>("import", "/browser.js");

    public async ValueTask DisposeAsync()
    {
        if (module is not null)
        {
            try
            {
                await module.DisposeAsync();
            }
            catch (JSDisconnectedException)
            {
                // The circuit is gone: there is nothing left to release.
            }
        }
    }
}
