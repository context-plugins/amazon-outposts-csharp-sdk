using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The power option that you can provide for hardware.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PowerPhase>))]
public sealed class PowerPhase : OpenStringEnum<PowerPhase>
{
    private PowerPhase(string value) : base(value)
    {
    }

    public static readonly PowerPhase SinglePhase = new("SINGLE_PHASE");

    public static readonly PowerPhase ThreePhase = new("THREE_PHASE");

    public TResult Match<TResult>(Func<TResult> onSinglePhase,
        Func<TResult> onThreePhase,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SinglePhase => onSinglePhase(),
            _ when this == ThreePhase => onThreePhase(),
            _ => otherwise(Value)
        };

    public void Match(Action onSinglePhase, Action onThreePhase, Action<string> otherwise)
    {
        if (this == SinglePhase) onSinglePhase();
        else if (this == ThreePhase) onThreePhase();
        else otherwise(Value);
    }
}
