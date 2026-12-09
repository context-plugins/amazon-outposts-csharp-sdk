using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<SupportedStorage>))]
public sealed class SupportedStorage : OpenStringEnum<SupportedStorage>
{
    private SupportedStorage(string value) : base(value)
    {
    }

    public static readonly SupportedStorage Ebs = new("EBS");

    public static readonly SupportedStorage S3 = new("S3");

    public TResult Match<TResult>(Func<TResult> onEbs, Func<TResult> onS3, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ebs => onEbs(),
            _ when this == S3 => onS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onEbs, Action onS3, Action<string> otherwise)
    {
        if (this == Ebs) onEbs();
        else if (this == S3) onS3();
        else otherwise(Value);
    }
}
