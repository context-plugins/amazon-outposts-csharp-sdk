namespace AmazonOutposts.Requests.S3Outposts;

/// <summary>
/// The inputs of the ListOutpostsWithS3 operation.
/// </summary>
public sealed record ListOutpostsWithS3Request
{
    /// <summary>
    /// When you can get additional results from the ListOutpostsWithS3 call, a NextToken parameter is returned in the output. You can then pass in a subsequent command to the NextToken parameter to continue listing additional Outposts.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum number of Outposts to return. The limit is 100.
    /// </summary>
    public int? MaxResults { get; init; }
}
