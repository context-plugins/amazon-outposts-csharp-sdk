using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record RackPhysicalProperties
{
    /// <summary>
    /// The power draw available at the hardware placement position for the rack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerDrawKva")]
    public PowerDrawKva? PowerDrawKva { get; init; }

    /// <summary>
    /// The power option that you can provide for hardware.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerPhase")]
    public PowerPhase? PowerPhase { get; init; }

    /// <summary>
    /// The power connector for the hardware.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerConnector")]
    public PowerConnector? PowerConnector { get; init; }

    /// <summary>
    /// The position of the power feed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerFeedDrop")]
    public PowerFeedDrop? PowerFeedDrop { get; init; }

    /// <summary>
    /// The uplink speed the rack supports for the connection to the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UplinkGbps")]
    public UplinkGbps? UplinkGbps { get; init; }

    /// <summary>
    /// The number of uplinks each Outpost network device.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UplinkCount")]
    public UplinkCount? UplinkCount { get; init; }

    /// <summary>
    /// The type of fiber used to attach the Outpost to the network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FiberOpticCableType")]
    public FiberOpticCableType? FiberOpticCableType { get; init; }

    /// <summary>
    /// The type of optical standard used to attach the Outpost to the network. This field is dependent on uplink speed, fiber type, and distance to the upstream device. For more information about networking requirements for racks, see Network in the Amazon Web Services Outposts User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpticalStandard")]
    public OpticalStandard? OpticalStandard { get; init; }

    /// <summary>
    /// The maximum rack weight that this site can support. NO_LIMIT is over 2000 lbs (907 kg).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumSupportedWeightLbs")]
    public MaximumSupportedWeightLbs? MaximumSupportedWeightLbs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
