namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the GetOutpostBillingInformation operation.
/// </summary>
public sealed record GetOutpostBillingInformationRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    public required string OutpostIdentifier { get; init; }

    public string? NextToken { get; init; }

    public int? MaxResults { get; init; }
}
