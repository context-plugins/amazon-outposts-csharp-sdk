namespace AmazonOutposts.Requests.S3Outposts;

/// <summary>
/// The inputs of the ListSharedEndpoints operation.
/// </summary>
public sealed record ListSharedEndpointsRequest
{
    /// <summary>
    /// The ID of the Amazon Web Services Outpost.
    /// </summary>
    public required string OutpostId { get; init; }

    /// <summary>
    /// If a previous response from this operation included a NextToken value, you can provide that value here to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of endpoints that will be returned in the response.
    /// </summary>
    public int? MaxResults { get; init; }
}
