using System.Net.Http.Headers;
using System.Text.Json;
using System.Text.Json.Serialization;

using HuduDotNet.Configuration;
using HuduDotNet.Exceptions;

using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;

namespace HuduDotNet;

/// <summary>
/// Http client for interacting with the Hudu API
/// </summary>
public partial class HuduClient : IHuduClient
{
    private readonly HttpClient _client;
    private readonly HuduOptions _options;
    private readonly ILogger<HuduClient> _logger;
    private readonly JsonSerializerOptions _jsonOptions;

    /// <summary>
    /// Initializes a new instance of the <see cref="HuduClient"/> class
    /// </summary>
    /// <param name="client">The <see cref="HttpClient"/></param>
    /// <param name="options">The <see cref="HuduOptions"/></param>
    /// <param name="logger">The <see cref="ILogger"/></param>
    public HuduClient(HttpClient client, IOptions<HuduOptions> options, ILogger<HuduClient> logger)
    {
        _client = client ?? throw new ArgumentNullException(nameof(client));
        _logger = logger ?? throw new ArgumentNullException(nameof(logger));
        _options = options.Value ?? throw new ArgumentNullException(nameof(options));
        
        if (string.IsNullOrWhiteSpace(_options.ApiKey))
        {
            throw new ArgumentException("API key cannot be null or empty.", nameof(options));
        }

        if (string.IsNullOrWhiteSpace(_options.BaseUrl))
        {
            throw new ArgumentException("Base URL cannot be null or empty.", nameof(options));
        }
        
        // Configure HTTP client
        _client.BaseAddress = new Uri(_options.BaseUrl.TrimEnd('/') + "/");
        _client.DefaultRequestHeaders.Add("x-api-key", _options.ApiKey);
        _client.DefaultRequestHeaders.Accept.Add(new MediaTypeWithQualityHeaderValue("application/json"));
        _client.Timeout = TimeSpan.FromSeconds(_options.TimeoutSeconds);
        
        // Configure JSON serializer options
        _jsonOptions = new JsonSerializerOptions
        {
            PropertyNamingPolicy = JsonNamingPolicy.SnakeCaseLower,
            PropertyNameCaseInsensitive = true,
            DefaultIgnoreCondition = JsonIgnoreCondition.WhenWritingNull,
            WriteIndented = true
        };
    }
    
    /// <summary>
    /// Ensures the HTTP response was successful, throwing appropriate exceptions if not.
    /// </summary>
    private async Task EnsureSuccessAsync(HttpResponseMessage response, CancellationToken cancellationToken)
    {
        if (response.IsSuccessStatusCode)
        {
            return;
        }

        var content = await response.Content.ReadAsStringAsync(cancellationToken);

        var exception = response.StatusCode switch
        {
            System.Net.HttpStatusCode.Unauthorized => new HuduAuthenticationException("Invalid API key or unauthorized access"),
            System.Net.HttpStatusCode.Forbidden => new HuduAuthenticationException("Access forbidden - insufficient permissions"),
            System.Net.HttpStatusCode.NotFound => new HuduNotFoundException("Resource not found"),
            System.Net.HttpStatusCode.TooManyRequests => new HuduRateLimitException("Rate limit exceeded"),
            System.Net.HttpStatusCode.BadRequest => new HuduValidationException($"Bad request: {content}"),
            _ => new HuduException($"API request failed with status {response.StatusCode}: {content}")
        };

        _logger.LogError("Hudu API request failed: {StatusCode} - {Content}", response.StatusCode, content);
        
        throw exception;
    }
}