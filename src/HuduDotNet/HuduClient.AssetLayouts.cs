using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Web;

using HuduDotNet.Exceptions;
using HuduDotNet.Models.AssetLayouts;

namespace HuduDotNet;

public partial class HuduClient
{
    /// <summary>
    /// Get asset layouts with optional filtering and pagination
    /// </summary>
    /// <param name="name">Filter by asset layout name</param>
    /// <param name="slug">Filter by URL slug</param>
    /// <param name="active">Filter by active status</param>
    /// <param name="updatedAt">Filter by updated time (ISO 8601 format: "start,end" for range, or exact datetime)</param>
    /// <param name="page">Page number for pagination (default: 1)</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Paginated list of asset layouts</returns>
    public async Task<AssetLayoutListResponse> GetAssetLayoutsAsync(string? name = null, string? slug = null, bool? active = null, string? updatedAt = null, int page = 1, CancellationToken cancellationToken = default)
    {
        try
        {
            var queryParams = new List<string>();

            if (!string.IsNullOrWhiteSpace(name))
            {
                queryParams.Add($"name={HttpUtility.UrlEncode(name)}");
            }

            if (!string.IsNullOrWhiteSpace(slug))
            {
                queryParams.Add($"slug={HttpUtility.UrlEncode(slug)}");
            }

            if (active.HasValue)
            {
                queryParams.Add($"active={active.Value.ToString().ToLowerInvariant()}");
            }

            if (!string.IsNullOrWhiteSpace(updatedAt))
            {
                queryParams.Add($"updated_at={HttpUtility.UrlEncode(updatedAt)}");
            }

            queryParams.Add($"page={page}");

            var queryString = string.Join("&", queryParams);
            var url = $"/api/v1/asset_layouts?{queryString}";

            var response = await _client.GetAsync(url, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<AssetLayoutListResponse>(_jsonOptions, cancellationToken);
            return result ?? new AssetLayoutListResponse();
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to get asset layouts: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get all asset layouts (handles pagination automatically)
    /// </summary>
    /// <param name="name">Filter by asset layout name</param>
    /// <param name="active">Filter by active status</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Complete list of all asset layouts</returns>
    public async Task<List<AssetLayout>> GetAllAssetLayoutsAsync(string? name = null, bool? active = null, CancellationToken cancellationToken = default)
    {
        var allLayouts = new List<AssetLayout>();
        var currentPage = 1;
        var hasMorePages = true;

        try
        {
            while (hasMorePages)
            {
                var response = await GetAssetLayoutsAsync(
                    name: name,
                    active: active,
                    page: currentPage,
                    cancellationToken: cancellationToken
                );

                if (response.AssetLayouts.Any())
                {
                    allLayouts.AddRange(response.AssetLayouts);
                    currentPage++;
                    hasMorePages = response.AssetLayouts.Count == 25;
                }
                else
                {
                    hasMorePages = false;
                }
            }

            return allLayouts;
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to get all asset layouts: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get a specific asset layout by ID
    /// </summary>
    /// <param name="assetLayoutId">The asset layout ID</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Asset layout details</returns>
    public async Task<AssetLayoutResponse> GetAssetLayoutAsync(int assetLayoutId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.GetAsync($"/api/v1/asset_layouts/{assetLayoutId}", cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<AssetLayoutResponse>(_jsonOptions, cancellationToken);
            return result ?? throw new HuduApiException($"Asset layout with ID {assetLayoutId} not found");
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to get asset layout {assetLayoutId}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Create a new asset layout
    /// </summary>
    /// <param name="request">Asset layout creation request</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Created asset layout details</returns>
    public async Task<AssetLayoutResponse> CreateAssetLayoutAsync(AssetLayoutCreateRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/v1/asset_layouts", content, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<AssetLayoutResponse>(_jsonOptions, cancellationToken);
            return result ?? throw new HuduApiException("Failed to deserialize create response");
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to create asset layout: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Update an existing asset layout
    /// </summary>
    /// <param name="assetLayoutId">The asset layout ID to update</param>
    /// <param name="request">Asset layout update request</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Updated asset layout details</returns>
    public async Task<AssetLayoutResponse> UpdateAssetLayoutAsync(int assetLayoutId, AssetLayoutUpdateRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"/api/v1/asset_layouts/{assetLayoutId}", content, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<AssetLayoutResponse>(_jsonOptions, cancellationToken);
            return result ?? throw new HuduApiException("Failed to deserialize update response");
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to update asset layout {assetLayoutId}: {ex.Message}", ex);
        }
    }
}
