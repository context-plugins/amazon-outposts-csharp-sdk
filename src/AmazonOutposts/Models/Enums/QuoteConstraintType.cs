using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of constraint. Valid values are RACK_MAXIMUM, RACK_MAX_POWER_KVA, RACK_MAX_WEIGHT_LBS, and RACK_SPACE_CONSTRAINED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuoteConstraintType>))]
public sealed class QuoteConstraintType : OpenStringEnum<QuoteConstraintType>
{
    private QuoteConstraintType(string value) : base(value)
    {
    }

    public static readonly QuoteConstraintType RackMaximum = new("RACK_MAXIMUM");

    public static readonly QuoteConstraintType RackMaxPowerKva = new("RACK_MAX_POWER_KVA");

    public static readonly QuoteConstraintType RackMaxWeightLbs = new("RACK_MAX_WEIGHT_LBS");

    public static readonly QuoteConstraintType RackSpaceConstrained = new("RACK_SPACE_CONSTRAINED");

    public TResult Match<TResult>(Func<TResult> onRackMaximum,
        Func<TResult> onRackMaxPowerKva,
        Func<TResult> onRackMaxWeightLbs,
        Func<TResult> onRackSpaceConstrained,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == RackMaximum => onRackMaximum(),
            _ when this == RackMaxPowerKva => onRackMaxPowerKva(),
            _ when this == RackMaxWeightLbs => onRackMaxWeightLbs(),
            _ when this == RackSpaceConstrained => onRackSpaceConstrained(),
            _ => otherwise(Value)
        };

    public void Match(Action onRackMaximum,
        Action onRackMaxPowerKva,
        Action onRackMaxWeightLbs,
        Action onRackSpaceConstrained,
        Action<string> otherwise)
    {
        if (this == RackMaximum) onRackMaximum();
        else if (this == RackMaxPowerKva) onRackMaxPowerKva();
        else if (this == RackMaxWeightLbs) onRackMaxWeightLbs();
        else if (this == RackSpaceConstrained) onRackSpaceConstrained();
        else otherwise(Value);
    }
}
