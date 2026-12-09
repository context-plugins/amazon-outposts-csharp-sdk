using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Outposts;

/// <summary>
/// The inputs of the CreateOutpost operation.
/// </summary>
public sealed record CreateOutpostRequest
{
    public OutpostsRequest? Body { get; init; }
}
