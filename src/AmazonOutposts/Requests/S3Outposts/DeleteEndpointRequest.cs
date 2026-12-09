namespace AmazonOutposts.Requests.S3Outposts;

/// <summary>
/// The inputs of the DeleteEndpoint operation.
/// </summary>
public sealed record DeleteEndpointRequest
{
    /// <summary>
    /// The ID of the endpoint.
    /// </summary>
    public required string EndpointId { get; init; }

    /// <summary>
    /// The ID of the Outposts.
    /// </summary>
    public required string OutpostId { get; init; }
}
