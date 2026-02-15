using HuduDotNet.Configuration;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace HuduDotNet.Tests.Helpers;

/// <summary>
/// Factory for creating HuduClient instances in tests with a mock HTTP handler.
/// </summary>
public static class HuduClientFactory
{
    public const string DefaultBaseUrl = "https://test.huducloud.com";
    public const string DefaultApiKey = "test-api-key-12345";

    public static HuduClient Create(Func<HttpRequestMessage, CancellationToken, Task<HttpResponseMessage>> handler, string? baseUrl = null, string? apiKey = null, int timeoutSeconds = 30)
    {
        var mockHandler = new MockHttpMessageHandler(handler);
        var httpClient = new HttpClient(mockHandler);

        var options = Options.Create(new HuduOptions
        {
            BaseUrl = baseUrl ?? DefaultBaseUrl,
            ApiKey = apiKey ?? DefaultApiKey,
            TimeoutSeconds = timeoutSeconds
        });

        var logger = NullLogger<HuduClient>.Instance;

        return new HuduClient(httpClient, options, logger);
    }
}
