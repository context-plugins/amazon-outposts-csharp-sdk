using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record Address
{
    /// <summary>
    /// The name of the contact.
    /// </summary>
    [JsonPropertyName("ContactName")]
    public required string ContactName
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The phone number of the contact, including the country code (for example, +12065550100).
    /// </summary>
    [JsonPropertyName("ContactPhoneNumber")]
    public required string ContactPhoneNumber
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The first line of the address.
    /// </summary>
    [JsonPropertyName("AddressLine1")]
    public required string AddressLine1
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The second line of the address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressLine2")]
    public string? AddressLine2 { get; init; }

    /// <summary>
    /// The third line of the address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("AddressLine3")]
    public string? AddressLine3 { get; init; }

    /// <summary>
    /// The city for the address.
    /// </summary>
    [JsonPropertyName("City")]
    public required string City
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The state for the address.
    /// </summary>
    [JsonPropertyName("StateOrRegion")]
    public required string StateOrRegion
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The district or county for the address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DistrictOrCounty")]
    public string? DistrictOrCounty { get; init; }

    /// <summary>
    /// The postal code for the address.
    /// </summary>
    [JsonPropertyName("PostalCode")]
    public required string PostalCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ISO-3166 two-letter country code for the address.
    /// </summary>
    [JsonPropertyName("CountryCode")]
    public required string CountryCode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The municipality for the address.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Municipality")]
    public string? Municipality { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
