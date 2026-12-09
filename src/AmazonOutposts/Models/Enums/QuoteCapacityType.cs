using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of capacity. Valid values are EC2, EBS, and S3.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuoteCapacityType>))]
public sealed class QuoteCapacityType : OpenStringEnum<QuoteCapacityType>
{
    private QuoteCapacityType(string value) : base(value)
    {
    }

    public static readonly QuoteCapacityType Ec2 = new("EC2");

    public static readonly QuoteCapacityType Ebs = new("EBS");

    public static readonly QuoteCapacityType S3 = new("S3");

    public TResult Match<TResult>(Func<TResult> onEc2,
        Func<TResult> onEbs,
        Func<TResult> onS3,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2 => onEc2(),
            _ when this == Ebs => onEbs(),
            _ when this == S3 => onS3(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2, Action onEbs, Action onS3, Action<string> otherwise)
    {
        if (this == Ec2) onEc2();
        else if (this == Ebs) onEbs();
        else if (this == S3) onS3();
        else otherwise(Value);
    }
}
