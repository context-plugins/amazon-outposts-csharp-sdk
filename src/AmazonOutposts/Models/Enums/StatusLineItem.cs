using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of the line item.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusLineItem>))]
public sealed class StatusLineItem : OpenStringEnum<StatusLineItem>
{
    private StatusLineItem(string value) : base(value)
    {
    }

    public static readonly StatusLineItem Preparing = new("PREPARING");

    public static readonly StatusLineItem Building = new("BUILDING");

    public static readonly StatusLineItem Shipped = new("SHIPPED");

    public static readonly StatusLineItem Delivered = new("DELIVERED");

    public static readonly StatusLineItem Installing = new("INSTALLING");

    public static readonly StatusLineItem Installed = new("INSTALLED");

    public static readonly StatusLineItem Error = new("ERROR");

    public static readonly StatusLineItem Cancelled = new("CANCELLED");

    public static readonly StatusLineItem Replaced = new("REPLACED");

    public TResult Match<TResult>(Func<TResult> onPreparing,
        Func<TResult> onBuilding,
        Func<TResult> onShipped,
        Func<TResult> onDelivered,
        Func<TResult> onInstalling,
        Func<TResult> onInstalled,
        Func<TResult> onError,
        Func<TResult> onCancelled,
        Func<TResult> onReplaced,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Preparing => onPreparing(),
            _ when this == Building => onBuilding(),
            _ when this == Shipped => onShipped(),
            _ when this == Delivered => onDelivered(),
            _ when this == Installing => onInstalling(),
            _ when this == Installed => onInstalled(),
            _ when this == Error => onError(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Replaced => onReplaced(),
            _ => otherwise(Value)
        };

    public void Match(Action onPreparing,
        Action onBuilding,
        Action onShipped,
        Action onDelivered,
        Action onInstalling,
        Action onInstalled,
        Action onError,
        Action onCancelled,
        Action onReplaced,
        Action<string> otherwise)
    {
        if (this == Preparing) onPreparing();
        else if (this == Building) onBuilding();
        else if (this == Shipped) onShipped();
        else if (this == Delivered) onDelivered();
        else if (this == Installing) onInstalling();
        else if (this == Installed) onInstalled();
        else if (this == Error) onError();
        else if (this == Cancelled) onCancelled();
        else if (this == Replaced) onReplaced();
        else otherwise(Value);
    }
}
