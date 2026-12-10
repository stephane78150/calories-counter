using System.Net;
using System.Net.Http.Json;

namespace CaloriesCounter.Blazor.Api;

/// <summary>A request the API refused, or a session it no longer accepts. The message is the French text to show (ADR 0008).</summary>
public sealed class ApiException(string message, bool unauthorized = false) : Exception(message)
{
    /// <summary>The API answered 401: the session is over, and the user goes back to the sign-in page.</summary>
    public bool Unauthorized { get; } = unauthorized;
}

/// <summary>
/// The calls to the web API, made by the Blazor server (ADR 0021). The browser never talks to the API: the session
/// cookie of the API is attached by <see cref="SessionCookieHandler"/>.
/// </summary>
public sealed class ApiClient(HttpClient http)
{
    /// <summary>The name of the cookie in which the API keeps its session (ADR 0004).</summary>
    public const string SessionCookieName = "CaloriesCounter.Session";

    /// <summary>
    /// Signs in to the API. Answers the API's session cookie as « name=value », or null when the password is refused.
    /// </summary>
    public async Task<string?> SignInAsync(string password)
    {
        using var response = await http.PostAsJsonAsync("api/session", new { password });
        if (!response.IsSuccessStatusCode)
        {
            return null;
        }

        return response.Headers.TryGetValues("Set-Cookie", out var cookies)
            ? cookies.Select(cookie => cookie.Split(';')[0]).FirstOrDefault(cookie => cookie.StartsWith(SessionCookieName + "=", StringComparison.Ordinal))
            : null;
    }

    /// <summary>Asks the API whether the session is still valid. Throws an unauthorized <see cref="ApiException"/> when it is not.</summary>
    public async Task CheckSessionAsync()
    {
        using var response = await http.GetAsync("api/session");
        await EnsureAsync(response);
    }

    /// <summary>Ends the API session held in <paramref name="sessionCookie"/>. An already expired session is not an error.</summary>
    public async Task SignOutAsync(string sessionCookie)
    {
        using var request = new HttpRequestMessage(HttpMethod.Delete, "api/session");
        request.Headers.Add("Cookie", sessionCookie);
        using var _ = await http.SendAsync(request);
    }

    /// <summary>The Day of a date (yyyy-mm-dd). A date with nothing recorded comes back empty.</summary>
    public async Task<DayView> GetDayAsync(string date) => await GetAsync<DayView>($"api/days/{date}");

    /// <summary>The recorded days, newest first.</summary>
    public async Task<IReadOnlyList<HistoryRow>> GetHistoryAsync() => await GetAsync<List<HistoryRow>>("api/history");

    /// <summary>The reference foods, by name.</summary>
    public async Task<IReadOnlyList<FoodView>> GetFoodsAsync() => await GetAsync<List<FoodView>>("api/foods");

    /// <summary>
    /// The illustration of a food, with its content type, or null when it has none. The session cookie is given
    /// by the caller: this is called outside a circuit, where the front's session is not available as a user.
    /// </summary>
    public async Task<(byte[] Content, string ContentType)?> GetFoodImageAsync(string name, string sessionCookie)
    {
        using var request = new HttpRequestMessage(HttpMethod.Get, $"api/foods/{Uri.EscapeDataString(name)}/image");
        request.Headers.Add("Cookie", sessionCookie);
        using var response = await http.SendAsync(request);
        if (response.StatusCode == HttpStatusCode.NotFound)
        {
            return null;
        }

        await EnsureAsync(response);
        return (await response.Content.ReadAsByteArrayAsync(), response.Content.Headers.ContentType?.MediaType ?? "image/svg+xml");
    }

    /// <summary>Records an intake on a date and answers the Day with its new totals. A null quantity is refused by the API.</summary>
    public async Task<DayView> AddIntakeAsync(string date, string meal, string food, decimal? quantity)
    {
        using var response = await http.PostAsJsonAsync($"api/days/{date}/intakes", new { meal, food, quantity });
        await EnsureAsync(response);
        return (await response.Content.ReadFromJsonAsync<DayView>())!;
    }

    /// <summary>Deletes an intake of a date and answers the Day with its new totals.</summary>
    public async Task<DayView> DeleteIntakeAsync(string date, int intakeId)
    {
        using var response = await http.DeleteAsync($"api/days/{date}/intakes/{intakeId}");
        await EnsureAsync(response);
        return (await response.Content.ReadFromJsonAsync<DayView>())!;
    }

    /// <summary>Records the activity of a date (null for a field left empty) and answers the Day with its new expenditure.</summary>
    public async Task<DayView> RecordActivityAsync(string date, decimal? swimmingMinutes, decimal? steps)
    {
        using var response = await http.PutAsJsonAsync($"api/days/{date}/activity", new { swimmingMinutes, steps });
        await EnsureAsync(response);
        return (await response.Content.ReadFromJsonAsync<DayView>())!;
    }

    /// <summary>Records the hunger note of a date. It never changes the activity of the day.</summary>
    public async Task RecordHungerNoteAsync(string date, string note)
    {
        using var response = await http.PutAsJsonAsync($"api/days/{date}/hunger-note", new { note });
        await EnsureAsync(response);
    }

    /// <summary>Adds a Food to the reference list and answers it.</summary>
    public async Task<FoodView> AddFoodAsync(FoodInput input)
    {
        using var response = await http.PostAsJsonAsync("api/foods", input);
        await EnsureAsync(response);
        return (await response.Content.ReadFromJsonAsync<FoodView>())!;
    }

    /// <summary>Changes the default quantity and the values of a Food (its name and unit stay) and answers it.</summary>
    public async Task<FoodView> EditFoodAsync(string name, FoodInput input)
    {
        using var response = await http.PutAsJsonAsync($"api/foods/{Uri.EscapeDataString(name)}",
            new { input.DefaultQuantity, input.Calories, input.Protein, input.Carbs, input.Fat, input.Fiber });
        await EnsureAsync(response);
        return (await response.Content.ReadFromJsonAsync<FoodView>())!;
    }

    /// <summary>Deletes a Food and, with it, its Intakes.</summary>
    public async Task DeleteFoodAsync(string name)
    {
        using var response = await http.DeleteAsync($"api/foods/{Uri.EscapeDataString(name)}");
        await EnsureAsync(response);
    }

    private async Task<T> GetAsync<T>(string address)
    {
        using var response = await http.GetAsync(address);
        await EnsureAsync(response);
        return (await response.Content.ReadFromJsonAsync<T>())!;
    }

    /// <summary>Throws the refusal of a response that is not a success.</summary>
    internal static async Task EnsureAsync(HttpResponseMessage response)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        if (response.StatusCode == HttpStatusCode.Unauthorized)
        {
            throw new ApiException("Session expirée.", unauthorized: true);
        }

        string? message = null;
        try
        {
            message = (await response.Content.ReadFromJsonAsync<ErrorBody>())?.Message;
        }
        catch (Exception e) when (e is System.Text.Json.JsonException or NotSupportedException)
        {
            // Not a JSON body: the generic message below is shown.
        }

        throw new ApiException(message ?? $"Erreur {(int)response.StatusCode}.");
    }

    private sealed record ErrorBody(string? Message);
}
