namespace AmazonOutposts.Requests.S3Outposts;

/// <summary>
/// The inputs of the ListEndpoints operation.
/// </summary>
public sealed record ListEndpointsRequest
{
    /// <summary>
    /// If a previous response from this operation included a NextToken value, provide that value here to retrieve the next page of results.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of endpoints that will be returned in the response.
    /// </summary>
    public int? MaxResults { get; init; }
}
