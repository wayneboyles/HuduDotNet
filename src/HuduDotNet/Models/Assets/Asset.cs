using System.Text.Json.Serialization;

namespace HuduDotNet.Models.Assets;

/// <summary>
/// Complete asset object
/// </summary>
public sealed class Asset
{
    /// <summary>
    /// The asset id
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// The asset name
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The company id
    /// </summary>
    [JsonPropertyName("company_id")]
    public int CompanyId { get; set; }

    /// <summary>
    /// The company name
    /// </summary>
    [JsonPropertyName("company_name")]
    public string CompanyName { get; set; } = string.Empty;

    /// <summary>
    /// The asset layout id
    /// </summary>
    [JsonPropertyName("asset_layout_id")]
    public int AssetLayoutId { get; set; }

    /// <summary>
    /// The asset layout name
    /// </summary>
    [JsonPropertyName("asset_layout")]
    public string AssetLayoutName { get; set; } = string.Empty;

    /// <summary>
    /// The primary serial number
    /// </summary>
    [JsonPropertyName("primary_serial")]
    public string? PrimarySerial { get; set; }

    /// <summary>
    /// The primary manufacturer name
    /// </summary>
    [JsonPropertyName("primary_manufacturer")]
    public string? PrimaryManufacturer { get; set; }

    /// <summary>
    /// The primary model
    /// </summary>
    [JsonPropertyName("primary_model")]
    public string? PrimaryModel { get; set; }

    /// <summary>
    /// Whether the asset is archived
    /// </summary>
    [JsonPropertyName("archived")]
    public bool Archived { get; set; }

    /// <summary>
    /// The type of asset
    /// </summary>
    [JsonPropertyName("asset_type")]
    public string AssetType { get; set; } = string.Empty;

    /// <summary>
    /// The asset creation date and time
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// The asset update date and time
    /// </summary>
    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// The asset object type
    /// </summary>
    [JsonPropertyName("object_type")]
    public string ObjectType { get; set; } = string.Empty;

    /// <summary>
    /// The asset url
    /// </summary>
    [JsonPropertyName("url")]
    public string Url { get; set; } = string.Empty;

    /// <summary>
    /// The asset slug
    /// </summary>
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// The asset fields
    /// </summary>
    [JsonPropertyName("fields")]
    public List<AssetFieldValue> Fields { get; set; } = new();

    /// <summary>
    /// Get the value of a specific field by label
    /// </summary>
    public string? GetFieldValue(string fieldLabel)
    {
        var field = Fields.FirstOrDefault(f => f.Label.Equals(fieldLabel, StringComparison.OrdinalIgnoreCase));
        return field?.Value;
    }

    /// <summary>
    /// Set or update the value of a specific field by label
    /// </summary>
    public void SetFieldValue(string fieldLabel, string? value)
    {
        var field = Fields.FirstOrDefault(f => f.Label.Equals(fieldLabel, StringComparison.OrdinalIgnoreCase));

        if (field != null)
        {
            field.Value = value;
        }
        else
        {
            Fields.Add(new AssetFieldValue
            {
                Label = fieldLabel,
                Value = value
            });
        }
    }
}