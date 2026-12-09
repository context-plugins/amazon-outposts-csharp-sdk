using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record Order
{
    /// <summary>
    /// The ID of the Outpost in the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostId")]
    public string? OutpostId { get; init; }

    /// <summary>
    /// The ID of the quote associated with the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteIdentifier")]
    public string? QuoteIdentifier { get; init; }

    /// <summary>
    /// The ID of the quote option associated with the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteOptionIdentifier")]
    public string? QuoteOptionIdentifier { get; init; }

    /// <summary>
    /// The ID of the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderId")]
    public string? OrderId { get; init; }

    /// <summary>
    /// The status of the order. PREPARING - Order is received and being prepared. IN_PROGRESS - Order is either being built or shipped. To get more details, see the line item status. DELIVERED - Order was delivered to the Outpost site. COMPLETED - Order is complete. CANCELLED - Order is cancelled. ERROR - Customer should contact support. The following status are deprecated: RECEIVED, PENDING, PROCESSING, INSTALLING, and FULFILLED.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Status")]
    public StatusAwsOutpostsOrdersApi? Status { get; init; }

    /// <summary>
    /// The line items for the order
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LineItems")]
    public IReadOnlyList<LineItem>? LineItems { get; init; }

    /// <summary>
    /// The payment option for the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentOption")]
    public PaymentOptionAwsOutpostsOrdersApi? PaymentOption { get; init; }

    /// <summary>
    /// The submission date for the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderSubmissionDate")]
    public DateTimeOffset? OrderSubmissionDate { get; init; }

    /// <summary>
    /// The fulfillment date of the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderFulfilledDate")]
    public DateTimeOffset? OrderFulfilledDate { get; init; }

    /// <summary>
    /// The payment term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentTerm")]
    public PaymentTerm? PaymentTerm { get; init; }

    /// <summary>
    /// The type of order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderType")]
    public OrderType? OrderType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Order? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutpostId.ValueEquals(other.OutpostId)
            && QuoteIdentifier.ValueEquals(other.QuoteIdentifier)
            && QuoteOptionIdentifier.ValueEquals(other.QuoteOptionIdentifier)
            && OrderId.ValueEquals(other.OrderId)
            && Status.ValueEquals(other.Status)
            && LineItems.ValueEquals(other.LineItems)
            && PaymentOption.ValueEquals(other.PaymentOption)
            && OrderSubmissionDate.ValueEquals(other.OrderSubmissionDate)
            && OrderFulfilledDate.ValueEquals(other.OrderFulfilledDate)
            && PaymentTerm.ValueEquals(other.PaymentTerm)
            && OrderType.ValueEquals(other.OrderType)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutpostId);
        hash.AddValue(QuoteIdentifier);
        hash.AddValue(QuoteOptionIdentifier);
        hash.AddValue(OrderId);
        hash.AddValue(Status);
        hash.AddValue(LineItems);
        hash.AddValue(PaymentOption);
        hash.AddValue(OrderSubmissionDate);
        hash.AddValue(OrderFulfilledDate);
        hash.AddValue(PaymentTerm);
        hash.AddValue(OrderType);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
