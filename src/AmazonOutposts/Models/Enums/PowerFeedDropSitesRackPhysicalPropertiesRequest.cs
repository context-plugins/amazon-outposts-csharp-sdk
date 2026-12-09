using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// Indicates whether the power feed comes above or below the rack.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PowerFeedDropSitesRackPhysicalPropertiesRequest>))]
public sealed class PowerFeedDropSitesRackPhysicalPropertiesRequest : OpenStringEnum<PowerFeedDropSitesRackPhysicalPropertiesRequest>
{
    private PowerFeedDropSitesRackPhysicalPropertiesRequest(string value) : base(value)
    {
    }

    public static readonly PowerFeedDropSitesRackPhysicalPropertiesRequest AboveRack = new("ABOVE_RACK");

    public static readonly PowerFeedDropSitesRackPhysicalPropertiesRequest BelowRack = new("BELOW_RACK");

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
