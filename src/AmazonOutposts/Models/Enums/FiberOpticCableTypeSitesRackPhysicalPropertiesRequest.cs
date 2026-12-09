using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of fiber that you will use to attach the Outpost to your network.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<FiberOpticCableTypeSitesRackPhysicalPropertiesRequest>))]
public sealed class FiberOpticCableTypeSitesRackPhysicalPropertiesRequest : OpenStringEnum<FiberOpticCableTypeSitesRackPhysicalPropertiesRequest>
{
    private FiberOpticCableTypeSitesRackPhysicalPropertiesRequest(string value) : base(value)
    {
    }

    public static readonly FiberOpticCableTypeSitesRackPhysicalPropertiesRequest SingleMode = new("SINGLE_MODE");

    public static readonly FiberOpticCableTypeSitesRackPhysicalPropertiesRequest MultiMode = new("MULTI_MODE");

    public TResult Match<TResult>(Func<TResult> onSingleMode,
        Func<TResult> onMultiMode,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == SingleMode => onSingleMode(),
            _ when this == MultiMode => onMultiMode(),
            _ => otherwise(Value)
        };

    public void Match(Action onSingleMode, Action onMultiMode, Action<string> otherwise)
    {
        if (this == SingleMode) onSingleMode();
        else if (this == MultiMode) onMultiMode();
        else otherwise(Value);
    }
}
