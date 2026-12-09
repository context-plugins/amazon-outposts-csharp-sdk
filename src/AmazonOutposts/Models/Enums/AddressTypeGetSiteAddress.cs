using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<AddressTypeGetSiteAddress>))]
public sealed class AddressTypeGetSiteAddress : OpenStringEnum<AddressTypeGetSiteAddress>
{
    private AddressTypeGetSiteAddress(string value) : base(value)
    {
    }

    public static readonly AddressTypeGetSiteAddress ShippingAddress = new("SHIPPING_ADDRESS");

    public static readonly AddressTypeGetSiteAddress OperatingAddress = new("OPERATING_ADDRESS");

    public TResult Match<TResult>(Func<TResult> onShippingAddress,
        Func<TResult> onOperatingAddress,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == ShippingAddress => onShippingAddress(),
            _ when this == OperatingAddress => onOperatingAddress(),
            _ => otherwise(Value)
        };

    public void Match(Action onShippingAddress, Action onOperatingAddress, Action<string> otherwise)
    {
        if (this == ShippingAddress) onShippingAddress();
        else if (this == OperatingAddress) onOperatingAddress();
        else otherwise(Value);
    }
}
