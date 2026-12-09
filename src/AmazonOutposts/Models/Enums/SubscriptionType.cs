using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of subscription which can be one of the following: ORIGINAL - The first order on the Amazon Web Services Outposts. RENEWAL - Renewal requests, both month to month and longer term. CAPACITY_INCREASE - Capacity scaling orders.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SubscriptionType>))]
public sealed class SubscriptionType : OpenStringEnum<SubscriptionType>
{
    private SubscriptionType(string value) : base(value)
    {
    }

    public static readonly SubscriptionType Original = new("ORIGINAL");

    public static readonly SubscriptionType Renewal = new("RENEWAL");

    public static readonly SubscriptionType CapacityIncrease = new("CAPACITY_INCREASE");

    public TResult Match<TResult>(Func<TResult> onOriginal,
        Func<TResult> onRenewal,
        Func<TResult> onCapacityIncrease,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Original => onOriginal(),
            _ when this == Renewal => onRenewal(),
            _ when this == CapacityIncrease => onCapacityIncrease(),
            _ => otherwise(Value)
        };

    public void Match(Action onOriginal, Action onRenewal, Action onCapacityIncrease, Action<string> otherwise)
    {
        if (this == Original) onOriginal();
        else if (this == Renewal) onRenewal();
        else if (this == CapacityIncrease) onCapacityIncrease();
        else otherwise(Value);
    }
}
