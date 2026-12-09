namespace AmazonOutposts.Requests.Outposts;

/// <summary>
/// The inputs of the DeleteOutpost operation.
/// </summary>
public sealed record DeleteOutpostRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    public required string OutpostId { get; init; }
}
