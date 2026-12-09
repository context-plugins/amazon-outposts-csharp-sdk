using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of failure.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<TypeEnum>))]
public sealed class TypeEnum : OpenStringEnum<TypeEnum>
{
    private TypeEnum(string value) : base(value)
    {
    }

    public static readonly TypeEnum UnsupportedCapacityConfiguration = new("UNSUPPORTED_CAPACITY_CONFIGURATION");

    public static readonly TypeEnum UnexpectedAssetState = new("UNEXPECTED_ASSET_STATE");

    public static readonly TypeEnum BlockingInstancesNotEvacuated = new("BLOCKING_INSTANCES_NOT_EVACUATED");

    public static readonly TypeEnum InternalServerError = new("INTERNAL_SERVER_ERROR");

    public static readonly TypeEnum ResourceNotFound = new("RESOURCE_NOT_FOUND");

    public TResult Match<TResult>(Func<TResult> onUnsupportedCapacityConfiguration,
        Func<TResult> onUnexpectedAssetState,
        Func<TResult> onBlockingInstancesNotEvacuated,
        Func<TResult> onInternalServerError,
        Func<TResult> onResourceNotFound,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UnsupportedCapacityConfiguration => onUnsupportedCapacityConfiguration(),
            _ when this == UnexpectedAssetState => onUnexpectedAssetState(),
            _ when this == BlockingInstancesNotEvacuated => onBlockingInstancesNotEvacuated(),
            _ when this == InternalServerError => onInternalServerError(),
            _ when this == ResourceNotFound => onResourceNotFound(),
            _ => otherwise(Value)
        };

    public void Match(Action onUnsupportedCapacityConfiguration,
        Action onUnexpectedAssetState,
        Action onBlockingInstancesNotEvacuated,
        Action onInternalServerError,
        Action onResourceNotFound,
        Action<string> otherwise)
    {
        if (this == UnsupportedCapacityConfiguration) onUnsupportedCapacityConfiguration();
        else if (this == UnexpectedAssetState) onUnexpectedAssetState();
        else if (this == BlockingInstancesNotEvacuated) onBlockingInstancesNotEvacuated();
        else if (this == InternalServerError) onInternalServerError();
        else if (this == ResourceNotFound) onResourceNotFound();
        else otherwise(Value);
    }
}
