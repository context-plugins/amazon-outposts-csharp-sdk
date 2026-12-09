using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record GetCapacityTaskOutput
{
    /// <summary>
    /// ID of the capacity task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityTaskId")]
    public string? CapacityTaskId { get; init; }

    /// <summary>
    /// ID of the Outpost associated with the specified capacity task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostId")]
    public string? OutpostId { get; init; }

    /// <summary>
    /// ID of the Amazon Web Services Outposts order associated with the specified capacity task.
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
    /// List of instance pools requested in the capacity task.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedInstancePools")]
    public IReadOnlyList<InstanceTypeCapacity>? RequestedInstancePools { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("InstancesToExclude")]
    public InstancesToExclude? InstancesToExclude { get; init; }

    /// <summary>
    /// Performs a dry run to determine if you are above or below instance capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DryRun")]
    public bool? DryRun { get; init; }

    /// <summary>
    /// Status of the capacity task. A capacity task can have one of the following statuses: REQUESTED - The capacity task was created and is awaiting the next step by Amazon Web Services Outposts. IN_PROGRESS - The capacity task is running and cannot be cancelled. FAILED - The capacity task could not be completed. COMPLETED - The capacity task has completed successfully. WAITING_FOR_EVACUATION - The capacity task requires capacity to run. You must stop the recommended EC2 running instances to free up capacity for the task to run. CANCELLATION_IN_PROGRESS - The capacity task has been cancelled and is
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityTaskStatus")]
    public CapacityTaskStatusGetCapacityTaskOutput? CapacityTaskStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Failed")]
    public CapacityTaskFailure? Failed { get; init; }

    /// <summary>
    /// The date the capacity task was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationDate")]
    public DateTimeOffset? CreationDate { get; init; }

    /// <summary>
    /// The date the capacity task ran successfully.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CompletionDate")]
    public DateTimeOffset? CompletionDate { get; init; }

    /// <summary>
    /// The date the capacity task was last modified.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LastModifiedDate")]
    public DateTimeOffset? LastModifiedDate { get; init; }

    /// <summary>
    /// User-specified option in case an instance is blocking the capacity task from running. Shows one of the following options: WAIT_FOR_EVACUATION - Checks every 10 minutes over 48 hours to determine if instances have stopped and capacity is available to complete the task. FAIL_TASK - The capacity task fails.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("TaskActionOnBlockingInstances")]
    public TaskActionOnBlockingInstances? TaskActionOnBlockingInstances { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetCapacityTaskOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CapacityTaskId.ValueEquals(other.CapacityTaskId)
            && OutpostId.ValueEquals(other.OutpostId)
            && OrderId.ValueEquals(other.OrderId)
            && AssetId.ValueEquals(other.AssetId)
            && RequestedInstancePools.ValueEquals(other.RequestedInstancePools)
            && InstancesToExclude.ValueEquals(other.InstancesToExclude)
            && DryRun.ValueEquals(other.DryRun)
            && CapacityTaskStatus.ValueEquals(other.CapacityTaskStatus)
            && Failed.ValueEquals(other.Failed)
            && CreationDate.ValueEquals(other.CreationDate)
            && CompletionDate.ValueEquals(other.CompletionDate)
            && LastModifiedDate.ValueEquals(other.LastModifiedDate)
            && TaskActionOnBlockingInstances.ValueEquals(other.TaskActionOnBlockingInstances)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CapacityTaskId);
        hash.AddValue(OutpostId);
        hash.AddValue(OrderId);
        hash.AddValue(AssetId);
        hash.AddValue(RequestedInstancePools);
        hash.AddValue(InstancesToExclude);
        hash.AddValue(DryRun);
        hash.AddValue(CapacityTaskStatus);
        hash.AddValue(Failed);
        hash.AddValue(CreationDate);
        hash.AddValue(CompletionDate);
        hash.AddValue(LastModifiedDate);
        hash.AddValue(TaskActionOnBlockingInstances);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
