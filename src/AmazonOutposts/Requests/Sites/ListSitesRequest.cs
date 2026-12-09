using System.Collections.Generic;

namespace AmazonOutposts.Requests.Sites;

/// <summary>
/// The inputs of the ListSites operation.
/// </summary>
public sealed record ListSitesRequest
{
    public string? NextToken { get; init; }

    public int? MaxResults { get; init; }

    /// <summary>
    /// Filters the results by country code.
    /// </summary>
    public IReadOnlyList<string>? OperatingAddressCountryCodeFilter { get; init; }

    /// <summary>
    /// Filters the results by state or region.
    /// </summary>
    public IReadOnlyList<string>? OperatingAddressStateOrRegionFilter { get; init; }

    /// <summary>
    /// Filters the results by city.
    /// </summary>
    public IReadOnlyList<string>? OperatingAddressCityFilter { get; init; }
}
