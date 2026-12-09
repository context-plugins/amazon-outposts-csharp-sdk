using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of the quote. CREATED - The quote has been created and is available for review. ORDER_SUBMITTED - An order has been submitted for the quote. EXPIRED - The quote has expired and can no longer be used to submit an order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuoteStatus>))]
public sealed class QuoteStatus : OpenStringEnum<QuoteStatus>
{
    private QuoteStatus(string value) : base(value)
    {
    }

    public static readonly QuoteStatus Created = new("CREATED");

    public static readonly QuoteStatus OrderSubmitted = new("ORDER_SUBMITTED");

    public static readonly QuoteStatus Expired = new("EXPIRED");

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
