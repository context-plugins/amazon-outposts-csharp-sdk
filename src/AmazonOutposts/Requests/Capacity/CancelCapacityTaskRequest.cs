namespace AmazonOutposts.Requests.Capacity;

/// <summary>
/// The inputs of the CancelCapacityTask operation.
/// </summary>
public sealed record CancelCapacityTaskRequest
{
    /// <summary>
    /// ID of the capacity task that you want to cancel.
    /// </summary>
    public required string CapacityTaskId { get; init; }

    /// <summary>
    /// ID or ARN of the Outpost associated with the capacity task that you want to cancel.
    /// </summary>
    public required string OutpostIdentifier { get; init; }
}
