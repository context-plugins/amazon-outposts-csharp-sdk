namespace AmazonOutposts.Requests.Quotes;

/// <summary>
/// The inputs of the ListQuotes operation.
/// </summary>
public sealed record ListQuotesRequest
{
    /// <summary>
    /// The pagination token.
    /// </summary>
    public string? NextToken { get; init; }

    /// <summary>
    /// The maximum page size.
    /// </summary>
    public int? MaxResults { get; init; }
}
