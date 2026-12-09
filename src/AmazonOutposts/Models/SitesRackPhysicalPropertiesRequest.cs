using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record SitesRackPhysicalPropertiesRequest
{
    /// <summary>
    /// The power draw, in kVA, available at the hardware placement position for the rack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerDrawKva")]
    public PowerDrawKvaSitesRackPhysicalPropertiesRequest? PowerDrawKva { get; init; }

    /// <summary>
    /// The power option that you can provide for hardware. Single-phase AC feed: 200 V to 277 V, 50 Hz or 60 Hz Three-phase AC feed: 346 V to 480 V, 50 Hz or 60 Hz
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerPhase")]
    public PowerPhaseSitesRackPhysicalPropertiesRequest? PowerPhase { get; init; }

    /// <summary>
    /// The power connector that Amazon Web Services should plan to provide for connections to the hardware. Note the correlation between PowerPhase and PowerConnector. Single-phase AC feed L6-30P – (common in US); 30A; single phase IEC309 (blue) – P+N+E, 6hr; 32 A; single phase Three-phase AC feed AH530P7W (red) – 3P+N+E, 7hr; 30A; three phase AH532P6W (red) – 3P+N+E, 6hr; 32A; three phase CS8365C – (common in US); 3P+E, 50A; three phase
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerConnector")]
    public PowerConnectorSitesRackPhysicalPropertiesRequest? PowerConnector { get; init; }

    /// <summary>
    /// Indicates whether the power feed comes above or below the rack.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PowerFeedDrop")]
    public PowerFeedDropSitesRackPhysicalPropertiesRequest? PowerFeedDrop { get; init; }

    /// <summary>
    /// The uplink speed the rack should support for the connection to the Region.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UplinkGbps")]
    public UplinkGbpsSitesRackPhysicalPropertiesRequest? UplinkGbps { get; init; }

    /// <summary>
    /// Racks come with two Outpost network devices. Depending on the supported uplink speed at the site, the Outpost network devices provide a variable number of uplinks. Specify the number of uplinks for each Outpost network device that you intend to use to connect the rack to your network. Note the correlation between UplinkGbps and UplinkCount. 1Gbps - Uplinks available: 1, 2, 4, 6, 8 10Gbps - Uplinks available: 1, 2, 4, 8, 12, 16 40 and 100 Gbps- Uplinks available: 1, 2, 4
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UplinkCount")]
    public UplinkCountSitesRackPhysicalPropertiesRequest? UplinkCount { get; init; }

    /// <summary>
    /// The type of fiber that you will use to attach the Outpost to your network.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("FiberOpticCableType")]
    public FiberOpticCableTypeSitesRackPhysicalPropertiesRequest? FiberOpticCableType { get; init; }

    /// <summary>
    /// The type of optical standard that you will use to attach the Outpost to your network. This field is dependent on uplink speed, fiber type, and distance to the upstream device. For more information about networking requirements for racks, see Network in the Amazon Web Services Outposts User Guide. OPTIC_10GBASE_SR: 10GBASE-SR OPTIC_10GBASE_IR: 10GBASE-IR OPTIC_10GBASE_LR: 10GBASE-LR OPTIC_40GBASE_SR: 40GBASE-SR OPTIC_40GBASE_ESR: 40GBASE-ESR OPTIC_40GBASE_IR4_LR4L: 40GBASE-IR (LR4L) OPTIC_40GBASE_LR4: 40GBASE-LR4 OPTIC_100GBASE_SR4: 100GBASE-SR4 OPTIC_100GBASE_CWDM4: 100GBASE-CWDM4 OPTIC_100GBA
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OpticalStandard")]
    public OpticalStandardSitesRackPhysicalPropertiesRequest? OpticalStandard { get; init; }

    /// <summary>
    /// The maximum rack weight that this site can support. NO_LIMIT is over 2000lbs.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MaximumSupportedWeightLbs")]
    public MaximumSupportedWeightLbsSitesRackPhysicalPropertiesRequest? MaximumSupportedWeightLbs { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
