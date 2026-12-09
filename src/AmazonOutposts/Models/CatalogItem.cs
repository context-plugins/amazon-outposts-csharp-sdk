using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record CatalogItem
{
    /// <summary>
    /// The ID of the catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogItemId")]
    public string? CatalogItemId { get; init; }

    /// <summary>
    /// The status of a catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ItemStatus")]
    public ItemStatus? ItemStatus { get; init; }

    /// <summary>
    /// Information about the EC2 capacity of an item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EC2Capacities")]
    public IReadOnlyList<Ec2Capacity>? Ec2Capacities { get; init; }

    /// <summary>
    /// Information about the power draw of an item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerKva")]
    public double? PowerKva { get; init; }

    /// <summary>
    /// The weight of the item in pounds.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("WeightLbs")]
    public int? WeightLbs { get; init; }

    /// <summary>
    /// The uplink speed this catalog item requires for the connection to the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedUplinkGbps")]
    public IReadOnlyList<int>? SupportedUplinkGbps { get; init; }

    /// <summary>
    /// The supported storage options for the catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SupportedStorage")]
    public IReadOnlyList<SupportedStorage>? SupportedStorage { get; init; }

    /// <summary>
    /// The rack scaling type supported by the catalog item. Valid values are SINGLE_RACK and MULTI_RACK.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackScalingType")]
    public RackScalingType? RackScalingType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CatalogItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogItemId.ValueEquals(other.CatalogItemId)
            && ItemStatus.ValueEquals(other.ItemStatus)
            && Ec2Capacities.ValueEquals(other.Ec2Capacities)
            && PowerKva.ValueEquals(other.PowerKva)
            && WeightLbs.ValueEquals(other.WeightLbs)
            && SupportedUplinkGbps.ValueEquals(other.SupportedUplinkGbps)
            && SupportedStorage.ValueEquals(other.SupportedStorage)
            && RackScalingType.ValueEquals(other.RackScalingType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogItemId);
        hash.AddValue(ItemStatus);
        hash.AddValue(Ec2Capacities);
        hash.AddValue(PowerKva);
        hash.AddValue(WeightLbs);
        hash.AddValue(SupportedUplinkGbps);
        hash.AddValue(SupportedStorage);
        hash.AddValue(RackScalingType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
