using System.Text.Json;
using WireMock;
using WireMock.RequestBuilders;
using WireMock.ResponseBuilders;
using WireMock.Server;
using WireMock.Types;
using WireMock.Util;

namespace CaloriesCounter.Blazor.Tests.Support;

/// <summary>
/// Stands in for the web API (ADR 0021), the way MSW does for the React app (ADR 0006). WireMock.Net serves the
/// API's addresses and the fake answers as the API does: the same statuses, the same shapes and the same French messages.
/// Its state (the sessions, and later the days and the foods) is reset before each scenario.
/// </summary>
public sealed partial class FakeApi : IDisposable
{
    /// <summary>The password the acceptance tests sign in with: the application's default (ADR 0004).</summary>
    public const string Password = "local-test-only";

    private const string SessionCookie = "CaloriesCounter.Session";

    private static readonly JsonSerializerOptions Json = new(JsonSerializerDefaults.Web);

    private readonly WireMockServer server = WireMockServer.Start();
    private readonly object gate = new();
    private readonly HashSet<string> sessions = [];

    public FakeApi()
    {
        server.Given(Request.Create().WithPath("/api/*"))
            .RespondWith(Response.Create().WithCallback(request => { lock (gate) { return Handle(request); } }));
    }

    /// <summary>The address the front calls.</summary>
    public string Url => server.Url!;

    /// <summary>Back to the state of a new API: nobody is signed in, and only the seeded foods are known.</summary>
    public void Reset()
    {
        lock (gate)
        {
            sessions.Clear();
            ResetData();
        }
    }

    /// <summary>Ends every session on the API only, as an expired cookie would.</summary>
    public void ExpireSessions()
    {
        lock (gate)
        {
            sessions.Clear();
        }
    }

    public void Dispose() => server.Dispose();

    private ResponseMessage Handle(IRequestMessage request)
    {
        var path = request.Path.Trim('/').Split('/');
        var method = request.Method.ToUpperInvariant();

        if (path is ["api", "session"])
        {
            return method switch
            {
                "POST" => SignIn(request),
                "GET" => IsSignedIn(request) ? Empty(204) : Empty(401),
                "DELETE" => SignOut(request),
                _ => Empty(405),
            };
        }

        if (!IsSignedIn(request))
        {
            return Empty(401);
        }

        return Route(method, path, request) ?? Empty(404);
    }

    private ResponseMessage SignIn(IRequestMessage request)
    {
        var body = request.BodyData?.BodyAsString;
        var password = body is null ? null : JsonDocument.Parse(body).RootElement.TryGetProperty("password", out var value) ? value.GetString() : null;
        if (password != Password)
        {
            return Empty(401);
        }

        var token = Guid.NewGuid().ToString("N");
        sessions.Add(token);
        var response = Empty(204);
        response.AddHeader("Set-Cookie", $"{SessionCookie}={token}; path=/; samesite=strict; httponly");
        return response;
    }

    private ResponseMessage SignOut(IRequestMessage request)
    {
        if (TokenOf(request) is { } token)
        {
            sessions.Remove(token);
        }

        return Empty(204);
    }

    private bool IsSignedIn(IRequestMessage request) => TokenOf(request) is { } token && sessions.Contains(token);

    private static string? TokenOf(IRequestMessage request)
    {
        if (!request.Headers!.TryGetValue("Cookie", out var cookies))
        {
            return null;
        }

        return cookies
            .SelectMany(header => header.Split(';'))
            .Select(cookie => cookie.Trim())
            .Where(cookie => cookie.StartsWith(SessionCookie + "=", StringComparison.Ordinal))
            .Select(cookie => cookie[(SessionCookie.Length + 1)..])
            .FirstOrDefault();
    }

    private static ResponseMessage Empty(int status) => new() { StatusCode = status };

    private static ResponseMessage Respond(int status, object body) => new()
    {
        StatusCode = status,
        BodyData = new BodyData
        {
            DetectedBodyType = BodyType.String,
            BodyAsString = JsonSerializer.Serialize(body, Json),
        },
        Headers = new Dictionary<string, WireMockList<string>> { ["Content-Type"] = new("application/json") },
    };

    private static ResponseMessage Refusal(int status, string message) => Respond(status, new { message });
}
