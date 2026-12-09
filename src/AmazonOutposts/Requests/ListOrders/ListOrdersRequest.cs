namespace AmazonOutposts.Requests.ListOrders;

/// <summary>
/// The inputs of the ListOrdersInvoke operation.
/// </summary>
public sealed record ListOrdersRequest
{
    /// <summary>
    /// The ID or the Amazon Resource Name (ARN) of the Outpost.
    /// </summary>
    public string? OutpostIdentifierFilter { get; init; }

    public string? NextToken { get; init; }

    public int? MaxResults { get; init; }
}
