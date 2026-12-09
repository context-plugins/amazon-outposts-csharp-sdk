using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Operations;

/// <summary>
/// The inputs of the CreateRenewal operation.
/// </summary>
public sealed record CreateRenewalRequest
{
    public RenewalsRequest? Body { get; init; }
}
