using HuduDotNet.Models.AssetLayouts;

namespace HuduDotNet;

public partial interface IHuduClient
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
    Task<AssetLayoutListResponse> GetAssetLayoutsAsync(string? name = null, string? slug = null, bool? active = null, string? updatedAt = null, int page = 1, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get all asset layouts (handles pagination automatically)
    /// </summary>
    /// <param name="name">Filter by asset layout name</param>
    /// <param name="active">Filter by active status</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Complete list of all asset layouts</returns>
    Task<List<AssetLayout>> GetAllAssetLayoutsAsync(string? name = null, bool? active = null, CancellationToken cancellationToken = default);

    /// <summary>
    /// Get a specific asset layout by ID
    /// </summary>
    /// <param name="assetLayoutId">The asset layout ID</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Asset layout details</returns>
    Task<AssetLayoutResponse> GetAssetLayoutAsync(int assetLayoutId, CancellationToken cancellationToken = default);

    /// <summary>
    /// Create a new asset layout
    /// </summary>
    /// <param name="request">Asset layout creation request</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Created asset layout details</returns>
    Task<AssetLayoutResponse> CreateAssetLayoutAsync(AssetLayoutCreateRequest request, CancellationToken cancellationToken = default);

    /// <summary>
    /// Update an existing asset layout
    /// </summary>
    /// <param name="assetLayoutId">The asset layout ID to update</param>
    /// <param name="request">Asset layout update request</param>
    /// <param name="cancellationToken">The <see cref="CancellationToken"/></param>
    /// <returns>Updated asset layout details</returns>
    Task<AssetLayoutResponse> UpdateAssetLayoutAsync(int assetLayoutId, AssetLayoutUpdateRequest request, CancellationToken cancellationToken = default);
}
