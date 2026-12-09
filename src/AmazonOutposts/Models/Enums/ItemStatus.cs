using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of a catalog item.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ItemStatus>))]
public sealed class ItemStatus : OpenStringEnum<ItemStatus>
{
    private ItemStatus(string value) : base(value)
    {
    }

    public static readonly ItemStatus Available = new("AVAILABLE");

    public static readonly ItemStatus Discontinued = new("DISCONTINUED");

    public TResult Match<TResult>(Func<TResult> onAvailable,
        Func<TResult> onDiscontinued,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Available => onAvailable(),
            _ when this == Discontinued => onDiscontinued(),
            _ => otherwise(Value)
        };

    public void Match(Action onAvailable, Action onDiscontinued, Action<string> otherwise)
    {
        if (this == Available) onAvailable();
        else if (this == Discontinued) onDiscontinued();
        else otherwise(Value);
    }
}
