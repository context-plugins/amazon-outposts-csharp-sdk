namespace AmazonOutposts.Requests.Orders;

/// <summary>
/// The inputs of the CancelOrder operation.
/// </summary>
public sealed record CancelOrderRequest
{
    /// <summary>
    /// The ID of the order.
    /// </summary>
    public required string OrderId { get; init; }
}
