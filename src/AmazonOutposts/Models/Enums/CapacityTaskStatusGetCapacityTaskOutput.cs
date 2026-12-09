using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// Status of the capacity task. A capacity task can have one of the following statuses: REQUESTED - The capacity task was created and is awaiting the next step by Amazon Web Services Outposts. IN_PROGRESS - The capacity task is running and cannot be cancelled. FAILED - The capacity task could not be completed. COMPLETED - The capacity task has completed successfully. WAITING_FOR_EVACUATION - The capacity task requires capacity to run. You must stop the recommended EC2 running instances to free up capacity for the task to run. CANCELLATION_IN_PROGRESS - The capacity task has been cancelled and is
/// </summary>
[JsonConverter(typeof(StringEnumConverter<CapacityTaskStatusGetCapacityTaskOutput>))]
public sealed class CapacityTaskStatusGetCapacityTaskOutput : OpenStringEnum<CapacityTaskStatusGetCapacityTaskOutput>
{
    private CapacityTaskStatusGetCapacityTaskOutput(string value) : base(value)
    {
    }

    public static readonly CapacityTaskStatusGetCapacityTaskOutput Requested = new("REQUESTED");

    public static readonly CapacityTaskStatusGetCapacityTaskOutput InProgress = new("IN_PROGRESS");

    public static readonly CapacityTaskStatusGetCapacityTaskOutput Failed = new("FAILED");

    public static readonly CapacityTaskStatusGetCapacityTaskOutput Completed = new("COMPLETED");

    public static readonly CapacityTaskStatusGetCapacityTaskOutput WaitingForEvacuation = new("WAITING_FOR_EVACUATION");

    public static readonly CapacityTaskStatusGetCapacityTaskOutput CancellationInProgress = new(
        "CANCELLATION_IN_PROGRESS");

    public static readonly CapacityTaskStatusGetCapacityTaskOutput Cancelled = new("CANCELLED");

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
