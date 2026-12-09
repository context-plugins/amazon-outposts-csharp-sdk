using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;

namespace AmazonOutposts.Models;

public record ConnectionsRequest
{
    /// <summary>
    /// The serial number of the dongle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("DeviceSerialNumber")]
    public string? DeviceSerialNumber { get; init; }

    /// <summary>
    /// The ID of the Outpost server.
    /// </summary>
    [JsonPropertyName("AssetId")]
    public required string AssetId
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The public key of the client.
    /// </summary>
    [JsonPropertyName("ClientPublicKey")]
    public required string ClientPublicKey
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The device index of the network interface on the Outpost server.
    /// </summary>
    [JsonPropertyName("NetworkInterfaceDeviceIndex")]
    public required int NetworkInterfaceDeviceIndex { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
