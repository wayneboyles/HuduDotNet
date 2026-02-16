using System.Text.Json.Serialization;

namespace HuduDotNet.Models.AssetLayouts;

/// <summary>
/// Response envelope for a single asset layout
/// </summary>
public sealed class AssetLayoutResponse
{
    /// <summary>
    /// The asset layout
    /// </summary>
    [JsonPropertyName("asset_layout")]
    public AssetLayout AssetLayout { get; set; } = new();
}
