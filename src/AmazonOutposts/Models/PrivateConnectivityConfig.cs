using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record PrivateConnectivityConfig
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the service-linked role that Amazon Web Services Outposts creates and uses to provision and attach the network interfaces for private connectivity in your VPC. The role's permissions are scoped to the specific Outpost and VPC.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RoleArn")]
    public string? RoleArn { get; init; }

    /// <summary>
    /// The status of private connectivity for the Outpost. Valid values are ENABLED and DISABLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PrivateConnectivityStatus")]
    public PrivateConnectivityStatus? PrivateConnectivityStatus { get; init; }

    /// <summary>
    /// Information about the VPC used for private connectivity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcInformationList")]
    public IReadOnlyList<VpcInformation>? VpcInformationList { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the provisioning role in your account that Amazon Web Services Outposts uses to establish the service link connection during Outpost installation. This field is present only when VPC endpoint-based provisioning is configured.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ProvisioningRoleArn")]
    public string? ProvisioningRoleArn { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(PrivateConnectivityConfig? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RoleArn.ValueEquals(other.RoleArn)
            && PrivateConnectivityStatus.ValueEquals(other.PrivateConnectivityStatus)
            && VpcInformationList.ValueEquals(other.VpcInformationList)
            && ProvisioningRoleArn.ValueEquals(other.ProvisioningRoleArn)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RoleArn);
        hash.AddValue(PrivateConnectivityStatus);
        hash.AddValue(VpcInformationList);
        hash.AddValue(ProvisioningRoleArn);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
