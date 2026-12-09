using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record CapacityTaskSummary
{
    /// <summary>
    /// The ID of the specified capacity task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityTaskId")]
    public string? CapacityTaskId { get; init; }

    /// <summary>
    /// The ID of the Outpost associated with the specified capacity task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostId")]
    public string? OutpostId { get; init; }

    /// <summary>
    /// The ID of the Amazon Web Services Outposts order of the host associated with the capacity task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderId")]
    public string? OrderId { get; init; }

    /// <summary>
    /// The ID of the asset. An Outpost asset can be a single server within an Outposts rack or an Outposts server configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssetId")]
    public string? AssetId { get; init; }

    /// <summary>
    /// The status of the capacity task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityTaskStatus")]
    public CapacityTaskStatus? CapacityTaskStatus { get; init; }

    /// <summary>
    /// The date that the specified capacity task was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The date that the specified capacity task successfully ran.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompletionDate")]
    public DateTimeOffset? CompletionDate { get; init; }

    /// <summary>
    /// The date that the specified capacity was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
