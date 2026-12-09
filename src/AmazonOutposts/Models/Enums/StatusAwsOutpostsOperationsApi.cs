using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of the decommission request.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsOutpostsOperationsApi>))]
public sealed class StatusAwsOutpostsOperationsApi : OpenStringEnum<StatusAwsOutpostsOperationsApi>
{
    private StatusAwsOutpostsOperationsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsOutpostsOperationsApi Skipped = new("SKIPPED");

    public static readonly StatusAwsOutpostsOperationsApi Blocked = new("BLOCKED");

    public static readonly StatusAwsOutpostsOperationsApi Requested = new("REQUESTED");

    public TResult Match<TResult>(Func<TResult> onSkipped,
        Func<TResult> onBlocked,
        Func<TResult> onRequested,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Skipped => onSkipped(),
            _ when this == Blocked => onBlocked(),
            _ when this == Requested => onRequested(),
            _ => otherwise(Value)
        };

    public void Match(Action onSkipped, Action onBlocked, Action onRequested, Action<string> otherwise)
    {
        if (this == Skipped) onSkipped();
        else if (this == Blocked) onBlocked();
        else if (this == Requested) onRequested();
        else otherwise(Value);
    }
}
