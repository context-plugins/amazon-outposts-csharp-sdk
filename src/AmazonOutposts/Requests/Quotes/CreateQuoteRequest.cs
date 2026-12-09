using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Quotes;

/// <summary>
/// The inputs of the CreateQuote operation.
/// </summary>
public sealed record CreateQuoteRequest
{
    public QuotesRequest? Body { get; init; }
}
