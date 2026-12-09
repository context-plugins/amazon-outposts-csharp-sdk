using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The currency of the subscription price. Currently only USD is supported.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CurrencySubscription>))]
public sealed class CurrencySubscription : OpenStringEnum<CurrencySubscription>
{
    private CurrencySubscription(string value) : base(value)
    {
    }

    public static readonly CurrencySubscription Usd = new("USD");

    public TResult Match<TResult>(Func<TResult> onUsd, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Usd => onUsd(),
            _ => otherwise(Value)
        };

    public void Match(Action onUsd, Action<string> otherwise)
    {
        if (this == Usd) onUsd();
        else otherwise(Value);
    }
}
