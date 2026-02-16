using System.Text.Json.Serialization;

namespace HuduDotNet.Models.AssetLayouts;

/// <summary>
/// Response envelope for a list of asset layouts
/// </summary>
public sealed class AssetLayoutListResponse
{
    /// <summary>
    /// The list of asset layouts
    /// </summary>
    [JsonPropertyName("asset_layouts")]
    public List<AssetLayout> AssetLayouts { get; set; } = new();
}
