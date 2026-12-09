using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The result of the pricing request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PricingResult>))]
public sealed class PricingResult : OpenStringEnum<PricingResult>
{
    private PricingResult(string value) : base(value)
    {
    }

    public static readonly PricingResult Priced = new("PRICED");

    public static readonly PricingResult UnableToPrice = new("UNABLE_TO_PRICE");

    public TResult Match<TResult>(Func<TResult> onPriced,
        Func<TResult> onUnableToPrice,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Priced => onPriced(),
            _ when this == UnableToPrice => onUnableToPrice(),
            _ => otherwise(Value)
        };

    public void Match(Action onPriced, Action onUnableToPrice, Action<string> otherwise)
    {
        if (this == Priced) onPriced();
        else if (this == UnableToPrice) onUnableToPrice();
        else otherwise(Value);
    }
}
