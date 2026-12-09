using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of access for the network connectivity for the Amazon S3 on Outposts endpoint. To use the Amazon Web Services VPC, choose Private. To use the endpoint with an on-premises network, choose CustomerOwnedIp. If you choose CustomerOwnedIp, you must also provide the customer-owned IP address pool (CoIP pool). Private is the default access type value.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<AccessTypeS3OutpostsCreateEndpointRequest>))]
public sealed class AccessTypeS3OutpostsCreateEndpointRequest : OpenStringEnum<AccessTypeS3OutpostsCreateEndpointRequest>
{
    private AccessTypeS3OutpostsCreateEndpointRequest(string value) : base(value)
    {
    }

    public static readonly AccessTypeS3OutpostsCreateEndpointRequest Private = new("Private");

    public static readonly AccessTypeS3OutpostsCreateEndpointRequest CustomerOwnedIp = new("CustomerOwnedIp");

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
