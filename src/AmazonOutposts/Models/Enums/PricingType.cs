using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of pricing model.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PricingType>))]
public sealed class PricingType : OpenStringEnum<PricingType>
{
    private PricingType(string value) : base(value)
    {
    }

    public static readonly PricingType Subscription = new("SUBSCRIPTION");

    public TResult Match<TResult>(Func<TResult> onSubscription, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Subscription => onSubscription(),
            _ => otherwise(Value)
        };

    public void Match(Action onSubscription, Action<string> otherwise)
    {
        if (this == Subscription) onSubscription();
        else otherwise(Value);
    }
}
