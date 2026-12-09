using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of the order. PREPARING - Order is received and is being prepared. IN_PROGRESS - Order is either being built, shipped, or installed. For more information, see the LineItem status. COMPLETED - Order is complete. CANCELLED - Order is cancelled. ERROR - Customer should contact support. The following statuses are deprecated: RECEIVED, PENDING, PROCESSING, INSTALLING, and FULFILLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Status>))]
public sealed class Status : OpenStringEnum<Status>
{
    private Status(string value) : base(value)
    {
    }

    public static readonly Status Received = new("RECEIVED");

    public static readonly Status Pending = new("PENDING");

    public static readonly Status Processing = new("PROCESSING");

    public static readonly Status Installing = new("INSTALLING");

    public static readonly Status Fulfilled = new("FULFILLED");

    public static readonly Status Cancelled = new("CANCELLED");

    public static readonly Status Preparing = new("PREPARING");

    public static readonly Status InProgress = new("IN_PROGRESS");

    public static readonly Status Delivered = new("DELIVERED");

    public static readonly Status Completed = new("COMPLETED");

    public static readonly Status Error = new("ERROR");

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
