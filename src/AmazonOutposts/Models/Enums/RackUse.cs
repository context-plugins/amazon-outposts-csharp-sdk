using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The use of the rack. Valid values are COMPUTE and NETWORKING.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RackUse>))]
public sealed class RackUse : OpenStringEnum<RackUse>
{
    private RackUse(string value) : base(value)
    {
    }

    public static readonly RackUse Networking = new("NETWORKING");

    public static readonly RackUse Compute = new("COMPUTE");

    public TResult Match<TResult>(Func<TResult> onNetworking,
        Func<TResult> onCompute,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Networking => onNetworking(),
            _ when this == Compute => onCompute(),
            _ => otherwise(Value)
        };

    public void Match(Action onNetworking, Action onCompute, Action<string> otherwise)
    {
        if (this == Networking) onNetworking();
        else if (this == Compute) onCompute();
        else otherwise(Value);
    }
}
