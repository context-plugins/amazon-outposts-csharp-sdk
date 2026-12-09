using System.Collections.Generic;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Requests.Capacity;

/// <summary>
/// The inputs of the ListCapacityTasks operation.
/// </summary>
public sealed record ListCapacityTasksRequest
{
    /// <summary>
    /// Filters the results by an Outpost ID or an Outpost ARN.
    /// </summary>
    public string? OutpostIdentifierFilter { get; init; }

    public int? MaxResults { get; init; }

    public string? NextToken { get; init; }

    /// <summary>
    /// A list of statuses. For example, REQUESTED or WAITING_FOR_EVACUATION.
    /// </summary>
    public IReadOnlyList<CapacityTaskStatusFilter>? CapacityTaskStatusFilter { get; init; }
}
