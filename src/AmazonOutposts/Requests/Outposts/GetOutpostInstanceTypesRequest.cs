namespace AmazonOutposts.Requests.Outposts;

/// <summary>
/// The inputs of the GetOutpostInstanceTypes operation.
/// </summary>
public sealed record GetOutpostInstanceTypesRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    public required string OutpostId { get; init; }

    public string? NextToken { get; init; }

    public int? MaxResults { get; init; }
}
