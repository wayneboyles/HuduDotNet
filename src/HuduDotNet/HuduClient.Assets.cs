using System.Net.Http.Json;
using System.Text;
using System.Text.Json;
using System.Web;

using HuduDotNet.Exceptions;
using HuduDotNet.Models.Assets;

namespace HuduDotNet;

public partial class HuduClient
{
    /// <summary>
    /// Get assets with optional filtering and pagination
    /// </summary>
    /// <param name="companyId">Filter by company ID</param>
    /// <param name="assetLayoutId">Filter by asset layout ID</param>
    /// <param name="name">Filter by asset name (partial match)</param>
    /// <param name="archived">Include archived assets (default: false)</param>
    /// <param name="page">Page number for pagination (default: 1)</param>
    /// <param name="pageSize">Number of results per page (default: 25, max: 1000)</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Paginated list of assets</returns>
    public async Task<AssetListResponse> GetAssetsAsync(int? companyId = null, int? assetLayoutId = null, string? name = null, bool archived = false, int page = 1, int pageSize = 25, CancellationToken cancellationToken = default)
    {
        try
        {
            var queryParams = new List<string>();

            if (companyId.HasValue)
            {
                queryParams.Add($"company_id={companyId.Value}");
            }

            if (assetLayoutId.HasValue)
            {
                queryParams.Add($"asset_layout_id={assetLayoutId.Value}");
            }

            if (!string.IsNullOrWhiteSpace(name))
            {
                queryParams.Add($"name={HttpUtility.UrlEncode(name)}");
            }

            if (archived)
            {
                queryParams.Add("archived=true");
            }

            queryParams.Add($"page={page}");
            queryParams.Add($"page_size={Math.Min(pageSize, 1000)}");

            var queryString = string.Join("&", queryParams);
            var url = $"/api/v1/assets?{queryString}";

            var response = await _client.GetAsync(url, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<AssetListResponse>(_jsonOptions, cancellationToken);
            return result ?? new AssetListResponse();
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to get assets: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get all assets for a specific company (handles pagination automatically)
    /// </summary>
    /// <param name="companyId">The company ID</param>
    /// <param name="assetLayoutId">Optional: filter by asset layout ID</param>
    /// <param name="archived">Include archived assets (default: false)</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Complete list of all assets for the company</returns>
    public async Task<List<Asset>> GetAssetsByCompanyAsync(int companyId, int? assetLayoutId = null, bool archived = false, CancellationToken cancellationToken = default)
    {
        var allAssets = new List<Asset>();
        var currentPage = 1;
        var pageSize = 1000;
        var hasMorePages = true;

        try
        {
            while (hasMorePages)
            {
                var response = await GetAssetsAsync(
                    companyId: companyId,
                    assetLayoutId: assetLayoutId,
                    archived: archived,
                    page: currentPage,
                    pageSize: pageSize,
                    cancellationToken: cancellationToken
                );

                if (response.Assets.Any())
                {
                    allAssets.AddRange(response.Assets);
                    currentPage++;
                    hasMorePages = response.Assets.Count == pageSize;
                }
                else
                {
                    hasMorePages = false;
                }
            }

            return allAssets;
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to get assets for company {companyId}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Get a specific asset by ID
    /// </summary>
    /// <param name="assetId">The asset ID</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Asset details</returns>
    public async Task<AssetResponse> GetAssetAsync(int assetId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.GetAsync($"/api/v1/assets/{assetId}", cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<AssetResponse>(_jsonOptions, cancellationToken);
            return result ?? throw new HuduApiException($"Asset with ID {assetId} not found");
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to get asset {assetId}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Find assets by name within a company (exact match)
    /// </summary>
    /// <param name="companyId">The company ID</param>
    /// <param name="assetName">The exact asset name</param>
    /// <param name="assetLayoutId">Optional: filter by asset layout ID</param>
    /// <param name="archived">Include archived assets (default: false)</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Matching asset or null if not found</returns>
    public async Task<Asset?> FindAssetByNameAsync(int companyId, string assetName, int? assetLayoutId = null, bool archived = false, CancellationToken cancellationToken = default)
    {
        if (string.IsNullOrWhiteSpace(assetName))
        {
            throw new ArgumentException("Asset name cannot be null or empty", nameof(assetName));
        }

        try
        {
            var response = await GetAssetsAsync(
                companyId: companyId,
                assetLayoutId: assetLayoutId,
                name: assetName,
                archived: archived,
                pageSize: 100,
                cancellationToken: cancellationToken
            );

            var exactMatch = response.Assets.FirstOrDefault(a => a.Name.Equals(assetName, StringComparison.OrdinalIgnoreCase));

            return exactMatch;
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to find asset '{assetName}': {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Create a new asset
    /// </summary>
    /// <param name="request">Asset creation request</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Created asset details</returns>
    public async Task<AssetResponse> CreateAssetAsync(AssetCreateRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PostAsync("/api/v1/assets", content, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<AssetResponse>(_jsonOptions, cancellationToken);
            return result ?? throw new HuduApiException("Failed to deserialize create response");
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to create asset: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Update an existing asset
    /// </summary>
    /// <param name="assetId">The asset ID to update</param>
    /// <param name="request">Asset update request</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Updated asset details</returns>
    public async Task<AssetResponse> UpdateAssetAsync(int assetId, AssetUpdateRequest request, CancellationToken cancellationToken = default)
    {
        try
        {
            var json = JsonSerializer.Serialize(request, _jsonOptions);
            var content = new StringContent(json, Encoding.UTF8, "application/json");

            var response = await _client.PutAsync($"/api/v1/assets/{assetId}", content, cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);

            var result = await response.Content.ReadFromJsonAsync<AssetResponse>(_jsonOptions, cancellationToken);
            return result ?? throw new HuduApiException("Failed to deserialize update response");
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to update asset {assetId}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Archive an asset
    /// </summary>
    /// <param name="assetId">The asset ID to archive</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>True if successful</returns>
    public async Task<bool> ArchiveAssetAsync(int assetId, CancellationToken cancellationToken = default)
    {
        try
        {
            var response = await _client.DeleteAsync($"/api/v1/assets/{assetId}", cancellationToken);
            await EnsureSuccessAsync(response, cancellationToken);
            
            return true;
        }
        catch (HttpRequestException ex)
        {
            throw new HuduApiException($"Failed to archive asset {assetId}: {ex.Message}", ex);
        }
    }

    /// <summary>
    /// Create or update an asset (upsert operation)
    /// Searches for an existing asset by name and updates it if found, otherwise creates a new one
    /// </summary>
    /// <param name="companyId">The company ID</param>
    /// <param name="assetLayoutId">The asset layout ID</param>
    /// <param name="assetName">The asset name</param>
    /// <param name="fields">The asset fields</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>The created or updated asset</returns>
    public async Task<AssetResponse> UpsertAssetAsync(int companyId, int assetLayoutId, string assetName, List<AssetFieldValue> fields, CancellationToken cancellationToken = default)
    {
        // Try to find existing asset
        var existingAsset = await FindAssetByNameAsync(companyId, assetName, assetLayoutId, cancellationToken: cancellationToken);

        if (existingAsset != null)
        {
            // Update existing asset
            var updateRequest = new AssetUpdateRequest
            {
                Asset = new AssetUpdate
                {
                    Name = assetName,
                    AssetLayoutId = assetLayoutId,
                    Fields = fields
                }
            };

            return await UpdateAssetAsync(existingAsset.Id, updateRequest, cancellationToken);
        }
        else
        {
            // Create new asset
            var createRequest = new AssetCreateRequest
            {
                Asset = new AssetCreate
                {
                    Name = assetName,
                    CompanyId = companyId,
                    AssetLayoutId = assetLayoutId,
                    Fields = fields
                }
            };

            return await CreateAssetAsync(createRequest, cancellationToken);
        }
    }
}