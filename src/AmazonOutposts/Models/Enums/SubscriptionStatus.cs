using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of subscription which can be one of the following: INACTIVE - Subscription requests that are inactive. ACTIVE - Subscription requests that are in progress and have an end date in the future. PENDING - Subscription has been created but billing has not yet commenced because the subscription begin date has not been reached. CANCELLED - Subscription requests that are cancelled.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SubscriptionStatus>))]
public sealed class SubscriptionStatus : OpenStringEnum<SubscriptionStatus>
{
    private SubscriptionStatus(string value) : base(value)
    {
    }

    public static readonly SubscriptionStatus Active = new("ACTIVE");

    public static readonly SubscriptionStatus Pending = new("PENDING");

    public static readonly SubscriptionStatus Inactive = new("INACTIVE");

    public static readonly SubscriptionStatus Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onActive,
        Func<TResult> onPending,
        Func<TResult> onInactive,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Active => onActive(),
            _ when this == Pending => onPending(),
            _ when this == Inactive => onInactive(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onActive,
        Action onPending,
        Action onInactive,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Active) onActive();
        else if (this == Pending) onPending();
        else if (this == Inactive) onInactive();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
