using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record ComputeAttributes
{
    /// <summary>
    /// The host ID of the Dedicated Host on the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("HostId")]
    public string? HostId { get; init; }

    /// <summary>
    /// The state. ACTIVE - The asset is available and can provide capacity for new compute resources. ISOLATED - The asset is undergoing maintenance and can't provide capacity for new compute resources. Existing compute resources on the asset are not affected. RETIRING - The underlying hardware for the asset is degraded. Capacity for new compute resources is reduced. Amazon Web Services sends notifications for resources that must be stopped before the asset can be replaced. INSTALLING - The asset is being installed and can't yet provide capacity for new compute resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("State")]
    public State? State { get; init; }

    /// <summary>
    /// A list of the names of instance families that are currently associated with a given asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceFamilies")]
    public IReadOnlyList<string>? InstanceFamilies { get; init; }

    /// <summary>
    /// The instance type capacities configured for this asset. This can be changed through a capacity task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceTypeCapacities")]
    public IReadOnlyList<AssetInstanceTypeCapacity>? InstanceTypeCapacities { get; init; }

    /// <summary>
    /// The maximum number of vCPUs possible for the specified asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaxVcpus")]
    public int? MaxVcpus { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ComputeAttributes? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return HostId.ValueEquals(other.HostId)
            && State.ValueEquals(other.State)
            && InstanceFamilies.ValueEquals(other.InstanceFamilies)
            && InstanceTypeCapacities.ValueEquals(other.InstanceTypeCapacities)
            && MaxVcpus.ValueEquals(other.MaxVcpus)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(HostId);
        hash.AddValue(State);
        hash.AddValue(InstanceFamilies);
        hash.AddValue(InstanceTypeCapacities);
        hash.AddValue(MaxVcpus);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
