using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of the endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<StatusAwsOutpostsS3OutpostsApi>))]
public sealed class StatusAwsOutpostsS3OutpostsApi : OpenStringEnum<StatusAwsOutpostsS3OutpostsApi>
{
    private StatusAwsOutpostsS3OutpostsApi(string value) : base(value)
    {
    }

    public static readonly StatusAwsOutpostsS3OutpostsApi Pending = new("Pending");

    public static readonly StatusAwsOutpostsS3OutpostsApi Available = new("Available");

    public static readonly StatusAwsOutpostsS3OutpostsApi Deleting = new("Deleting");

    public static readonly StatusAwsOutpostsS3OutpostsApi CreateFailed = new("Create_Failed");

    public static readonly StatusAwsOutpostsS3OutpostsApi DeleteFailed = new("Delete_Failed");

    public TResult Match<TResult>(Func<TResult> onPending,
        Func<TResult> onAvailable,
        Func<TResult> onDeleting,
        Func<TResult> onCreateFailed,
        Func<TResult> onDeleteFailed,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Pending => onPending(),
            _ when this == Available => onAvailable(),
            _ when this == Deleting => onDeleting(),
            _ when this == CreateFailed => onCreateFailed(),
            _ when this == DeleteFailed => onDeleteFailed(),
            _ => otherwise(Value)
        };

    public void Match(Action onPending,
        Action onAvailable,
        Action onDeleting,
        Action onCreateFailed,
        Action onDeleteFailed,
        Action<string> otherwise)
    {
        if (this == Pending) onPending();
        else if (this == Available) onAvailable();
        else if (this == Deleting) onDeleting();
        else if (this == CreateFailed) onCreateFailed();
        else if (this == DeleteFailed) onDeleteFailed();
        else otherwise(Value);
    }
}
