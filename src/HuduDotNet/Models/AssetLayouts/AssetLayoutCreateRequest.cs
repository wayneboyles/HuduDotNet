using System.Text.Json.Serialization;

namespace HuduDotNet.Models.AssetLayouts;

/// <summary>
/// Request envelope for creating an asset layout
/// </summary>
public class AssetLayoutCreateRequest
{
    /// <summary>
    /// The asset layout creation payload
    /// </summary>
    [JsonPropertyName("asset_layout")]
    public AssetLayoutCreate AssetLayout { get; set; } = new();
}
