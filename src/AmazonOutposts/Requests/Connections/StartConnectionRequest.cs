using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Connections;

/// <summary>
/// The inputs of the StartConnection operation.
/// </summary>
public sealed record StartConnectionRequest
{
    public ConnectionsRequest? Body { get; init; }
}
