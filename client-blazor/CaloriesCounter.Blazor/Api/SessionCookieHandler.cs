using Microsoft.AspNetCore.Components.Authorization;

namespace CaloriesCounter.Blazor.Api;

/// <summary>
/// Attaches the API's session cookie to every call to the API (ADR 0021). The cookie is held, encrypted, in the claims
/// of the front's own session cookie, which the circuit reads through its authentication state.
/// </summary>
public sealed class SessionCookieHandler(AuthenticationStateProvider authentication) : DelegatingHandler
{
    /// <summary>The claim of the front's session in which the API's cookie is kept.</summary>
    public const string ClaimType = "api-session";

    protected override async Task<HttpResponseMessage> SendAsync(HttpRequestMessage request, CancellationToken cancellationToken)
    {
        if (!request.Headers.Contains("Cookie"))
        {
            // The session cookie of the API does not change during a circuit: a change of user ends the circuit, so no subscription is needed.
#pragma warning disable BL0013
            var state = await authentication.GetAuthenticationStateAsync();
#pragma warning restore BL0013
            if (state.User.FindFirst(ClaimType)?.Value is { } cookie)
            {
                request.Headers.Add("Cookie", cookie);
            }
        }

        return await base.SendAsync(request, cancellationToken);
    }
}
