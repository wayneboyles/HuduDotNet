using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Request to create a new asset
/// </summary>
public class AssetCreateRequest
{
    /// <summary>
    /// The <see cref="Asset"/> to create
    /// </summary>
    [JsonPropertyName("asset")]
    public AssetCreate Asset { get; set; } = new();
}