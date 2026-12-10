using CaloriesCounter.Blazor.Api;
using Microsoft.AspNetCore.Components;

namespace CaloriesCounter.Blazor.Components;

/// <summary>
/// The base of every page that calls the API. It turns a refusal into the French message to show, and sends the user
/// back to the sign-in page when the API no longer accepts the session.
/// </summary>
public abstract class ApiComponent : ComponentBase
{
    [Inject] protected ApiClient Api { get; set; } = default!;

    [Inject] protected NavigationManager Navigation { get; set; } = default!;

    /// <summary>Runs a call to the API. Answers whether it succeeded; a failure is passed, as its message, to <paramref name="fail"/>.</summary>
    protected async Task<bool> TryAsync(Func<Task> call, Action<string>? fail = null)
    {
        try
        {
            await call();
            return true;
        }
        catch (ApiException e) when (e.Unauthorized)
        {
            Navigation.NavigateTo("/session-expired", forceLoad: true);
        }
        catch (ApiException e)
        {
            fail?.Invoke(e.Message);
        }
        catch (HttpRequestException)
        {
            fail?.Invoke("Une erreur est survenue.");
        }

        return false;
    }
}
