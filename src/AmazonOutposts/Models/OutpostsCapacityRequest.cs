using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record OutpostsCapacityRequest
{
    /// <summary>
    /// The ID of the Amazon Web Services Outposts order associated with the specified capacity task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderId")]
    public string? OrderId { get; init; }

    /// <summary>
    /// The ID of the Outpost asset. An Outpost asset can be a single server within an Outposts rack or an Outposts server configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssetId")]
    public string? AssetId { get; init; }

    /// <summary>
    /// The instance pools specified in the capacity task.
    /// </summary>
    [JsonPropertyName("InstancePools")]
    public required IReadOnlyList<InstanceTypeCapacity> InstancePools
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancesToExclude")]
    public InstancesToExclude? InstancesToExclude { get; init; }

    /// <summary>
    /// You can request a dry run to determine if the instance type and instance size changes is above or below available instance capacity. Requesting a dry run does not make any changes to your plan.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Specify one of the following options in case an instance is blocking the capacity task from running. WAIT_FOR_EVACUATION - Checks every 10 minutes over 48 hours to determine if instances have stopped and capacity is available to complete the task. FAIL_TASK - The capacity task fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskActionOnBlockingInstances")]
    public TaskActionOnBlockingInstancesOutpostsCapacityRequest? TaskActionOnBlockingInstances { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OutpostsCapacityRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OrderId.ValueEquals(other.OrderId)
            && AssetId.ValueEquals(other.AssetId)
            && InstancePools.ValueEquals(other.InstancePools)
            && InstancesToExclude.ValueEquals(other.InstancesToExclude)
            && DryRun.ValueEquals(other.DryRun)
            && TaskActionOnBlockingInstances.ValueEquals(other.TaskActionOnBlockingInstances)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OrderId);
        hash.AddValue(AssetId);
        hash.AddValue(InstancePools);
        hash.AddValue(InstancesToExclude);
        hash.AddValue(DryRun);
        hash.AddValue(TaskActionOnBlockingInstances);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
