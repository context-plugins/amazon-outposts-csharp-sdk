using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record RackSpecificationDetails
{
    /// <summary>
    /// The ID of the rack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackId")]
    public string? RackId { get; init; }

    /// <summary>
    /// The use of the rack. Valid values are COMPUTE and NETWORKING.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackUse")]
    public RackUse? RackUse { get; init; }

    /// <summary>
    /// The maximum power draw of the rack in kVA.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackPowerDrawKva")]
    public double? RackPowerDrawKva { get; init; }

    /// <summary>
    /// The weight of the rack in pounds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackWeightLbs")]
    public double? RackWeightLbs { get; init; }

    /// <summary>
    /// The height of the rack in inches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackHeightInches")]
    public double? RackHeightInches { get; init; }

    /// <summary>
    /// The width of the rack in inches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackWidthInches")]
    public double? RackWidthInches { get; init; }

    /// <summary>
    /// The depth of the rack in inches.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackDepthInches")]
    public double? RackDepthInches { get; init; }

    /// <summary>
    /// The rack unit height. HEIGHT_42U - 42 rack units. HEIGHT_2U - 2 rack units. HEIGHT_1U - 1 rack unit.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackUnitHeight")]
    public RackUnitHeight? RackUnitHeight { get; init; }

    /// <summary>
    /// The Amazon EC2 capacities for the rack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2Capacities")]
    public IReadOnlyList<Ec2Capacity>? Ec2Capacities { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RackSpecificationDetails? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RackId.ValueEquals(other.RackId)
            && RackUse.ValueEquals(other.RackUse)
            && RackPowerDrawKva.ValueEquals(other.RackPowerDrawKva)
            && RackWeightLbs.ValueEquals(other.RackWeightLbs)
            && RackHeightInches.ValueEquals(other.RackHeightInches)
            && RackWidthInches.ValueEquals(other.RackWidthInches)
            && RackDepthInches.ValueEquals(other.RackDepthInches)
            && RackUnitHeight.ValueEquals(other.RackUnitHeight)
            && Ec2Capacities.ValueEquals(other.Ec2Capacities)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RackId);
        hash.AddValue(RackUse);
        hash.AddValue(RackPowerDrawKva);
        hash.AddValue(RackWeightLbs);
        hash.AddValue(RackHeightInches);
        hash.AddValue(RackWidthInches);
        hash.AddValue(RackDepthInches);
        hash.AddValue(RackUnitHeight);
        hash.AddValue(Ec2Capacities);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
