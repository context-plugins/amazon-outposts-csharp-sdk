using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AssetTypeFilter>))]
public sealed class AssetTypeFilter : OpenStringEnum<AssetTypeFilter>
{
    private AssetTypeFilter(string value) : base(value)
    {
    }

    public static readonly AssetTypeFilter Compute = new("COMPUTE");

    public static readonly AssetTypeFilter Storage = new("STORAGE");

    public static readonly AssetTypeFilter Powershelf = new("POWERSHELF");

    public static readonly AssetTypeFilter Switch = new("SWITCH");

    public static readonly AssetTypeFilter Networking = new("NETWORKING");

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
