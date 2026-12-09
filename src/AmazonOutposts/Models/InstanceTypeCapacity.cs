using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record InstanceTypeCapacity
{
    /// <summary>
    /// The instance type of the hosts.
    /// </summary>
    [JsonPropertyName("InstanceType")]
    public required string InstanceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The number of instances for the specified instance type.
    /// </summary>
    [JsonPropertyName("Count")]
    public required int Count { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
