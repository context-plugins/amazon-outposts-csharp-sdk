using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record Quote
{
    /// <summary>
    /// The ID of the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteId")]
    public string? QuoteId { get; init; }

    /// <summary>
    /// The ID of the account that owns the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The status of the quote. CREATED - The quote has been created and is available for review. ORDER_SUBMITTED - An order has been submitted for the quote. EXPIRED - The quote has expired and can no longer be used to submit an order.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteStatus")]
    public QuoteStatus? QuoteStatus { get; init; }

    /// <summary>
    /// A message about the status of the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("StatusMessage")]
    public string? StatusMessage { get; init; }

    /// <summary>
    /// The ARN of the Outpost associated with the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostArn")]
    public string? OutpostArn { get; init; }

    /// <summary>
    /// The country code for the Outpost site location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CountryCode")]
    public string? CountryCode { get; init; }

    /// <summary>
    /// The capacity requirements specified in the quote request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedCapacities")]
    public IReadOnlyList<QuoteCapacity>? RequestedCapacities { get; init; }

    /// <summary>
    /// The physical constraints specified in the quote request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedConstraints")]
    public IReadOnlyList<QuoteConstraint>? RequestedConstraints { get; init; }

    /// <summary>
    /// The payment options specified in the quote request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedPaymentOptions")]
    public IReadOnlyList<RequestedPaymentOption>? RequestedPaymentOptions { get; init; }

    /// <summary>
    /// The payment terms specified in the quote request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedPaymentTerms")]
    public IReadOnlyList<RequestedPaymentTerm>? RequestedPaymentTerms { get; init; }

    /// <summary>
    /// The configuration and pricing options for the quote. Each option includes capacity details, physical specifications, and pricing information.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteOptions")]
    public IReadOnlyList<QuoteOption>? QuoteOptions { get; init; }

    /// <summary>
    /// The requirements that must be met before an order can be submitted for the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderingRequirements")]
    public IReadOnlyList<OrderingRequirement>? OrderingRequirements { get; init; }

    /// <summary>
    /// The ID of the order submitted for the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubmittedOrderId")]
    public string? SubmittedOrderId { get; init; }

    /// <summary>
    /// The date the quote was created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CreatedDate")]
    public DateTimeOffset? CreatedDate { get; init; }

    /// <summary>
    /// The date the quote expires.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExpirationDate")]
    public DateTimeOffset? ExpirationDate { get; init; }

    /// <summary>
    /// The description of the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Quote? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QuoteId.ValueEquals(other.QuoteId)
            && AccountId.ValueEquals(other.AccountId)
            && QuoteStatus.ValueEquals(other.QuoteStatus)
            && StatusMessage.ValueEquals(other.StatusMessage)
            && OutpostArn.ValueEquals(other.OutpostArn)
            && CountryCode.ValueEquals(other.CountryCode)
            && RequestedCapacities.ValueEquals(other.RequestedCapacities)
            && RequestedConstraints.ValueEquals(other.RequestedConstraints)
            && RequestedPaymentOptions.ValueEquals(other.RequestedPaymentOptions)
            && RequestedPaymentTerms.ValueEquals(other.RequestedPaymentTerms)
            && QuoteOptions.ValueEquals(other.QuoteOptions)
            && OrderingRequirements.ValueEquals(other.OrderingRequirements)
            && SubmittedOrderId.ValueEquals(other.SubmittedOrderId)
            && CreatedDate.ValueEquals(other.CreatedDate)
            && ExpirationDate.ValueEquals(other.ExpirationDate)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QuoteId);
        hash.AddValue(AccountId);
        hash.AddValue(QuoteStatus);
        hash.AddValue(StatusMessage);
        hash.AddValue(OutpostArn);
        hash.AddValue(CountryCode);
        hash.AddValue(RequestedCapacities);
        hash.AddValue(RequestedConstraints);
        hash.AddValue(RequestedPaymentOptions);
        hash.AddValue(RequestedPaymentTerms);
        hash.AddValue(QuoteOptions);
        hash.AddValue(OrderingRequirements);
        hash.AddValue(SubmittedOrderId);
        hash.AddValue(CreatedDate);
        hash.AddValue(ExpirationDate);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
