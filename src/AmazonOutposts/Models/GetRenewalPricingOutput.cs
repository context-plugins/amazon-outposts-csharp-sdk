using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record GetRenewalPricingOutput
{
    /// <summary>
    /// The result of the pricing request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PricingResult")]
    public PricingResult? PricingResult { get; init; }

    /// <summary>
    /// The pricing options for the specified Outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PricingOptions")]
    public IReadOnlyList<PricingOption>? PricingOptions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRenewalPricingOutput? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return PricingResult.ValueEquals(other.PricingResult)
            && PricingOptions.ValueEquals(other.PricingOptions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(PricingResult);
        hash.AddValue(PricingOptions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
