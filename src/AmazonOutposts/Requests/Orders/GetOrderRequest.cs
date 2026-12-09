namespace AmazonOutposts.Requests.Orders;

/// <summary>
/// The inputs of the GetOrder operation.
/// </summary>
public sealed record GetOrderRequest
{
    /// <summary>
    /// The ID of the order.
    /// </summary>
    public required string OrderId { get; init; }
}
