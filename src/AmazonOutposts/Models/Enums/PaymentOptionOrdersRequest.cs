using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The payment option.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentOptionOrdersRequest>))]
public sealed class PaymentOptionOrdersRequest : OpenStringEnum<PaymentOptionOrdersRequest>
{
    private PaymentOptionOrdersRequest(string value) : base(value)
    {
    }

    public static readonly PaymentOptionOrdersRequest AllUpfront = new("ALL_UPFRONT");

    public static readonly PaymentOptionOrdersRequest NoUpfront = new("NO_UPFRONT");

    public static readonly PaymentOptionOrdersRequest PartialUpfront = new("PARTIAL_UPFRONT");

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
