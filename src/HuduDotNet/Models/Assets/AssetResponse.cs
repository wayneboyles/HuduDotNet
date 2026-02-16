using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Response containing a single asset
/// </summary>
public sealed class AssetResponse
{
    /// <summary>
    /// The <see cref="Asset"/>
    /// </summary>
    [JsonPropertyName("asset")]
    public Asset Asset { get; set; } = new();
}