using System.Collections.Generic;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Requests.Catalog;

/// <summary>
/// The inputs of the ListCatalogItems operation.
/// </summary>
public sealed record ListCatalogItemsRequest
{
    public string? NextToken { get; init; }

    public int? MaxResults { get; init; }

    /// <summary>
    /// Filters the results by item class.
    /// </summary>
    public IReadOnlyList<ItemClassFilter>? ItemClassFilter { get; init; }

    /// <summary>
    /// Filters the results by storage option.
    /// </summary>
    public IReadOnlyList<SupportedStorageFilter>? SupportedStorageFilter { get; init; }

    /// <summary>
    /// Filters the results by EC2 family (for example, M5).
    /// </summary>
    public IReadOnlyList<string>? Ec2FamilyFilter { get; init; }
}
