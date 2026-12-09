namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the GetRenewalPricing operation.
/// </summary>
public sealed record GetRenewalPricingRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    public required string OutpostIdentifier { get; init; }
}
