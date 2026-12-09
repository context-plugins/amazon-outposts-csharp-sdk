using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The power connector that Amazon Web Services should plan to provide for connections to the hardware. Note the correlation between PowerPhase and PowerConnector. Single-phase AC feed L6-30P – (common in US); 30A; single phase IEC309 (blue) – P+N+E, 6hr; 32 A; single phase Three-phase AC feed AH530P7W (red) – 3P+N+E, 7hr; 30A; three phase AH532P6W (red) – 3P+N+E, 6hr; 32A; three phase CS8365C – (common in US); 3P+E, 50A; three phase
/// </summary>
[JsonConverter(typeof(StringEnumConverter<PowerConnectorSitesRackPhysicalPropertiesRequest>))]
public sealed class PowerConnectorSitesRackPhysicalPropertiesRequest : OpenStringEnum<PowerConnectorSitesRackPhysicalPropertiesRequest>
{
    private PowerConnectorSitesRackPhysicalPropertiesRequest(string value) : base(value)
    {
    }

    public static readonly PowerConnectorSitesRackPhysicalPropertiesRequest L630P = new("L6_30P");

    public static readonly PowerConnectorSitesRackPhysicalPropertiesRequest Iec309 = new("IEC309");

    public static readonly PowerConnectorSitesRackPhysicalPropertiesRequest Ah530P7W = new("AH530P7W");

    public static readonly PowerConnectorSitesRackPhysicalPropertiesRequest Ah532P6W = new("AH532P6W");

    public static readonly PowerConnectorSitesRackPhysicalPropertiesRequest Cs8365C = new("CS8365C");

    public TResult Match<TResult>(Func<TResult> onL630P,
        Func<TResult> onIec309,
        Func<TResult> onAh530P7W,
        Func<TResult> onAh532P6W,
        Func<TResult> onCs8365C,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == L630P => onL630P(),
            _ when this == Iec309 => onIec309(),
            _ when this == Ah530P7W => onAh530P7W(),
            _ when this == Ah532P6W => onAh532P6W(),
            _ when this == Cs8365C => onCs8365C(),
            _ => otherwise(Value)
        };

    public void Match(Action onL630P,
        Action onIec309,
        Action onAh530P7W,
        Action onAh532P6W,
        Action onCs8365C,
        Action<string> otherwise)
    {
        if (this == L630P) onL630P();
        else if (this == Iec309) onIec309();
        else if (this == Ah530P7W) onAh530P7W();
        else if (this == Ah532P6W) onAh532P6W();
        else if (this == Cs8365C) onCs8365C();
        else otherwise(Value);
    }
}
