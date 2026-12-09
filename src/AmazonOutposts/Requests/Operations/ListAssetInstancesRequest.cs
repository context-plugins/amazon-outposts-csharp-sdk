using System.Collections.Generic;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the ListAssetInstances operation.
/// </summary>
public sealed record ListAssetInstancesRequest
{
    /// <summary>
    /// The ID of the Outpost.
    /// </summary>
    public required string OutpostIdentifier { get; init; }

    /// <summary>
    /// Filters the results by asset ID.
    /// </summary>
    public IReadOnlyList<string>? AssetIdFilter { get; init; }

    /// <summary>
    /// Filters the results by instance ID.
    /// </summary>
    public IReadOnlyList<string>? InstanceTypeFilter { get; init; }

    /// <summary>
    /// Filters the results by account ID.
    /// </summary>
    public IReadOnlyList<string>? AccountIdFilter { get; init; }

    /// <summary>
    /// Filters the results by Amazon Web Services service.
    /// </summary>
    public IReadOnlyList<AwsServiceFilter>? AwsServiceFilter { get; init; }

    public int? MaxResults { get; init; }

    public string? NextToken { get; init; }
}
