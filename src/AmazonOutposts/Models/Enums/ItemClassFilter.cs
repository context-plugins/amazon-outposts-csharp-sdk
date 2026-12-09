using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<ItemClassFilter>))]
public sealed class ItemClassFilter : OpenStringEnum<ItemClassFilter>
{
    private ItemClassFilter(string value) : base(value)
    {
    }

    public static readonly ItemClassFilter Rack = new("RACK");

    public static readonly ItemClassFilter Server = new("SERVER");

    public TResult Match<TResult>(Func<TResult> onRack, Func<TResult> onServer, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Rack => onRack(),
            _ when this == Server => onServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onRack, Action onServer, Action<string> otherwise)
    {
        if (this == Rack) onRack();
        else if (this == Server) onServer();
        else otherwise(Value);
    }
}
