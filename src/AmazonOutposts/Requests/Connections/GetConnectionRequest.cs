namespace AmazonOutposts.Requests.Connections;

/// <summary>
/// The inputs of the GetConnection operation.
/// </summary>
public sealed record GetConnectionRequest
{
    /// <summary>
    /// The ID of the connection.
    /// </summary>
    public required string ConnectionId { get; init; }
}
