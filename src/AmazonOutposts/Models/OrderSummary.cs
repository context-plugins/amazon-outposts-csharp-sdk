using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record OrderSummary
{
    /// <summary>
    /// The ID of the Outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostId")]
    public string? OutpostId { get; init; }

    /// <summary>
    /// The ID of the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderId")]
    public string? OrderId { get; init; }

    /// <summary>
    /// The type of order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderType")]
    public OrderType? OrderType { get; init; }

    /// <summary>
    /// The status of the order. PREPARING - Order is received and is being prepared. IN_PROGRESS - Order is either being built, shipped, or installed. For more information, see the LineItem status. COMPLETED - Order is complete. CANCELLED - Order is cancelled. ERROR - Customer should contact support. The following statuses are deprecated: RECEIVED, PENDING, PROCESSING, INSTALLING, and FULFILLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public Status? Status { get; init; }

    /// <summary>
    /// The status of all line items in the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LineItemCountsByStatus")]
    public IReadOnlyDictionary<string, int>? LineItemCountsByStatus
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    /// <summary>
    /// The submission date for the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderSubmissionDate")]
    public DateTimeOffset? OrderSubmissionDate { get; init; }

    /// <summary>
    /// The fulfilment date for the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderFulfilledDate")]
    public DateTimeOffset? OrderFulfilledDate { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrderSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutpostId.ValueEquals(other.OutpostId)
            && OrderId.ValueEquals(other.OrderId)
            && OrderType.ValueEquals(other.OrderType)
            && Status.ValueEquals(other.Status)
            && LineItemCountsByStatus.ValueEquals(other.LineItemCountsByStatus)
            && OrderSubmissionDate.ValueEquals(other.OrderSubmissionDate)
            && OrderFulfilledDate.ValueEquals(other.OrderFulfilledDate)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutpostId);
        hash.AddValue(OrderId);
        hash.AddValue(OrderType);
        hash.AddValue(Status);
        hash.AddValue(LineItemCountsByStatus);
        hash.AddValue(OrderSubmissionDate);
        hash.AddValue(OrderFulfilledDate);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
