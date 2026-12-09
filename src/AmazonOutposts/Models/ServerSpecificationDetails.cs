using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record ServerSpecificationDetails
{
    /// <summary>
    /// The maximum power draw of the server in kVA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerPowerDrawKva")]
    public double? ServerPowerDrawKva { get; init; }

    /// <summary>
    /// The weight of the server in pounds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerWeightLbs")]
    public double? ServerWeightLbs { get; init; }

    /// <summary>
    /// The height of the server in inches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerHeightInches")]
    public double? ServerHeightInches { get; init; }

    /// <summary>
    /// The width of the server in inches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerWidthInches")]
    public double? ServerWidthInches { get; init; }

    /// <summary>
    /// The depth of the server in inches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ServerDepthInches")]
    public double? ServerDepthInches { get; init; }

    /// <summary>
    /// The rack unit height of the server. HEIGHT_2U - 2 rack units. HEIGHT_1U - 1 rack unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackUnitHeight")]
    public RackUnitHeightServerSpecificationDetails? RackUnitHeight { get; init; }

    /// <summary>
    /// The Amazon EC2 capacities for the server.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2Capacities")]
    public IReadOnlyList<Ec2Capacity>? Ec2Capacities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ServerSpecificationDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServerPowerDrawKva.ValueEquals(other.ServerPowerDrawKva)
            && ServerWeightLbs.ValueEquals(other.ServerWeightLbs)
            && ServerHeightInches.ValueEquals(other.ServerHeightInches)
            && ServerWidthInches.ValueEquals(other.ServerWidthInches)
            && ServerDepthInches.ValueEquals(other.ServerDepthInches)
            && RackUnitHeight.ValueEquals(other.RackUnitHeight)
            && Ec2Capacities.ValueEquals(other.Ec2Capacities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServerPowerDrawKva);
        hash.AddValue(ServerWeightLbs);
        hash.AddValue(ServerHeightInches);
        hash.AddValue(ServerWidthInches);
        hash.AddValue(ServerDepthInches);
        hash.AddValue(RackUnitHeight);
        hash.AddValue(Ec2Capacities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
