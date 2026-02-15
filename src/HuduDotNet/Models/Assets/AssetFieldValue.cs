using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Asset field value (used in both create/update requests and responses)
/// </summary>
public sealed class AssetFieldValue
{
    /// <summary>
    /// Field label (must match the label defined in the asset layout)
    /// </summary>
    [JsonPropertyName("label")]
    public string Label { get; set; } = string.Empty;

    /// <summary>
    /// Field value (type depends on field type in layout)
    /// </summary>
    [JsonPropertyName("value")]
    public string? Value { get; set; }

    /// <summary>
    /// Position of the field (optional, usually from response)
    /// </summary>
    [JsonPropertyName("position")]
    public int? Position { get; set; }
}