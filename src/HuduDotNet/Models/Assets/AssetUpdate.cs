using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Asset update payload
/// </summary>
public sealed class AssetUpdate
{
    /// <summary>
    /// Name of the asset
    /// </summary>
    [JsonPropertyName("name")]
    public string? Name { get; set; }

    /// <summary>
    /// Asset Layout ID
    /// </summary>
    [JsonPropertyName("asset_layout_id")]
    public int? AssetLayoutId { get; set; }

    /// <summary>
    /// Primary serial number
    /// </summary>
    [JsonPropertyName("primary_serial")]
    public string? PrimarySerial { get; set; }

    /// <summary>
    /// Primary manufacturer
    /// </summary>
    [JsonPropertyName("primary_manufacturer")]
    public string? PrimaryManufacturer { get; set; }

    /// <summary>
    /// Primary model
    /// </summary>
    [JsonPropertyName("primary_model")]
    public string? PrimaryModel { get; set; }

    /// <summary>
    /// Custom fields for the asset
    /// </summary>
    [JsonPropertyName("fields")]
    public List<AssetFieldValue>? Fields { get; set; }
}