using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The Amazon Web Services service name that owns the specified blocking instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AwsServiceNameBlockingInstance>))]
public sealed class AwsServiceNameBlockingInstance : OpenStringEnum<AwsServiceNameBlockingInstance>
{
    private AwsServiceNameBlockingInstance(string value) : base(value)
    {
    }

    public static readonly AwsServiceNameBlockingInstance Aws = new("AWS");

    public static readonly AwsServiceNameBlockingInstance Ec2 = new("EC2");

    public static readonly AwsServiceNameBlockingInstance Eks = new("EKS");

    public static readonly AwsServiceNameBlockingInstance Elasticache = new("ELASTICACHE");

    public static readonly AwsServiceNameBlockingInstance Elb = new("ELB");

    public static readonly AwsServiceNameBlockingInstance Rds = new("RDS");

    public static readonly AwsServiceNameBlockingInstance Route53 = new("ROUTE53");

    public TResult Match<TResult>(Func<TResult> onAws,
        Func<TResult> onEc2,
        Func<TResult> onEks,
        Func<TResult> onElasticache,
        Func<TResult> onElb,
        Func<TResult> onRds,
        Func<TResult> onRoute53,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Aws => onAws(),
            _ when this == Ec2 => onEc2(),
            _ when this == Eks => onEks(),
            _ when this == Elasticache => onElasticache(),
            _ when this == Elb => onElb(),
            _ when this == Rds => onRds(),
            _ when this == Route53 => onRoute53(),
            _ => otherwise(Value)
        };

    public void Match(Action onAws,
        Action onEc2,
        Action onEks,
        Action onElasticache,
        Action onElb,
        Action onRds,
        Action onRoute53,
        Action<string> otherwise)
    {
        if (this == Aws) onAws();
        else if (this == Ec2) onEc2();
        else if (this == Eks) onEks();
        else if (this == Elasticache) onElasticache();
        else if (this == Elb) onElb();
        else if (this == Rds) onRds();
        else if (this == Route53) onRoute53();
        else otherwise(Value);
    }
}
