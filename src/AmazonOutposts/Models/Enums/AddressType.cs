using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of the address you receive.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AddressType>))]
public sealed class AddressType : OpenStringEnum<AddressType>
{
    private AddressType(string value) : base(value)
    {
    }

    public static readonly AddressType ShippingAddress = new("SHIPPING_ADDRESS");

    public static readonly AddressType OperatingAddress = new("OPERATING_ADDRESS");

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
