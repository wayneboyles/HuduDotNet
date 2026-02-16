using System.Text.Json.Serialization;

namespace HuduDotNet.Models.AssetLayouts;

/// <summary>
/// Represents a field definition when updating an asset layout.
/// Include the field <see cref="Id"/> to update an existing field.
/// </summary>
public sealed class AssetLayoutFieldUpdate
{
    /// <summary>
    /// The id of an existing field to update (omit to create a new field)
    /// </summary>
    [JsonPropertyName("id")]
    public int? Id { get; set; }

    /// <summary>
    /// The display label for the field
    /// </summary>
    [JsonPropertyName("label")]
    public string? Label { get; set; }

    /// <summary>
    /// The type of field (e.g. Text, RichText, Number, ListSelect)
    /// </summary>
    [JsonPropertyName("field_type")]
    public string? FieldType { get; set; }

    /// <summary>
    /// Whether the field is required
    /// </summary>
    [JsonPropertyName("required")]
    public bool? Required { get; set; }

    /// <summary>
    /// Whether the field value is shown in list view
    /// </summary>
    [JsonPropertyName("show_in_list")]
    public bool? ShowInList { get; set; }

    /// <summary>
    /// The display order of the field
    /// </summary>
    [JsonPropertyName("position")]
    public int? Position { get; set; }

    /// <summary>
    /// Hint text displayed below the input
    /// </summary>
    [JsonPropertyName("hint")]
    public string? Hint { get; set; }

    /// <summary>
    /// The minimum value for number fields
    /// </summary>
    [JsonPropertyName("min")]
    public int? Min { get; set; }

    /// <summary>
    /// The maximum value for number fields
    /// </summary>
    [JsonPropertyName("max")]
    public int? Max { get; set; }

    /// <summary>
    /// Options for dropdown fields, separated by newline characters
    /// </summary>
    [JsonPropertyName("options")]
    public string? Options { get; set; }

    /// <summary>
    /// Whether this field adds to the expiration list
    /// </summary>
    [JsonPropertyName("expiration")]
    public bool? Expiration { get; set; }

    /// <summary>
    /// The id of the asset layout to pull values from
    /// </summary>
    [JsonPropertyName("linkable_id")]
    public int? LinkableId { get; set; }

    /// <summary>
    /// The id of the list to pull values from (required for ListSelect fields).
    /// Warning: changing this value clears all existing asset data for this field.
    /// </summary>
    [JsonPropertyName("list_id")]
    public int? ListId { get; set; }

    /// <summary>
    /// Whether multiple options can be selected (for ListSelect fields)
    /// </summary>
    [JsonPropertyName("multiple_options")]
    public bool? MultipleOptions { get; set; }
}
