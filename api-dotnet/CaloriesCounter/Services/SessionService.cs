using System.Security.Cryptography;
using System.Text;

namespace CaloriesCounter.Services;

/// <summary>
/// Checks the single password that opens the application. The password comes from the
/// CALORIES_COUNTER_PASSWORD setting and defaults to "local-test-only" (see ADR 0004).
/// </summary>
public class SessionService(IConfiguration configuration)
{
    private const string DefaultPassword = "local-test-only";

    private readonly byte[] expectedPassword =
        Encoding.UTF8.GetBytes(configuration["CALORIES_COUNTER_PASSWORD"] is { Length: > 0 } password
            ? password
            : DefaultPassword);

    public bool IsCorrectPassword(string candidate)
    {
        var candidateBytes = Encoding.UTF8.GetBytes(candidate);
        return candidateBytes.Length == expectedPassword.Length
            && CryptographicOperations.FixedTimeEquals(candidateBytes, expectedPassword);
    }
}
