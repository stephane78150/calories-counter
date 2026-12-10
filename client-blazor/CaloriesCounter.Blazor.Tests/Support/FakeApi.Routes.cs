using WireMock;

namespace CaloriesCounter.Blazor.Tests.Support;

public sealed partial class FakeApi
{
    /// <summary>The addresses that need a session. Answers null for an address the API does not have.</summary>
    private ResponseMessage? Route(string method, string[] path, WireMock.IRequestMessage request) => null;
}
