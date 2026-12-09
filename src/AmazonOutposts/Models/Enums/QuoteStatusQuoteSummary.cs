using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of the quote.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuoteStatusQuoteSummary>))]
public sealed class QuoteStatusQuoteSummary : OpenStringEnum<QuoteStatusQuoteSummary>
{
    private QuoteStatusQuoteSummary(string value) : base(value)
    {
    }

    public static readonly QuoteStatusQuoteSummary Created = new("CREATED");

    public static readonly QuoteStatusQuoteSummary OrderSubmitted = new("ORDER_SUBMITTED");

    public static readonly QuoteStatusQuoteSummary Expired = new("EXPIRED");

    public TResult Match<TResult>(Func<TResult> onCreated,
        Func<TResult> onOrderSubmitted,
        Func<TResult> onExpired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Created => onCreated(),
            _ when this == OrderSubmitted => onOrderSubmitted(),
            _ when this == Expired => onExpired(),
            _ => otherwise(Value)
        };

    public void Match(Action onCreated, Action onOrderSubmitted, Action onExpired, Action<string> otherwise)
    {
        if (this == Created) onCreated();
        else if (this == OrderSubmitted) onOrderSubmitted();
        else if (this == Expired) onExpired();
        else otherwise(Value);
    }
}
