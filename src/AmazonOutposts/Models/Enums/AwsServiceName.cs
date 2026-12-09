using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The Amazon Web Services service name of the instance.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AwsServiceName>))]
public sealed class AwsServiceName : OpenStringEnum<AwsServiceName>
{
    private AwsServiceName(string value) : base(value)
    {
    }

    public static readonly AwsServiceName Aws = new("AWS");

    public static readonly AwsServiceName Ec2 = new("EC2");

    public static readonly AwsServiceName Eks = new("EKS");

    public static readonly AwsServiceName Elasticache = new("ELASTICACHE");

    public static readonly AwsServiceName Elb = new("ELB");

    public static readonly AwsServiceName Rds = new("RDS");

    public static readonly AwsServiceName Route53 = new("ROUTE53");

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
