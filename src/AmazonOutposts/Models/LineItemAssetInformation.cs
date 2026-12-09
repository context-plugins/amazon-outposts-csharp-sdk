using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record LineItemAssetInformation
{
    /// <summary>
    /// The ID of the asset. An Outpost asset can be a single server within an Outposts rack or an Outposts server configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AssetId")]
    public string? AssetId { get; init; }

    /// <summary>
    /// The MAC addresses of the asset.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MacAddressList")]
    public IReadOnlyList<string>? MacAddressList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LineItemAssetInformation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AssetId.ValueEquals(other.AssetId)
            && MacAddressList.ValueEquals(other.MacAddressList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AssetId);
        hash.AddValue(MacAddressList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
