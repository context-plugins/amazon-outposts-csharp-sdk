using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Capacity;

/// <summary>
/// The inputs of the StartCapacityTask operation.
/// </summary>
public sealed record StartCapacityTaskRequest
{
    /// <summary>
    /// The ID or ARN of the Outposts associated with the specified capacity task.
    /// </summary>
    public required string OutpostIdentifier { get; init; }

    public OutpostsCapacityRequest? Body { get; init; }
}
