using System.Text.Json.Serialization;

namespace HuduDotNet.Models.AssetLayouts;

/// <summary>
/// Request envelope for updating an asset layout
/// </summary>
public sealed class AssetLayoutUpdateRequest
{
    /// <summary>
    /// The asset layout update payload
    /// </summary>
    [JsonPropertyName("asset_layout")]
    public AssetLayoutUpdate AssetLayout { get; set; } = new();
}
