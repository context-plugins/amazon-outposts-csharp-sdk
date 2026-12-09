using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<BlockingResourceType>))]
public sealed class BlockingResourceType : OpenStringEnum<BlockingResourceType>
{
    private BlockingResourceType(string value) : base(value)
    {
    }

    public static readonly BlockingResourceType Ec2Instance = new("EC2_INSTANCE");

    public static readonly BlockingResourceType OutpostRamShare = new("OUTPOST_RAM_SHARE");

    public static readonly BlockingResourceType LgwRoutingDomain = new("LGW_ROUTING_DOMAIN");

    public static readonly BlockingResourceType LgwRouteTable = new("LGW_ROUTE_TABLE");

    public static readonly BlockingResourceType LgwVirtualInterfaceGroup = new("LGW_VIRTUAL_INTERFACE_GROUP");

    public static readonly BlockingResourceType OutpostOrderCancellable = new("OUTPOST_ORDER_CANCELLABLE");

    public static readonly BlockingResourceType OutpostOrderInterventionRequired = new(
        "OUTPOST_ORDER_INTERVENTION_REQUIRED");

    public TResult Match<TResult>(Func<TResult> onEc2Instance,
        Func<TResult> onOutpostRamShare,
        Func<TResult> onLgwRoutingDomain,
        Func<TResult> onLgwRouteTable,
        Func<TResult> onLgwVirtualInterfaceGroup,
        Func<TResult> onOutpostOrderCancellable,
        Func<TResult> onOutpostOrderInterventionRequired,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Ec2Instance => onEc2Instance(),
            _ when this == OutpostRamShare => onOutpostRamShare(),
            _ when this == LgwRoutingDomain => onLgwRoutingDomain(),
            _ when this == LgwRouteTable => onLgwRouteTable(),
            _ when this == LgwVirtualInterfaceGroup => onLgwVirtualInterfaceGroup(),
            _ when this == OutpostOrderCancellable => onOutpostOrderCancellable(),
            _ when this == OutpostOrderInterventionRequired => onOutpostOrderInterventionRequired(),
            _ => otherwise(Value)
        };

    public void Match(Action onEc2Instance,
        Action onOutpostRamShare,
        Action onLgwRoutingDomain,
        Action onLgwRouteTable,
        Action onLgwVirtualInterfaceGroup,
        Action onOutpostOrderCancellable,
        Action onOutpostOrderInterventionRequired,
        Action<string> otherwise)
    {
        if (this == Ec2Instance) onEc2Instance();
        else if (this == OutpostRamShare) onOutpostRamShare();
        else if (this == LgwRoutingDomain) onLgwRoutingDomain();
        else if (this == LgwRouteTable) onLgwRouteTable();
        else if (this == LgwVirtualInterfaceGroup) onLgwVirtualInterfaceGroup();
        else if (this == OutpostOrderCancellable) onOutpostOrderCancellable();
        else if (this == OutpostOrderInterventionRequired) onOutpostOrderInterventionRequired();
        else otherwise(Value);
    }
}
