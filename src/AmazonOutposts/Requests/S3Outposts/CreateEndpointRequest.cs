using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.S3Outposts;

/// <summary>
/// The inputs of the CreateEndpoint operation.
/// </summary>
public sealed record CreateEndpointRequest
{
    public S3OutpostsCreateEndpointRequest? Body { get; init; }
}
