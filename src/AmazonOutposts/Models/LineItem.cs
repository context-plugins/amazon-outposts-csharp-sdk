using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record LineItem
{
    /// <summary>
    /// The ID of the catalog item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CatalogItemId")]
    public string? CatalogItemId { get; init; }

    /// <summary>
    /// The ID of the line item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LineItemId")]
    public string? LineItemId { get; init; }

    /// <summary>
    /// The quantity of the line item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Quantity")]
    public int? Quantity { get; init; }

    /// <summary>
    /// The status of the line item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusLineItem? Status { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShipmentInformation")]
    public ShipmentInformation? ShipmentInformation { get; init; }

    /// <summary>
    /// Information about assets.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssetInformationList")]
    public IReadOnlyList<LineItemAssetInformation>? AssetInformationList { get; init; }

    /// <summary>
    /// The ID of the previous line item.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousLineItemId")]
    public string? PreviousLineItemId { get; init; }

    /// <summary>
    /// The ID of the previous order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PreviousOrderId")]
    public string? PreviousOrderId { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LineItem? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CatalogItemId.ValueEquals(other.CatalogItemId)
            && LineItemId.ValueEquals(other.LineItemId)
            && Quantity.ValueEquals(other.Quantity)
            && Status.ValueEquals(other.Status)
            && ShipmentInformation.ValueEquals(other.ShipmentInformation)
            && AssetInformationList.ValueEquals(other.AssetInformationList)
            && PreviousLineItemId.ValueEquals(other.PreviousLineItemId)
            && PreviousOrderId.ValueEquals(other.PreviousOrderId)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CatalogItemId);
        hash.AddValue(LineItemId);
        hash.AddValue(Quantity);
        hash.AddValue(Status);
        hash.AddValue(ShipmentInformation);
        hash.AddValue(AssetInformationList);
        hash.AddValue(PreviousLineItemId);
        hash.AddValue(PreviousOrderId);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
