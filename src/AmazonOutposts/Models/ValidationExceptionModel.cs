using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record ValidationExceptionModel
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Message")]
    public string? Message { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
