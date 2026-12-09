using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the CreatePrivateConnectivityConfig operation.
/// </summary>
public sealed record CreatePrivateConnectivityConfigRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    public required string OutpostId { get; init; }

    public OutpostsPrivateConnectivityRequest? Body { get; init; }
}
