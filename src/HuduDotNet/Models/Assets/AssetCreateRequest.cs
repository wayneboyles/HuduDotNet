using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Request to create a new asset
/// </summary>
public class AssetCreateRequest
{
    [JsonPropertyName("asset")]
    public AssetCreate Asset { get; set; } = new();
}