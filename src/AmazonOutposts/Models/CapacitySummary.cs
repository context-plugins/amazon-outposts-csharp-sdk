using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record CapacitySummary
{
    /// <summary>
    /// The existing capacities on the Outpost before the quote is fulfilled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ExistingCapacities")]
    public IReadOnlyList<QuoteCapacity>? ExistingCapacities { get; init; }

    /// <summary>
    /// The final capacities on the Outpost after the quote is fulfilled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FinalCapacities")]
    public IReadOnlyList<QuoteCapacity>? FinalCapacities { get; init; }

    /// <summary>
    /// The change in capacity between the existing and final state.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("CapacityChange")]
    public IReadOnlyList<QuoteCapacity>? CapacityChange { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CapacitySummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ExistingCapacities.ValueEquals(other.ExistingCapacities)
            && FinalCapacities.ValueEquals(other.FinalCapacities)
            && CapacityChange.ValueEquals(other.CapacityChange)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ExistingCapacities);
        hash.AddValue(FinalCapacities);
        hash.AddValue(CapacityChange);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
