using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The payment term.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PaymentTerm>))]
public sealed class PaymentTerm : OpenStringEnum<PaymentTerm>
{
    private PaymentTerm(string value) : base(value)
    {
    }

    public static readonly PaymentTerm ThreeYears = new("THREE_YEARS");

    public static readonly PaymentTerm OneYear = new("ONE_YEAR");

    public static readonly PaymentTerm FiveYears = new("FIVE_YEARS");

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
