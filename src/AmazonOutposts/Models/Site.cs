using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record Site
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteId")]
    public string? SiteId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AccountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Name")]
    public string? Name { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Description")]
    public string? Description { get; init; }

    /// <summary>
    /// The site tags.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Tags")]
    public IReadOnlyDictionary<string, string>? Tags
    {
        get;
        init => field = value?.ToOrdinalDictionary();
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SiteArn")]
    public string? SiteArn { get; init; }

    /// <summary>
    /// Notes about a site.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Notes")]
    public string? Notes { get; init; }

    /// <summary>
    /// The ISO-3166 two-letter country code where the hardware is installed and powered on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingAddressCountryCode")]
    public string? OperatingAddressCountryCode { get; init; }

    /// <summary>
    /// State or region where the hardware is installed and powered on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingAddressStateOrRegion")]
    public string? OperatingAddressStateOrRegion { get; init; }

    /// <summary>
    /// City where the hardware is installed and powered on.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OperatingAddressCity")]
    public string? OperatingAddressCity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("RackPhysicalProperties")]
    public RackPhysicalProperties? RackPhysicalProperties { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Site? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SiteId.ValueEquals(other.SiteId)
            && AccountId.ValueEquals(other.AccountId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && Tags.ValueEquals(other.Tags)
            && SiteArn.ValueEquals(other.SiteArn)
            && Notes.ValueEquals(other.Notes)
            && OperatingAddressCountryCode.ValueEquals(other.OperatingAddressCountryCode)
            && OperatingAddressStateOrRegion.ValueEquals(other.OperatingAddressStateOrRegion)
            && OperatingAddressCity.ValueEquals(other.OperatingAddressCity)
            && RackPhysicalProperties.ValueEquals(other.RackPhysicalProperties)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SiteId);
        hash.AddValue(AccountId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(Tags);
        hash.AddValue(SiteArn);
        hash.AddValue(Notes);
        hash.AddValue(OperatingAddressCountryCode);
        hash.AddValue(OperatingAddressStateOrRegion);
        hash.AddValue(OperatingAddressCity);
        hash.AddValue(RackPhysicalProperties);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
