using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The hardware type.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SupportedHardwareType>))]
public sealed class SupportedHardwareType : OpenStringEnum<SupportedHardwareType>
{
    private SupportedHardwareType(string value) : base(value)
    {
    }

    public static readonly SupportedHardwareType Rack = new("RACK");

    public static readonly SupportedHardwareType Server = new("SERVER");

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
