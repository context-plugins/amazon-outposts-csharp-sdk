using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// User-specified option in case an instance is blocking the capacity task from running. WAIT_FOR_EVACUATION - Checks every 10 minutes over 48 hours to determine if instances have stopped and capacity is available to complete the task. FAIL_TASK - The capacity task fails.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TaskActionOnBlockingInstancesStartCapacityTaskOutput>))]
public sealed class TaskActionOnBlockingInstancesStartCapacityTaskOutput : OpenStringEnum<TaskActionOnBlockingInstancesStartCapacityTaskOutput>
{
    private TaskActionOnBlockingInstancesStartCapacityTaskOutput(string value) : base(value)
    {
    }

    public static readonly TaskActionOnBlockingInstancesStartCapacityTaskOutput WaitForEvacuation = new(
        "WAIT_FOR_EVACUATION");

    public static readonly TaskActionOnBlockingInstancesStartCapacityTaskOutput FailTask = new("FAIL_TASK");

    public TResult Match<TResult>(Func<TResult> onWaitForEvacuation,
        Func<TResult> onFailTask,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == WaitForEvacuation => onWaitForEvacuation(),
            _ when this == FailTask => onFailTask(),
            _ => otherwise(Value)
        };

    public void Match(Action onWaitForEvacuation, Action onFailTask, Action<string> otherwise)
    {
        if (this == WaitForEvacuation) onWaitForEvacuation();
        else if (this == FailTask) onFailTask();
        else otherwise(Value);
    }
}
