using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The position of the power feed.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PowerFeedDrop>))]
public sealed class PowerFeedDrop : OpenStringEnum<PowerFeedDrop>
{
    private PowerFeedDrop(string value) : base(value)
    {
    }

    public static readonly PowerFeedDrop AboveRack = new("ABOVE_RACK");

    public static readonly PowerFeedDrop BelowRack = new("BELOW_RACK");

    public TResult Match<TResult>(Func<TResult> onAboveRack,
        Func<TResult> onBelowRack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AboveRack => onAboveRack(),
            _ when this == BelowRack => onBelowRack(),
            _ => otherwise(Value)
        };

    public void Match(Action onAboveRack, Action onBelowRack, Action<string> otherwise)
    {
        if (this == AboveRack) onAboveRack();
        else if (this == BelowRack) onBelowRack();
        else otherwise(Value);
    }
}
