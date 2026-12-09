namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the ListBlockingInstancesForCapacityTask operation.
/// </summary>
public sealed record ListBlockingInstancesForCapacityTaskRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost associated with the specified capacity task.
    /// </summary>
    public required string OutpostIdentifier { get; init; }

    /// <summary>
    /// The ID of the capacity task.
    /// </summary>
    public required string CapacityTaskId { get; init; }

    public int? MaxResults { get; init; }

    public string? NextToken { get; init; }
}
