using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Response containing a single asset
/// </summary>
public sealed class AssetResponse
{
    [JsonPropertyName("asset")]
    public Asset Asset { get; set; } = new();
}