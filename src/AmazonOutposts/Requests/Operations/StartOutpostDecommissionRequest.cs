using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the StartOutpostDecommission operation.
/// </summary>
public sealed record StartOutpostDecommissionRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost that you want to decommission.
    /// </summary>
    public required string OutpostIdentifier { get; init; }

    public OutpostsDecommissionRequest? Body { get; init; }
}
