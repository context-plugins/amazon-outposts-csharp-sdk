using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record StartConnectionResponse
{
    /// <summary>
    /// The ID of the connection.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ConnectionId")]
    public string? ConnectionId { get; init; }

    /// <summary>
    /// The underlay IP address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UnderlayIpAddress")]
    public string? UnderlayIpAddress { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
