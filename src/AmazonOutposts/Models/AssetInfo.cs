using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record AssetInfo
{
    /// <summary>
    /// The ID of the asset. An Outpost asset can be a single server within an Outposts rack or an Outposts server configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssetId")]
    public string? AssetId { get; init; }

    /// <summary>
    /// The rack ID of the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackId")]
    public string? RackId { get; init; }

    /// <summary>
    /// The type of the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssetType")]
    public AssetType? AssetType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ComputeAttributes")]
    public ComputeAttributes? ComputeAttributes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssetLocation")]
    public AssetLocation? AssetLocation { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
