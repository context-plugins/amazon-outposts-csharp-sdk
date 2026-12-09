using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Orders;

/// <summary>
/// The inputs of the CreateOrder operation.
/// </summary>
public sealed record CreateOrderRequest
{
    public OrdersRequest? Body { get; init; }
}
