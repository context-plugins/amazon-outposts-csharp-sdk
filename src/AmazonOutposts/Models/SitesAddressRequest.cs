using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record SitesAddressRequest
{
    /// <summary>
    /// The type of the address.
    /// </summary>
    [JsonPropertyName("AddressType")]
    public required AddressTypeVariantSppsnu AddressType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("Address")]
    public required Address Address
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
