using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The payment option for the order.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentOptionAwsOutpostsOrdersApi>))]
public sealed class PaymentOptionAwsOutpostsOrdersApi : OpenStringEnum<PaymentOptionAwsOutpostsOrdersApi>
{
    private PaymentOptionAwsOutpostsOrdersApi(string value) : base(value)
    {
    }

    public static readonly PaymentOptionAwsOutpostsOrdersApi AllUpfront = new("ALL_UPFRONT");

    public static readonly PaymentOptionAwsOutpostsOrdersApi NoUpfront = new("NO_UPFRONT");

    public static readonly PaymentOptionAwsOutpostsOrdersApi PartialUpfront = new("PARTIAL_UPFRONT");

    public TResult Match<TResult>(Func<TResult> onAllUpfront,
        Func<TResult> onNoUpfront,
        Func<TResult> onPartialUpfront,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == AllUpfront => onAllUpfront(),
            _ when this == NoUpfront => onNoUpfront(),
            _ when this == PartialUpfront => onPartialUpfront(),
            _ => otherwise(Value)
        };

    public void Match(Action onAllUpfront, Action onNoUpfront, Action onPartialUpfront, Action<string> otherwise)
    {
        if (this == AllUpfront) onAllUpfront();
        else if (this == NoUpfront) onNoUpfront();
        else if (this == PartialUpfront) onPartialUpfront();
        else otherwise(Value);
    }
}
