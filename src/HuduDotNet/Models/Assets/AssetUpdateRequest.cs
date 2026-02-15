using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Request to update an existing asset
/// </summary>
public sealed class AssetUpdateRequest
{
    [JsonPropertyName("asset")]
    public AssetUpdate Asset { get; set; } = new();
}