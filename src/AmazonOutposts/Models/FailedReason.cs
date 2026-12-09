using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record FailedReason
{
    /// <summary>
    /// The failure code, if any, for a create or delete endpoint operation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ErrorCode")]
    public string? ErrorCode { get; init; }

    /// <summary>
    /// Additional error details describing the endpoint failure and recommended action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
