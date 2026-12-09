using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of optical standard used to attach the Outpost to the network. This field is dependent on uplink speed, fiber type, and distance to the upstream device. For more information about networking requirements for racks, see Network in the Amazon Web Services Outposts User Guide.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<OpticalStandard>))]
public sealed class OpticalStandard : OpenStringEnum<OpticalStandard>
{
    private OpticalStandard(string value) : base(value)
    {
    }

    public static readonly OpticalStandard Optic10GbaseSr = new("OPTIC_10GBASE_SR");

    public static readonly OpticalStandard Optic10GbaseIr = new("OPTIC_10GBASE_IR");

    public static readonly OpticalStandard Optic10GbaseLr = new("OPTIC_10GBASE_LR");

    public static readonly OpticalStandard Optic40GbaseSr = new("OPTIC_40GBASE_SR");

    public static readonly OpticalStandard Optic40GbaseEsr = new("OPTIC_40GBASE_ESR");

    public static readonly OpticalStandard Optic40GbaseIr4Lr4L = new("OPTIC_40GBASE_IR4_LR4L");

    public static readonly OpticalStandard Optic40GbaseLr4 = new("OPTIC_40GBASE_LR4");

    public static readonly OpticalStandard Optic100GbaseSr4 = new("OPTIC_100GBASE_SR4");

    public static readonly OpticalStandard Optic100GbaseCwdm4 = new("OPTIC_100GBASE_CWDM4");

    public static readonly OpticalStandard Optic100GbaseLr4 = new("OPTIC_100GBASE_LR4");

    public static readonly OpticalStandard Optic100GPsm4Msa = new("OPTIC_100G_PSM4_MSA");

    public static readonly OpticalStandard Optic1000BaseLx = new("OPTIC_1000BASE_LX");

    public static readonly OpticalStandard Optic1000BaseSx = new("OPTIC_1000BASE_SX");

    public TResult Match<TResult>(Func<TResult> onOptic10GbaseSr,
        Func<TResult> onOptic10GbaseIr,
        Func<TResult> onOptic10GbaseLr,
        Func<TResult> onOptic40GbaseSr,
        Func<TResult> onOptic40GbaseEsr,
        Func<TResult> onOptic40GbaseIr4Lr4L,
        Func<TResult> onOptic40GbaseLr4,
        Func<TResult> onOptic100GbaseSr4,
        Func<TResult> onOptic100GbaseCwdm4,
        Func<TResult> onOptic100GbaseLr4,
        Func<TResult> onOptic100GPsm4Msa,
        Func<TResult> onOptic1000BaseLx,
        Func<TResult> onOptic1000BaseSx,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Optic10GbaseSr => onOptic10GbaseSr(),
            _ when this == Optic10GbaseIr => onOptic10GbaseIr(),
            _ when this == Optic10GbaseLr => onOptic10GbaseLr(),
            _ when this == Optic40GbaseSr => onOptic40GbaseSr(),
            _ when this == Optic40GbaseEsr => onOptic40GbaseEsr(),
            _ when this == Optic40GbaseIr4Lr4L => onOptic40GbaseIr4Lr4L(),
            _ when this == Optic40GbaseLr4 => onOptic40GbaseLr4(),
            _ when this == Optic100GbaseSr4 => onOptic100GbaseSr4(),
            _ when this == Optic100GbaseCwdm4 => onOptic100GbaseCwdm4(),
            _ when this == Optic100GbaseLr4 => onOptic100GbaseLr4(),
            _ when this == Optic100GPsm4Msa => onOptic100GPsm4Msa(),
            _ when this == Optic1000BaseLx => onOptic1000BaseLx(),
            _ when this == Optic1000BaseSx => onOptic1000BaseSx(),
            _ => otherwise(Value)
        };

    public void Match(Action onOptic10GbaseSr,
        Action onOptic10GbaseIr,
        Action onOptic10GbaseLr,
        Action onOptic40GbaseSr,
        Action onOptic40GbaseEsr,
        Action onOptic40GbaseIr4Lr4L,
        Action onOptic40GbaseLr4,
        Action onOptic100GbaseSr4,
        Action onOptic100GbaseCwdm4,
        Action onOptic100GbaseLr4,
        Action onOptic100GPsm4Msa,
        Action onOptic1000BaseLx,
        Action onOptic1000BaseSx,
        Action<string> otherwise)
    {
        if (this == Optic10GbaseSr) onOptic10GbaseSr();
        else if (this == Optic10GbaseIr) onOptic10GbaseIr();
        else if (this == Optic10GbaseLr) onOptic10GbaseLr();
        else if (this == Optic40GbaseSr) onOptic40GbaseSr();
        else if (this == Optic40GbaseEsr) onOptic40GbaseEsr();
        else if (this == Optic40GbaseIr4Lr4L) onOptic40GbaseIr4Lr4L();
        else if (this == Optic40GbaseLr4) onOptic40GbaseLr4();
        else if (this == Optic100GbaseSr4) onOptic100GbaseSr4();
        else if (this == Optic100GbaseCwdm4) onOptic100GbaseCwdm4();
        else if (this == Optic100GbaseLr4) onOptic100GbaseLr4();
        else if (this == Optic100GPsm4Msa) onOptic100GPsm4Msa();
        else if (this == Optic1000BaseLx) onOptic1000BaseLx();
        else if (this == Optic1000BaseSx) onOptic1000BaseSx();
        else otherwise(Value);
    }
}
