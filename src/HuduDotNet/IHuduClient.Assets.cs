using HuduDotNet.Models.Assets;

namespace HuduDotNet;

public partial interface IHuduClient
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
    Task<AssetListResponse> GetAssetsAsync(int? companyId = null, int? assetLayoutId = null, string? name = null, bool archived = false, int page = 1, int pageSize = 25, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Get all assets for a specific company (handles pagination automatically)
    /// </summary>
    /// <param name="companyId">The company ID</param>
    /// <param name="assetLayoutId">Optional: filter by asset layout ID</param>
    /// <param name="archived">Include archived assets (default: false)</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Complete list of all assets for the company</returns>
    Task<List<Asset>> GetAssetsByCompanyAsync(int companyId, int? assetLayoutId = null, bool archived = false, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a specific asset by ID
    /// </summary>
    /// <param name="assetId">The asset ID</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Asset details</returns>
    Task<AssetResponse> GetAssetAsync(int assetId, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Find assets by name within a company (exact match)
    /// </summary>
    /// <param name="companyId">The company ID</param>
    /// <param name="assetName">The exact asset name</param>
    /// <param name="assetLayoutId">Optional: filter by asset layout ID</param>
    /// <param name="archived">Include archived assets (default: false)</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Matching asset or null if not found</returns>
    Task<Asset?> FindAssetByNameAsync(int companyId, string assetName, int? assetLayoutId = null, bool archived = false, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Create a new asset
    /// </summary>
    /// <param name="request">Asset creation request</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Created asset details</returns>
    Task<AssetResponse> CreateAssetAsync(AssetCreateRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Update an existing asset
    /// </summary>
    /// <param name="assetId">The asset ID to update</param>
    /// <param name="request">Asset update request</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Updated asset details</returns>
    Task<AssetResponse> UpdateAssetAsync(int assetId, AssetUpdateRequest request, CancellationToken cancellationToken = default);
    
    /// <summary>
    /// Archive an asset
    /// </summary>
    /// <param name="assetId">The asset ID to archive</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>True if successful</returns>
    Task<bool> ArchiveAssetAsync(int assetId, CancellationToken cancellationToken = default);
    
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
    Task<AssetResponse> UpsertAssetAsync(int companyId, int assetLayoutId, string assetName, List<AssetFieldValue> fields, CancellationToken cancellationToken = default);
}