using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record QuoteOption
{
    /// <summary>
    /// The ID of the quote option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("QuoteOptionIdentifier")]
    public string? QuoteOptionIdentifier { get; init; }

    /// <summary>
    /// The capacities included in this quote option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Capacities")]
    public IReadOnlyList<QuoteCapacity>? Capacities { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacitySummary")]
    public CapacitySummary? CapacitySummary { get; init; }

    /// <summary>
    /// The physical specifications for the racks or servers in this quote option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Specifications")]
    public IReadOnlyList<QuoteSpecification>? Specifications { get; init; }

    /// <summary>
    /// The pricing options for this quote option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PricingOptions")]
    public IReadOnlyList<PricingOption>? PricingOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(QuoteOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return QuoteOptionIdentifier.ValueEquals(other.QuoteOptionIdentifier)
            && Capacities.ValueEquals(other.Capacities)
            && CapacitySummary.ValueEquals(other.CapacitySummary)
            && Specifications.ValueEquals(other.Specifications)
            && PricingOptions.ValueEquals(other.PricingOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(QuoteOptionIdentifier);
        hash.AddValue(Capacities);
        hash.AddValue(CapacitySummary);
        hash.AddValue(Specifications);
        hash.AddValue(PricingOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
