using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Response containing a list of assets
/// </summary>
public sealed class AssetListResponse
{
    [JsonPropertyName("assets")]
    public List<Asset> Assets { get; set; } = new();
}