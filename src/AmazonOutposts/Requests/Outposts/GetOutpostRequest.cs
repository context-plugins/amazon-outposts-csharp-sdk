namespace AmazonOutposts.Requests.Outposts;

/// <summary>
/// The inputs of the GetOutpost operation.
/// </summary>
public sealed record GetOutpostRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    public required string OutpostId { get; init; }
}
