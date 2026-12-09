using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<StatusFilter>))]
public sealed class StatusFilter : OpenStringEnum<StatusFilter>
{
    private StatusFilter(string value) : base(value)
    {
    }

    public static readonly StatusFilter Active = new("ACTIVE");

    public static readonly StatusFilter Retiring = new("RETIRING");

    public static readonly StatusFilter Isolated = new("ISOLATED");

    public static readonly StatusFilter Installing = new("INSTALLING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onRetiring,
        Func<TResult> onIsolated,
        Func<TResult> onInstalling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Retiring => onRetiring(),
            _ when this == Isolated => onIsolated(),
            _ when this == Installing => onInstalling(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onRetiring,
        Action onIsolated,
        Action onInstalling,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Retiring) onRetiring();
        else if (this == Isolated) onIsolated();
        else if (this == Installing) onInstalling();
        else otherwise(Value);
    }
}
