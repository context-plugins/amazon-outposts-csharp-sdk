using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The power draw available at the hardware placement position for the rack.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PowerDrawKva>))]
public sealed class PowerDrawKva : OpenStringEnum<PowerDrawKva>
{
    private PowerDrawKva(string value) : base(value)
    {
    }

    public static readonly PowerDrawKva Power5Kva = new("POWER_5_KVA");

    public static readonly PowerDrawKva Power10Kva = new("POWER_10_KVA");

    public static readonly PowerDrawKva Power15Kva = new("POWER_15_KVA");

    public static readonly PowerDrawKva Power30Kva = new("POWER_30_KVA");

    public TResult Match<TResult>(Func<TResult> onPower5Kva,
        Func<TResult> onPower10Kva,
        Func<TResult> onPower15Kva,
        Func<TResult> onPower30Kva,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Power5Kva => onPower5Kva(),
            _ when this == Power10Kva => onPower10Kva(),
            _ when this == Power15Kva => onPower15Kva(),
            _ when this == Power30Kva => onPower30Kva(),
            _ => otherwise(Value)
        };

    public void Match(Action onPower5Kva,
        Action onPower10Kva,
        Action onPower15Kva,
        Action onPower30Kva,
        Action<string> otherwise)
    {
        if (this == Power5Kva) onPower5Kva();
        else if (this == Power10Kva) onPower10Kva();
        else if (this == Power15Kva) onPower15Kva();
        else if (this == Power30Kva) onPower30Kva();
        else otherwise(Value);
    }
}
