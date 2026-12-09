using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The rack scaling type. Valid values are SINGLE_RACK for single-rack Outposts and MULTI_RACK for multi-rack Outposts that can expand across multiple racks.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RackScalingTypeAwsOutpostsOutpostsApi>))]
public sealed class RackScalingTypeAwsOutpostsOutpostsApi : OpenStringEnum<RackScalingTypeAwsOutpostsOutpostsApi>
{
    private RackScalingTypeAwsOutpostsOutpostsApi(string value) : base(value)
    {
    }

    public static readonly RackScalingTypeAwsOutpostsOutpostsApi SingleRack = new("SINGLE_RACK");

    public static readonly RackScalingTypeAwsOutpostsOutpostsApi MultiRack = new("MULTI_RACK");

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
