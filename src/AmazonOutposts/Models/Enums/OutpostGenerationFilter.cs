using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<OutpostGenerationFilter>))]
public sealed class OutpostGenerationFilter : OpenStringEnum<OutpostGenerationFilter>
{
    private OutpostGenerationFilter(string value) : base(value)
    {
    }

    public static readonly OutpostGenerationFilter Generation2 = new("GENERATION_2");

    public static readonly OutpostGenerationFilter Generation1 = new("GENERATION_1");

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
