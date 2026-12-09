using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record OrdersRequest
{
    /// <summary>
    /// The ID or the Amazon Resource Name (ARN) of the Outpost.
    /// </summary>
    [JsonPropertyName("OutpostIdentifier")]
    public required string OutpostIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID of the quote to use for the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteIdentifier")]
    public string? QuoteIdentifier { get; init; }

    /// <summary>
    /// The ID of the quote option to use for the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteOptionIdentifier")]
    public string? QuoteOptionIdentifier { get; init; }

    /// <summary>
    /// The line items that make up the order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("LineItems")]
    public IReadOnlyList<LineItemRequest>? LineItems { get; init; }

    /// <summary>
    /// The payment option.
    /// </summary>
    [JsonPropertyName("PaymentOption")]
    public required PaymentOptionOrdersRequest PaymentOption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment terms.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentTerm")]
    public PaymentTermOrdersRequest? PaymentTerm { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrdersRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutpostIdentifier.ValueEquals(other.OutpostIdentifier)
            && QuoteIdentifier.ValueEquals(other.QuoteIdentifier)
            && QuoteOptionIdentifier.ValueEquals(other.QuoteOptionIdentifier)
            && LineItems.ValueEquals(other.LineItems)
            && PaymentOption.ValueEquals(other.PaymentOption)
            && PaymentTerm.ValueEquals(other.PaymentTerm)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutpostIdentifier);
        hash.AddValue(QuoteIdentifier);
        hash.AddValue(QuoteOptionIdentifier);
        hash.AddValue(LineItems);
        hash.AddValue(PaymentOption);
        hash.AddValue(PaymentTerm);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
