using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of the resource causing the conflict.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ResourceType>))]
public sealed class ResourceType : OpenStringEnum<ResourceType>
{
    private ResourceType(string value) : base(value)
    {
    }

    public static readonly ResourceType Outpost = new("OUTPOST");

    public static readonly ResourceType Order = new("ORDER");

    public TResult Match<TResult>(Func<TResult> onOutpost, Func<TResult> onOrder, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Outpost => onOutpost(),
            _ when this == Order => onOrder(),
            _ => otherwise(Value)
        };

    public void Match(Action onOutpost, Action onOrder, Action<string> otherwise)
    {
        if (this == Outpost) onOutpost();
        else if (this == Order) onOrder();
        else otherwise(Value);
    }
}
