using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of connectivity used to access the Amazon S3 on Outposts endpoint.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessType>))]
public sealed class AccessType : OpenStringEnum<AccessType>
{
    private AccessType(string value) : base(value)
    {
    }

    public static readonly AccessType Private = new("Private");

    public static readonly AccessType CustomerOwnedIp = new("CustomerOwnedIp");

    public TResult Match<TResult>(Func<TResult> onPrivate,
        Func<TResult> onCustomerOwnedIp,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Private => onPrivate(),
            _ when this == CustomerOwnedIp => onCustomerOwnedIp(),
            _ => otherwise(Value)
        };

    public void Match(Action onPrivate, Action onCustomerOwnedIp, Action<string> otherwise)
    {
        if (this == Private) onPrivate();
        else if (this == CustomerOwnedIp) onCustomerOwnedIp();
        else otherwise(Value);
    }
}
