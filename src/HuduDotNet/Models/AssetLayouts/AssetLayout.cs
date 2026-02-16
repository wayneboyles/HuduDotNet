using System.Text.Json.Serialization;

namespace HuduDotNet.Models.AssetLayouts;

/// <summary>
/// Represents an asset layout returned from the Hudu API
/// </summary>
public sealed class AssetLayout
{
    /// <summary>
    /// The asset layout id
    /// </summary>
    [JsonPropertyName("id")]
    public int Id { get; set; }

    /// <summary>
    /// The URL slug for the asset layout
    /// </summary>
    [JsonPropertyName("slug")]
    public string Slug { get; set; } = string.Empty;

    /// <summary>
    /// The asset layout name
    /// </summary>
    [JsonPropertyName("name")]
    public string Name { get; set; } = string.Empty;

    /// <summary>
    /// The icon class name (e.g. "fas fa-laptop")
    /// </summary>
    [JsonPropertyName("icon")]
    public string? Icon { get; set; }

    /// <summary>
    /// The hex code for the background color (e.g. "#FFFFFF")
    /// </summary>
    [JsonPropertyName("color")]
    public string? Color { get; set; }

    /// <summary>
    /// The hex code for the icon color (e.g. "#FFFFFF")
    /// </summary>
    [JsonPropertyName("icon_color")]
    public string? IconColor { get; set; }

    /// <summary>
    /// The sidebar folder id this layout belongs to
    /// </summary>
    [JsonPropertyName("sidebar_folder_id")]
    public int? SidebarFolderId { get; set; }

    /// <summary>
    /// Whether the asset layout is active
    /// </summary>
    [JsonPropertyName("active")]
    public bool Active { get; set; }

    /// <summary>
    /// Whether passwords are included in the asset layout
    /// </summary>
    [JsonPropertyName("include_passwords")]
    public bool IncludePasswords { get; set; }

    /// <summary>
    /// Whether photos are included in the asset layout
    /// </summary>
    [JsonPropertyName("include_photos")]
    public bool IncludePhotos { get; set; }

    /// <summary>
    /// Whether comments are included in the asset layout
    /// </summary>
    [JsonPropertyName("include_comments")]
    public bool IncludeComments { get; set; }

    /// <summary>
    /// Whether files are included in the asset layout
    /// </summary>
    [JsonPropertyName("include_files")]
    public bool IncludeFiles { get; set; }

    /// <summary>
    /// The asset layout creation date and time
    /// </summary>
    [JsonPropertyName("created_at")]
    public DateTime CreatedAt { get; set; }

    /// <summary>
    /// The asset layout update date and time
    /// </summary>
    [JsonPropertyName("updated_at")]
    public DateTime UpdatedAt { get; set; }

    /// <summary>
    /// The field definitions for the asset layout
    /// </summary>
    [JsonPropertyName("fields")]
    public List<AssetLayoutField> Fields { get; set; } = new();
}
