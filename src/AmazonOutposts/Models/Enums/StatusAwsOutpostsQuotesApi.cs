using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of the ordering requirement. Valid values are PASS, FAIL, and EXEMPT.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsOutpostsQuotesApi>))]
public sealed class StatusAwsOutpostsQuotesApi : OpenStringEnum<StatusAwsOutpostsQuotesApi>
{
    private StatusAwsOutpostsQuotesApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsOutpostsQuotesApi Pass = new("PASS");

    public static readonly StatusAwsOutpostsQuotesApi Fail = new("FAIL");

    public static readonly StatusAwsOutpostsQuotesApi Exempt = new("EXEMPT");

    public TResult Match<TResult>(Func<TResult> onPass,
        Func<TResult> onFail,
        Func<TResult> onExempt,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pass => onPass(),
            _ when this == Fail => onFail(),
            _ when this == Exempt => onExempt(),
            _ => otherwise(Value)
        };

    public void Match(Action onPass, Action onFail, Action onExempt, Action<string> otherwise)
    {
        if (this == Pass) onPass();
        else if (this == Fail) onFail();
        else if (this == Exempt) onExempt();
        else otherwise(Value);
    }
}
