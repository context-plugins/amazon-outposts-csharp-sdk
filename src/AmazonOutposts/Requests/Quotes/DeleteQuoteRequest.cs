namespace AmazonOutposts.Requests.Quotes;

/// <summary>
/// The inputs of the DeleteQuote operation.
/// </summary>
public sealed record DeleteQuoteRequest
{
    /// <summary>
    /// The ID of the quote.
    /// </summary>
    public required string QuoteIdentifier { get; init; }
}
