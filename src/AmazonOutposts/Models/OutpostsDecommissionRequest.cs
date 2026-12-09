using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record OutpostsDecommissionRequest
{
    /// <summary>
    /// Validates the request without starting the decommission process.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ValidateOnly")]
    public bool? ValidateOnly { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
