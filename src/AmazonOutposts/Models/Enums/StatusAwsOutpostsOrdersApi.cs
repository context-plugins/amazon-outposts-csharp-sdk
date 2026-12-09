using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of the order. PREPARING - Order is received and being prepared. IN_PROGRESS - Order is either being built or shipped. To get more details, see the line item status. DELIVERED - Order was delivered to the Outpost site. COMPLETED - Order is complete. CANCELLED - Order is cancelled. ERROR - Customer should contact support. The following status are deprecated: RECEIVED, PENDING, PROCESSING, INSTALLING, and FULFILLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsOutpostsOrdersApi>))]
public sealed class StatusAwsOutpostsOrdersApi : OpenStringEnum<StatusAwsOutpostsOrdersApi>
{
    private StatusAwsOutpostsOrdersApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsOutpostsOrdersApi Received = new("RECEIVED");

    public static readonly StatusAwsOutpostsOrdersApi Pending = new("PENDING");

    public static readonly StatusAwsOutpostsOrdersApi Processing = new("PROCESSING");

    public static readonly StatusAwsOutpostsOrdersApi Installing = new("INSTALLING");

    public static readonly StatusAwsOutpostsOrdersApi Fulfilled = new("FULFILLED");

    public static readonly StatusAwsOutpostsOrdersApi Cancelled = new("CANCELLED");

    public static readonly StatusAwsOutpostsOrdersApi Preparing = new("PREPARING");

    public static readonly StatusAwsOutpostsOrdersApi InProgress = new("IN_PROGRESS");

    public static readonly StatusAwsOutpostsOrdersApi Delivered = new("DELIVERED");

    public static readonly StatusAwsOutpostsOrdersApi Completed = new("COMPLETED");

    public static readonly StatusAwsOutpostsOrdersApi Error = new("ERROR");

    public TResult Match<TResult>(Func<TResult> onReceived,
        Func<TResult> onPending,
        Func<TResult> onProcessing,
        Func<TResult> onInstalling,
        Func<TResult> onFulfilled,
        Func<TResult> onCancelled,
        Func<TResult> onPreparing,
        Func<TResult> onInProgress,
        Func<TResult> onDelivered,
        Func<TResult> onCompleted,
        Func<TResult> onError,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Received => onReceived(),
            _ when this == Pending => onPending(),
            _ when this == Processing => onProcessing(),
            _ when this == Installing => onInstalling(),
            _ when this == Fulfilled => onFulfilled(),
            _ when this == Cancelled => onCancelled(),
            _ when this == Preparing => onPreparing(),
            _ when this == InProgress => onInProgress(),
            _ when this == Delivered => onDelivered(),
            _ when this == Completed => onCompleted(),
            _ when this == Error => onError(),
            _ => otherwise(Value)
        };

    public void Match(Action onReceived,
        Action onPending,
        Action onProcessing,
        Action onInstalling,
        Action onFulfilled,
        Action onCancelled,
        Action onPreparing,
        Action onInProgress,
        Action onDelivered,
        Action onCompleted,
        Action onError,
        Action<string> otherwise)
    {
        if (this == Received) onReceived();
        else if (this == Pending) onPending();
        else if (this == Processing) onProcessing();
        else if (this == Installing) onInstalling();
        else if (this == Fulfilled) onFulfilled();
        else if (this == Cancelled) onCancelled();
        else if (this == Preparing) onPreparing();
        else if (this == InProgress) onInProgress();
        else if (this == Delivered) onDelivered();
        else if (this == Completed) onCompleted();
        else if (this == Error) onError();
        else otherwise(Value);
    }
}
