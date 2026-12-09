namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the GetPrivateConnectivityConfig operation.
/// </summary>
public sealed record GetPrivateConnectivityConfigRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    public required string OutpostId { get; init; }
}
