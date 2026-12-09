using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The uplink speed the rack should support for the connection to the Region.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UplinkGbpsSitesRackPhysicalPropertiesRequest>))]
public sealed class UplinkGbpsSitesRackPhysicalPropertiesRequest : OpenStringEnum<UplinkGbpsSitesRackPhysicalPropertiesRequest>
{
    private UplinkGbpsSitesRackPhysicalPropertiesRequest(string value) : base(value)
    {
    }

    public static readonly UplinkGbpsSitesRackPhysicalPropertiesRequest Uplink1G = new("UPLINK_1G");

    public static readonly UplinkGbpsSitesRackPhysicalPropertiesRequest Uplink10G = new("UPLINK_10G");

    public static readonly UplinkGbpsSitesRackPhysicalPropertiesRequest Uplink40G = new("UPLINK_40G");

    public static readonly UplinkGbpsSitesRackPhysicalPropertiesRequest Uplink100G = new("UPLINK_100G");

    public TResult Match<TResult>(Func<TResult> onUplink1G,
        Func<TResult> onUplink10G,
        Func<TResult> onUplink40G,
        Func<TResult> onUplink100G,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Uplink1G => onUplink1G(),
            _ when this == Uplink10G => onUplink10G(),
            _ when this == Uplink40G => onUplink40G(),
            _ when this == Uplink100G => onUplink100G(),
            _ => otherwise(Value)
        };

    public void Match(Action onUplink1G,
        Action onUplink10G,
        Action onUplink40G,
        Action onUplink100G,
        Action<string> otherwise)
    {
        if (this == Uplink1G) onUplink1G();
        else if (this == Uplink10G) onUplink10G();
        else if (this == Uplink40G) onUplink40G();
        else if (this == Uplink100G) onUplink100G();
        else otherwise(Value);
    }
}
