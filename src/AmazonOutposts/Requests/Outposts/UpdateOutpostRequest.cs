using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Outposts;

/// <summary>
/// The inputs of the UpdateOutpost operation.
/// </summary>
public sealed record UpdateOutpostRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    public required string OutpostId { get; init; }

    public OutpostsRequestUpdateOutpost? Body { get; init; }
}
