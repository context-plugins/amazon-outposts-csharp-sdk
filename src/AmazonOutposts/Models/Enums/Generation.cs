using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The Outpost generation. Valid values are GENERATION_1 for first-generation rack deployments and GENERATION_2 for second-generation rack deployments.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<Generation>))]
public sealed class Generation : OpenStringEnum<Generation>
{
    private Generation(string value) : base(value)
    {
    }

    public static readonly Generation Generation2 = new("GENERATION_2");

    public static readonly Generation Generation1 = new("GENERATION_1");

    public TResult Match<TResult>(Func<TResult> onGeneration2,
        Func<TResult> onGeneration1,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Generation2 => onGeneration2(),
            _ when this == Generation1 => onGeneration1(),
            _ => otherwise(Value)
        };

    public void Match(Action onGeneration2, Action onGeneration1, Action<string> otherwise)
    {
        if (this == Generation2) onGeneration2();
        else if (this == Generation1) onGeneration1();
        else otherwise(Value);
    }
}
