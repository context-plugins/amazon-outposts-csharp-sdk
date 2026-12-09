using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The state. ACTIVE - The asset is available and can provide capacity for new compute resources. ISOLATED - The asset is undergoing maintenance and can't provide capacity for new compute resources. Existing compute resources on the asset are not affected. RETIRING - The underlying hardware for the asset is degraded. Capacity for new compute resources is reduced. Amazon Web Services sends notifications for resources that must be stopped before the asset can be replaced. INSTALLING - The asset is being installed and can't yet provide capacity for new compute resources.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<State>))]
public sealed class State : OpenStringEnum<State>
{
    private State(string value) : base(value)
    {
    }

    public static readonly State Active = new("ACTIVE");

    public static readonly State Isolated = new("ISOLATED");

    public static readonly State Retiring = new("RETIRING");

    public static readonly State Installing = new("INSTALLING");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onIsolated,
        Func<TResult> onRetiring,
        Func<TResult> onInstalling,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Isolated => onIsolated(),
            _ when this == Retiring => onRetiring(),
            _ when this == Installing => onInstalling(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onIsolated,
        Action onRetiring,
        Action onInstalling,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Isolated) onIsolated();
        else if (this == Retiring) onRetiring();
        else if (this == Installing) onInstalling();
        else otherwise(Value);
    }
}
