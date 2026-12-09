namespace AmazonOutposts.Requests.Capacity;

/// <summary>
/// The inputs of the GetCapacityTask operation.
/// </summary>
public sealed record GetCapacityTaskRequest
{
    /// <summary>
    /// ID of the capacity task.
    /// </summary>
    public required string CapacityTaskId { get; init; }

    /// <summary>
    /// ID or ARN of the Outpost associated with the specified capacity task.
    /// </summary>
    public required string OutpostIdentifier { get; init; }
}
