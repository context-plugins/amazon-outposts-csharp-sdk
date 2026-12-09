namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the GetOutpostSupportedInstanceTypes operation.
/// </summary>
public sealed record GetOutpostSupportedInstanceTypesRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    public required string OutpostIdentifier { get; init; }

    /// <summary>
    /// The ID for the Amazon Web Services Outposts order.
    /// </summary>
    public string? OrderId { get; init; }

    /// <summary>
    /// The ID of the Outpost asset. An Outpost asset can be a single server within an Outposts rack or an Outposts server configuration.
    /// </summary>
    public string? AssetId { get; init; }

    public int? MaxResults { get; init; }

    public string? NextToken { get; init; }
}
