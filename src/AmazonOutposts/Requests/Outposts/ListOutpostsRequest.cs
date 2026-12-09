using System.Collections.Generic;

namespace AmazonOutposts.Requests.Outposts;

/// <summary>
/// The inputs of the ListOutposts operation.
/// </summary>
public sealed record ListOutpostsRequest
{
    public string? NextToken { get; init; }

    public int? MaxResults { get; init; }

    /// <summary>
    /// Filters the results by the lifecycle status.
    /// </summary>
    public IReadOnlyList<string>? LifeCycleStatusFilter { get; init; }

    /// <summary>
    /// Filters the results by Availability Zone (for example, us-east-1a).
    /// </summary>
    public IReadOnlyList<string>? AvailabilityZoneFilter { get; init; }

    /// <summary>
    /// Filters the results by AZ ID (for example, use1-az1).
    /// </summary>
    public IReadOnlyList<string>? AvailabilityZoneIdFilter { get; init; }
}
