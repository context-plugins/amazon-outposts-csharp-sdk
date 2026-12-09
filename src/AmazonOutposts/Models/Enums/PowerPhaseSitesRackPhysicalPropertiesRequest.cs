using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The power option that you can provide for hardware. Single-phase AC feed: 200 V to 277 V, 50 Hz or 60 Hz Three-phase AC feed: 346 V to 480 V, 50 Hz or 60 Hz
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PowerPhaseSitesRackPhysicalPropertiesRequest>))]
public sealed class PowerPhaseSitesRackPhysicalPropertiesRequest : OpenStringEnum<PowerPhaseSitesRackPhysicalPropertiesRequest>
{
    private PowerPhaseSitesRackPhysicalPropertiesRequest(string value) : base(value)
    {
    }

    public static readonly PowerPhaseSitesRackPhysicalPropertiesRequest SinglePhase = new("SINGLE_PHASE");

    public static readonly PowerPhaseSitesRackPhysicalPropertiesRequest ThreePhase = new("THREE_PHASE");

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
