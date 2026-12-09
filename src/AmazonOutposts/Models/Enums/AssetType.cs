using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of the asset.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AssetType>))]
public sealed class AssetType : OpenStringEnum<AssetType>
{
    private AssetType(string value) : base(value)
    {
    }

    public static readonly AssetType Compute = new("COMPUTE");

    public static readonly AssetType Storage = new("STORAGE");

    public static readonly AssetType Powershelf = new("POWERSHELF");

    public static readonly AssetType Switch = new("SWITCH");

    public static readonly AssetType Networking = new("NETWORKING");

    public TResult Match<TResult>(Func<TResult> onCompute,
        Func<TResult> onStorage,
        Func<TResult> onPowershelf,
        Func<TResult> onSwitch,
        Func<TResult> onNetworking,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Compute => onCompute(),
            _ when this == Storage => onStorage(),
            _ when this == Powershelf => onPowershelf(),
            _ when this == Switch => onSwitch(),
            _ when this == Networking => onNetworking(),
            _ => otherwise(Value)
        };

    public void Match(Action onCompute,
        Action onStorage,
        Action onPowershelf,
        Action onSwitch,
        Action onNetworking,
        Action<string> otherwise)
    {
        if (this == Compute) onCompute();
        else if (this == Storage) onStorage();
        else if (this == Powershelf) onPowershelf();
        else if (this == Switch) onSwitch();
        else if (this == Networking) onNetworking();
        else otherwise(Value);
    }
}
