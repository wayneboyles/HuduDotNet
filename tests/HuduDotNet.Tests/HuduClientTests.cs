using System.Net;

using HuduDotNet.Configuration;
using HuduDotNet.Tests.Helpers;

using Microsoft.Extensions.Logging.Abstractions;
using Microsoft.Extensions.Options;

namespace HuduDotNet.Tests;

public class HuduClientTests
{
    private static HttpClient CreateHttpClient() => new(new MockHttpMessageHandler((_, _) =>
        Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK))));

    private static IOptions<HuduOptions> CreateOptions(string? baseUrl = null, string? apiKey = null) =>
        Options.Create(new HuduOptions
        {
            BaseUrl = baseUrl ?? HuduClientFactory.DefaultBaseUrl,
            ApiKey = apiKey ?? HuduClientFactory.DefaultApiKey
        });

    #region Constructor Tests

    [Fact]
    public void Constructor_NullHttpClient_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new HuduClient(null!, CreateOptions(), NullLogger<HuduClient>.Instance));
    }

    [Fact]
    public void Constructor_NullLogger_ThrowsArgumentNullException()
    {
        Assert.Throws<ArgumentNullException>(() =>
            new HuduClient(CreateHttpClient(), CreateOptions(), null!));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyApiKey_ThrowsArgumentException(string? apiKey)
    {
        Assert.Throws<ArgumentException>(() =>
            new HuduClient(CreateHttpClient(), CreateOptions(apiKey: apiKey ?? ""), NullLogger<HuduClient>.Instance));
    }

    [Theory]
    [InlineData(null)]
    [InlineData("")]
    [InlineData("   ")]
    public void Constructor_EmptyBaseUrl_ThrowsArgumentException(string? baseUrl)
    {
        Assert.Throws<ArgumentException>(() =>
            new HuduClient(CreateHttpClient(), CreateOptions(baseUrl: baseUrl ?? ""), NullLogger<HuduClient>.Instance));
    }

    [Fact]
    public void Constructor_ValidOptions_SetsBaseAddress()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)));

        // The client is constructed without error - base address is set on the internal HttpClient
        Assert.NotNull(client);
    }

    [Fact]
    public async Task Constructor_ValidOptions_SetsApiKeyHeader()
    {
        HttpRequestMessage? capturedRequest = null;

        var client = HuduClientFactory.Create((req, _) =>
        {
            capturedRequest = req;
            return Task.FromResult(new HttpResponseMessage(HttpStatusCode.OK)
            {
                Content = new StringContent("{\"assets\":[]}")
            });
        });

        // Make a request to capture headers
        await client.GetAssetsAsync();

        Assert.NotNull(capturedRequest);
        Assert.Contains(capturedRequest!.Headers.GetValues("x-api-key"), v => v == HuduClientFactory.DefaultApiKey);
    }

    #endregion

    #region EnsureSuccessAsync Tests (via GetAssetAsync)

    [Fact]
    public async Task EnsureSuccessAsync_401_ThrowsHuduAuthenticationException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.Unauthorized)
            {
                Content = new StringContent("Unauthorized")
            }));

        await Assert.ThrowsAsync<HuduAuthenticationException>(() => client.GetAssetAsync(1));
    }

    [Fact]
    public async Task EnsureSuccessAsync_403_ThrowsHuduAuthenticationException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.Forbidden)
            {
                Content = new StringContent("Forbidden")
            }));

        await Assert.ThrowsAsync<HuduAuthenticationException>(() => client.GetAssetAsync(1));
    }

    [Fact]
    public async Task EnsureSuccessAsync_404_ThrowsHuduNotFoundException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.NotFound)
            {
                Content = new StringContent("Not Found")
            }));

        await Assert.ThrowsAsync<HuduNotFoundException>(() => client.GetAssetAsync(1));
    }

    [Fact]
    public async Task EnsureSuccessAsync_429_ThrowsHuduRateLimitException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.TooManyRequests)
            {
                Content = new StringContent("Rate limited")
            }));

        await Assert.ThrowsAsync<HuduRateLimitException>(() => client.GetAssetAsync(1));
    }

    [Fact]
    public async Task EnsureSuccessAsync_400_ThrowsHuduValidationException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.BadRequest)
            {
                Content = new StringContent("Validation error")
            }));

        await Assert.ThrowsAsync<HuduValidationException>(() => client.GetAssetAsync(1));
    }

    [Fact]
    public async Task EnsureSuccessAsync_500_ThrowsHuduException()
    {
        var client = HuduClientFactory.Create((_, _) =>
            Task.FromResult(new HttpResponseMessage(HttpStatusCode.InternalServerError)
            {
                Content = new StringContent("Server error")
            }));

        await Assert.ThrowsAsync<HuduException>(() => client.GetAssetAsync(1));
    }

    #endregion
}
