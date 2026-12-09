namespace AmazonOutposts.Requests.Quotes;

/// <summary>
/// The inputs of the GetQuote operation.
/// </summary>
public sealed record GetQuoteRequest
{
    /// <summary>
    /// The ID of the quote.
    /// </summary>
    public required string QuoteIdentifier { get; init; }
}
