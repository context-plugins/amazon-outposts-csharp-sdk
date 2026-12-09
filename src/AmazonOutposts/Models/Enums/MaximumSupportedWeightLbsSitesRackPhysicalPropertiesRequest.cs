using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The maximum rack weight that this site can support. NO_LIMIT is over 2000lbs.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest>))]
public sealed class MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest : OpenStringEnum<MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest>
{
    private MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest(string value) : base(value)
    {
    }

    public static readonly MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest NoLimit = new("NO_LIMIT");

    public static readonly MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest Max1400Lbs = new("MAX_1400_LBS");

    public static readonly MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest Max1600Lbs = new("MAX_1600_LBS");

    public static readonly MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest Max1800Lbs = new("MAX_1800_LBS");

    public static readonly MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest Max2000Lbs = new("MAX_2000_LBS");

    public TResult Match<TResult>(Func<TResult> onNoLimit,
        Func<TResult> onMax1400Lbs,
        Func<TResult> onMax1600Lbs,
        Func<TResult> onMax1800Lbs,
        Func<TResult> onMax2000Lbs,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == NoLimit => onNoLimit(),
            _ when this == Max1400Lbs => onMax1400Lbs(),
            _ when this == Max1600Lbs => onMax1600Lbs(),
            _ when this == Max1800Lbs => onMax1800Lbs(),
            _ when this == Max2000Lbs => onMax2000Lbs(),
            _ => otherwise(Value)
        };

    public void Match(Action onNoLimit,
        Action onMax1400Lbs,
        Action onMax1600Lbs,
        Action onMax1800Lbs,
        Action onMax2000Lbs,
        Action<string> otherwise)
    {
        if (this == NoLimit) onNoLimit();
        else if (this == Max1400Lbs) onMax1400Lbs();
        else if (this == Max1600Lbs) onMax1600Lbs();
        else if (this == Max1800Lbs) onMax1800Lbs();
        else if (this == Max2000Lbs) onMax2000Lbs();
        else otherwise(Value);
    }
}
