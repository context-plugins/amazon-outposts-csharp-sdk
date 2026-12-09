using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The rack scaling type supported by the catalog item. Valid values are SINGLE_RACK and MULTI_RACK.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RackScalingType>))]
public sealed class RackScalingType : OpenStringEnum<RackScalingType>
{
    private RackScalingType(string value) : base(value)
    {
    }

    public static readonly RackScalingType SingleRack = new("SINGLE_RACK");

    public static readonly RackScalingType MultiRack = new("MULTI_RACK");

    public TResult Match<TResult>(Func<TResult> onSingleRack,
        Func<TResult> onMultiRack,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SingleRack => onSingleRack(),
            _ when this == MultiRack => onMultiRack(),
            _ => otherwise(Value)
        };

    public void Match(Action onSingleRack, Action onMultiRack, Action<string> otherwise)
    {
        if (this == SingleRack) onSingleRack();
        else if (this == MultiRack) onMultiRack();
        else otherwise(Value);
    }
}
