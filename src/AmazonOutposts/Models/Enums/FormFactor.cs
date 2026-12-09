using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The form factor. Valid values are RACK for rack-based Outposts and SERVER for server-based Outposts.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FormFactor>))]
public sealed class FormFactor : OpenStringEnum<FormFactor>
{
    private FormFactor(string value) : base(value)
    {
    }

    public static readonly FormFactor Rack = new("RACK");

    public static readonly FormFactor Server = new("SERVER");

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
