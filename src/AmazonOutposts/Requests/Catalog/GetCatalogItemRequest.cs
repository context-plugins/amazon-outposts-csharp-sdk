namespace AmazonOutposts.Requests.Catalog;

/// <summary>
/// The inputs of the GetCatalogItem operation.
/// </summary>
public sealed record GetCatalogItemRequest
{
    /// <summary>
    /// The ID of the catalog item.
    /// </summary>
    public required string CatalogItemId { get; init; }
}
