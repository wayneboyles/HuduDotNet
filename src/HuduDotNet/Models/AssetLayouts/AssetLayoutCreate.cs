using System.Text.Json.Serialization;

namespace HuduDotNet.Models.AssetLayouts;

/// <summary>
/// Payload for creating an asset layout
/// </summary>
public sealed class AssetLayoutCreate
{
    /// <summary>
    /// The name of the asset layout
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
    /// Whether to include passwords in the asset layout
    /// </summary>
    [JsonPropertyName("include_passwords")]
    public bool? IncludePasswords { get; set; }

    /// <summary>
    /// Whether to include photos in the asset layout
    /// </summary>
    [JsonPropertyName("include_photos")]
    public bool? IncludePhotos { get; set; }

    /// <summary>
    /// Whether to include comments in the asset layout
    /// </summary>
    [JsonPropertyName("include_comments")]
    public bool? IncludeComments { get; set; }

    /// <summary>
    /// Whether to include files in the asset layout
    /// </summary>
    [JsonPropertyName("include_files")]
    public bool? IncludeFiles { get; set; }

    /// <summary>
    /// Whether the asset layout is active
    /// </summary>
    [JsonPropertyName("active")]
    public bool? Active { get; set; }

    /// <summary>
    /// List of password types, separated by newline characters
    /// </summary>
    [JsonPropertyName("password_types")]
    public string? PasswordTypes { get; set; }

    /// <summary>
    /// The field definitions for the asset layout
    /// </summary>
    [JsonPropertyName("fields")]
    public List<AssetLayoutFieldCreate> Fields { get; set; } = new();
}
