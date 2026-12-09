using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record ShipmentInformation
{
    /// <summary>
    /// The tracking number of the shipment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShipmentTrackingNumber")]
    public string? ShipmentTrackingNumber { get; init; }

    /// <summary>
    /// The carrier of the shipment.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ShipmentCarrier")]
    public ShipmentCarrier? ShipmentCarrier { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
