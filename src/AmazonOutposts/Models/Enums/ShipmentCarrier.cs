using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The carrier of the shipment.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<ShipmentCarrier>))]
public sealed class ShipmentCarrier : OpenStringEnum<ShipmentCarrier>
{
    private ShipmentCarrier(string value) : base(value)
    {
    }

    public static readonly ShipmentCarrier Dhl = new("DHL");

    public static readonly ShipmentCarrier Dbs = new("DBS");

    public static readonly ShipmentCarrier Fedex = new("FEDEX");

    public static readonly ShipmentCarrier Ups = new("UPS");

    public static readonly ShipmentCarrier Expeditors = new("EXPEDITORS");

    public TResult Match<TResult>(Func<TResult> onDhl,
        Func<TResult> onDbs,
        Func<TResult> onFedex,
        Func<TResult> onUps,
        Func<TResult> onExpeditors,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Dhl => onDhl(),
            _ when this == Dbs => onDbs(),
            _ when this == Fedex => onFedex(),
            _ when this == Ups => onUps(),
            _ when this == Expeditors => onExpeditors(),
            _ => otherwise(Value)
        };

    public void Match(Action onDhl,
        Action onDbs,
        Action onFedex,
        Action onUps,
        Action onExpeditors,
        Action<string> otherwise)
    {
        if (this == Dhl) onDhl();
        else if (this == Dbs) onDbs();
        else if (this == Fedex) onFedex();
        else if (this == Ups) onUps();
        else if (this == Expeditors) onExpeditors();
        else otherwise(Value);
    }
}
