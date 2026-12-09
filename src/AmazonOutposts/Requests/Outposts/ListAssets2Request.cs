using System.Collections.Generic;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Requests.Outposts;

/// <summary>
/// The inputs of the ListAssets2 operation.
/// </summary>
public sealed record ListAssets2Request
{
    /// <summary>
    /// The ID or the Amazon Resource Name (ARN) of the Outpost.
    /// </summary>
    public required string OutpostIdentifier { get; init; }

    /// <summary>
    /// Filters the results by the host ID of a Dedicated Host.
    /// </summary>
    public IReadOnlyList<string>? HostIdFilter { get; init; }

    public int? MaxResults { get; init; }

    public string? NextToken { get; init; }

    /// <summary>
    /// Filters the results by state.
    /// </summary>
    public IReadOnlyList<StatusFilter>? StatusFilter { get; init; }

    /// <summary>
    /// Filters the results by asset type. COMPUTE - Server asset used for customer compute STORAGE - Server asset used by storage services POWERSHELF - Powershelf assets SWITCH - Switch assets NETWORKING - Asset managed by Amazon Web Services for networking purposes
    /// </summary>
    public IReadOnlyList<AssetTypeFilter>? AssetTypeFilter { get; init; }
}
