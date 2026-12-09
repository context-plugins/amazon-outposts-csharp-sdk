using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<RequestedPaymentTerm>))]
public sealed class RequestedPaymentTerm : OpenStringEnum<RequestedPaymentTerm>
{
    private RequestedPaymentTerm(string value) : base(value)
    {
    }

    public static readonly RequestedPaymentTerm ThreeYears = new("THREE_YEARS");

    public static readonly RequestedPaymentTerm OneYear = new("ONE_YEAR");

    public static readonly RequestedPaymentTerm FiveYears = new("FIVE_YEARS");

    public TResult Match<TResult>(Func<TResult> onThreeYears,
        Func<TResult> onOneYear,
        Func<TResult> onFiveYears,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ThreeYears => onThreeYears(),
            _ when this == OneYear => onOneYear(),
            _ when this == FiveYears => onFiveYears(),
            _ => otherwise(Value)
        };

    public void Match(Action onThreeYears, Action onOneYear, Action onFiveYears, Action<string> otherwise)
    {
        if (this == ThreeYears) onThreeYears();
        else if (this == OneYear) onOneYear();
        else if (this == FiveYears) onFiveYears();
        else otherwise(Value);
    }
}
