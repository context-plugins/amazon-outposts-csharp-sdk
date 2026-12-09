using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// Status of the specified capacity task.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityTaskStatusStartCapacityTaskOutput>))]
public sealed class CapacityTaskStatusStartCapacityTaskOutput : OpenStringEnum<CapacityTaskStatusStartCapacityTaskOutput>
{
    private CapacityTaskStatusStartCapacityTaskOutput(string value) : base(value)
    {
    }

    public static readonly CapacityTaskStatusStartCapacityTaskOutput Requested = new("REQUESTED");

    public static readonly CapacityTaskStatusStartCapacityTaskOutput InProgress = new("IN_PROGRESS");

    public static readonly CapacityTaskStatusStartCapacityTaskOutput Failed = new("FAILED");

    public static readonly CapacityTaskStatusStartCapacityTaskOutput Completed = new("COMPLETED");

    public static readonly CapacityTaskStatusStartCapacityTaskOutput WaitingForEvacuation = new(
        "WAITING_FOR_EVACUATION");

    public static readonly CapacityTaskStatusStartCapacityTaskOutput CancellationInProgress = new(
        "CANCELLATION_IN_PROGRESS");

    public static readonly CapacityTaskStatusStartCapacityTaskOutput Cancelled = new("CANCELLED");

    public TResult Match<TResult>(Func<TResult> onRequested,
        Func<TResult> onInProgress,
        Func<TResult> onFailed,
        Func<TResult> onCompleted,
        Func<TResult> onWaitingForEvacuation,
        Func<TResult> onCancellationInProgress,
        Func<TResult> onCancelled,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Requested => onRequested(),
            _ when this == InProgress => onInProgress(),
            _ when this == Failed => onFailed(),
            _ when this == Completed => onCompleted(),
            _ when this == WaitingForEvacuation => onWaitingForEvacuation(),
            _ when this == CancellationInProgress => onCancellationInProgress(),
            _ when this == Cancelled => onCancelled(),
            _ => otherwise(Value)
        };

    public void Match(Action onRequested,
        Action onInProgress,
        Action onFailed,
        Action onCompleted,
        Action onWaitingForEvacuation,
        Action onCancellationInProgress,
        Action onCancelled,
        Action<string> otherwise)
    {
        if (this == Requested) onRequested();
        else if (this == InProgress) onInProgress();
        else if (this == Failed) onFailed();
        else if (this == Completed) onCompleted();
        else if (this == WaitingForEvacuation) onWaitingForEvacuation();
        else if (this == CancellationInProgress) onCancellationInProgress();
        else if (this == Cancelled) onCancelled();
        else otherwise(Value);
    }
}
