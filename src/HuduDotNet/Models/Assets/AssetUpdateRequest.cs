using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Request to update an existing asset
/// </summary>
public sealed class AssetUpdateRequest
{
    /// <summary>
    /// The <see cref="Asset"/> to update
    /// </summary>
    [JsonPropertyName("asset")]
    public AssetUpdate Asset { get; set; } = new();
}