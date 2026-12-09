using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of hardware for this Outpost.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<SupportedHardwareTypeOutpostsRequest>))]
public sealed class SupportedHardwareTypeOutpostsRequest : OpenStringEnum<SupportedHardwareTypeOutpostsRequest>
{
    private SupportedHardwareTypeOutpostsRequest(string value) : base(value)
    {
    }

    public static readonly SupportedHardwareTypeOutpostsRequest Rack = new("RACK");

    public static readonly SupportedHardwareTypeOutpostsRequest Server = new("SERVER");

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
