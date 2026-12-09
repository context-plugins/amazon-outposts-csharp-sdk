using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The status of private connectivity for the Outpost. Valid values are ENABLED and DISABLED.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PrivateConnectivityStatus>))]
public sealed class PrivateConnectivityStatus : OpenStringEnum<PrivateConnectivityStatus>
{
    private PrivateConnectivityStatus(string value) : base(value)
    {
    }

    public static readonly PrivateConnectivityStatus Enabled = new("ENABLED");

    public static readonly PrivateConnectivityStatus Disabled = new("DISABLED");

    public TResult Match<TResult>(Func<TResult> onEnabled, Func<TResult> onDisabled, Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Enabled => onEnabled(),
            _ when this == Disabled => onDisabled(),
            _ => otherwise(Value)
        };

    public void Match(Action onEnabled, Action onDisabled, Action<string> otherwise)
    {
        if (this == Enabled) onEnabled();
        else if (this == Disabled) onDisabled();
        else otherwise(Value);
    }
}
