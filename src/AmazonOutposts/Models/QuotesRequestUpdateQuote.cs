using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record QuotesRequestUpdateQuote
{
    /// <summary>
    /// The ID or ARN of the Outpost to associate with the quote. Specify an empty string to remove the Outpost association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostIdentifier")]
    public string? OutpostIdentifier { get; init; }

    /// <summary>
    /// The country code for the Outpost site location.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CountryCode")]
    public string? CountryCode { get; init; }

    /// <summary>
    /// The updated capacity requirements for the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedCapacities")]
    public IReadOnlyList<QuoteCapacity>? RequestedCapacities { get; init; }

    /// <summary>
    /// The updated physical constraints for the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedConstraints")]
    public IReadOnlyList<QuoteConstraint>? RequestedConstraints { get; init; }

    /// <summary>
    /// The updated payment options to include in the quote pricing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedPaymentOptions")]
    public IReadOnlyList<RequestedPaymentOption>? RequestedPaymentOptions { get; init; }

    /// <summary>
    /// The updated payment terms to include in the quote pricing.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedPaymentTerms")]
    public IReadOnlyList<RequestedPaymentTerm>? RequestedPaymentTerms { get; init; }

    /// <summary>
    /// A description for the quote.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QuotesRequestUpdateQuote? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return OutpostIdentifier.ValueEquals(other.OutpostIdentifier)
            && CountryCode.ValueEquals(other.CountryCode)
            && RequestedCapacities.ValueEquals(other.RequestedCapacities)
            && RequestedConstraints.ValueEquals(other.RequestedConstraints)
            && RequestedPaymentOptions.ValueEquals(other.RequestedPaymentOptions)
            && RequestedPaymentTerms.ValueEquals(other.RequestedPaymentTerms)
            && Description.ValueEquals(other.Description)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(OutpostIdentifier);
        hash.AddValue(CountryCode);
        hash.AddValue(RequestedCapacities);
        hash.AddValue(RequestedConstraints);
        hash.AddValue(RequestedPaymentOptions);
        hash.AddValue(RequestedPaymentTerms);
        hash.AddValue(Description);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
