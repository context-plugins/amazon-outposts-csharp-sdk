using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record QuotesRequest
{
    /// <summary>
    /// The ID or ARN of the Outpost to associate with the quote. If not specified, the quote is created without an Outpost association.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostIdentifier")]
    public string? OutpostIdentifier { get; init; }

    /// <summary>
    /// The country code for the Outpost site location.
    /// </summary>
    [JsonPropertyName("CountryCode")]
    public required string CountryCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The capacity requirements for the quote. Each entry specifies a capacity type (such as Amazon EC2), the unit, and the quantity. For Amazon EC2, the quantity is the number of additional instances to add to the Outpost. For Amazon EBS and Amazon S3, the quantity is the total desired end-state capacity of the Outpost.
    /// </summary>
    [JsonPropertyName("RequestedCapacities")]
    public required IReadOnlyList<QuoteCapacity> RequestedCapacities
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The physical constraints for the quote, such as maximum number of racks, maximum power draw per rack, or maximum weight per rack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedConstraints")]
    public IReadOnlyList<QuoteConstraint>? RequestedConstraints { get; init; }

    /// <summary>
    /// The payment options to include in the quote pricing. If not specified, all available payment options are returned.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RequestedPaymentOptions")]
    public IReadOnlyList<RequestedPaymentOption>? RequestedPaymentOptions { get; init; }

    /// <summary>
    /// The payment terms to include in the quote pricing. If not specified, all available payment terms are returned.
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

    public virtual bool Equals(QuotesRequest? other)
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
