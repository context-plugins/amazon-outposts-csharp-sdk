using AmazonOutposts.Models;

namespace AmazonOutposts.Requests.Quotes;

/// <summary>
/// The inputs of the UpdateQuote operation.
/// </summary>
public sealed record UpdateQuoteRequest
{
    /// <summary>
    /// The ID of the quote.
    /// </summary>
    public required string QuoteIdentifier { get; init; }

    public QuotesRequestUpdateQuote? Body { get; init; }
}
