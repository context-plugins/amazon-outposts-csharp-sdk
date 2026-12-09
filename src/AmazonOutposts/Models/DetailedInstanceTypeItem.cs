using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record DetailedInstanceTypeItem
{
    /// <summary>
    /// The instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// The number of default VCPUs in the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VCPUs")]
    public int? VcpUs { get; init; }

    /// <summary>
    /// The memory size of the instance type, in MiB.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MemoryInMib")]
    public int? MemoryInMib { get; init; }

    /// <summary>
    /// The network performance of the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkPerformance")]
    public string? NetworkPerformance { get; init; }

    /// <summary>
    /// The supported form factor and Outpost generation configurations for the instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FormFactorConfigs")]
    public IReadOnlyList<FormFactorConfig>? FormFactorConfigs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DetailedInstanceTypeItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceType.ValueEquals(other.InstanceType)
            && VcpUs.ValueEquals(other.VcpUs)
            && MemoryInMib.ValueEquals(other.MemoryInMib)
            && NetworkPerformance.ValueEquals(other.NetworkPerformance)
            && FormFactorConfigs.ValueEquals(other.FormFactorConfigs)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceType);
        hash.AddValue(VcpUs);
        hash.AddValue(MemoryInMib);
        hash.AddValue(NetworkPerformance);
        hash.AddValue(FormFactorConfigs);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
