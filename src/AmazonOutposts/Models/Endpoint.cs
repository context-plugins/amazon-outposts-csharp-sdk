using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record Endpoint
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndpointArn")]
    public string? EndpointArn { get; init; }

    /// <summary>
    /// The ID of the Outposts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostsId")]
    public string? OutpostsId { get; init; }

    /// <summary>
    /// The VPC CIDR committed by this endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CidrBlock")]
    public string? CidrBlock { get; init; }

    /// <summary>
    /// The status of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsOutpostsS3OutpostsApi? Status { get; init; }

    /// <summary>
    /// The time the endpoint was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreationTime")]
    public DateTimeOffset? CreationTime { get; init; }

    /// <summary>
    /// The network interface of the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("NetworkInterfaces")]
    public IReadOnlyList<NetworkInterface>? NetworkInterfaces { get; init; }

    /// <summary>
    /// The ID of the VPC used for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("VpcId")]
    public string? VpcId { get; init; }

    /// <summary>
    /// The ID of the subnet used for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubnetId")]
    public string? SubnetId { get; init; }

    /// <summary>
    /// The ID of the security group used for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SecurityGroupId")]
    public string? SecurityGroupId { get; init; }

    /// <summary>
    /// The type of connectivity used to access the Amazon S3 on Outposts endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccessType")]
    public AccessType? AccessType { get; init; }

    /// <summary>
    /// The ID of the customer-owned IPv4 address pool used for the endpoint.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CustomerOwnedIpv4Pool")]
    public string? CustomerOwnedIpv4Pool { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FailedReason")]
    public FailedReason? FailedReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Endpoint? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EndpointArn.ValueEquals(other.EndpointArn)
            && OutpostsId.ValueEquals(other.OutpostsId)
            && CidrBlock.ValueEquals(other.CidrBlock)
            && Status.ValueEquals(other.Status)
            && CreationTime.ValueEquals(other.CreationTime)
            && NetworkInterfaces.ValueEquals(other.NetworkInterfaces)
            && VpcId.ValueEquals(other.VpcId)
            && SubnetId.ValueEquals(other.SubnetId)
            && SecurityGroupId.ValueEquals(other.SecurityGroupId)
            && AccessType.ValueEquals(other.AccessType)
            && CustomerOwnedIpv4Pool.ValueEquals(other.CustomerOwnedIpv4Pool)
            && FailedReason.ValueEquals(other.FailedReason)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EndpointArn);
        hash.AddValue(OutpostsId);
        hash.AddValue(CidrBlock);
        hash.AddValue(Status);
        hash.AddValue(CreationTime);
        hash.AddValue(NetworkInterfaces);
        hash.AddValue(VpcId);
        hash.AddValue(SubnetId);
        hash.AddValue(SecurityGroupId);
        hash.AddValue(AccessType);
        hash.AddValue(CustomerOwnedIpv4Pool);
        hash.AddValue(FailedReason);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
