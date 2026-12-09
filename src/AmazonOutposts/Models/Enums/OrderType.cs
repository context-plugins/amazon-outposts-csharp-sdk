using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OrderType>))]
public sealed class OrderType : OpenStringEnum<OrderType>
{
    private OrderType(string value) : base(value)
    {
    }

    public static readonly OrderType Outpost = new("OUTPOST");

    public static readonly OrderType Replacement = new("REPLACEMENT");

    public TResult Match<TResult>(Func<TResult> onOutpost,
        Func<TResult> onReplacement,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Outpost => onOutpost(),
            _ when this == Replacement => onReplacement(),
            _ => otherwise(Value)
        };

    public void Match(Action onOutpost, Action onReplacement, Action<string> otherwise)
    {
        if (this == Outpost) onOutpost();
        else if (this == Replacement) onReplacement();
        else otherwise(Value);
    }
}
