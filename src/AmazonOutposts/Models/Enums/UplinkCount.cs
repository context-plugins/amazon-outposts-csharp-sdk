using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The number of uplinks each Outpost network device.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<UplinkCount>))]
public sealed class UplinkCount : OpenStringEnum<UplinkCount>
{
    private UplinkCount(string value) : base(value)
    {
    }

    public static readonly UplinkCount UplinkCount1 = new("UPLINK_COUNT_1");

    public static readonly UplinkCount UplinkCount2 = new("UPLINK_COUNT_2");

    public static readonly UplinkCount UplinkCount3 = new("UPLINK_COUNT_3");

    public static readonly UplinkCount UplinkCount4 = new("UPLINK_COUNT_4");

    public static readonly UplinkCount UplinkCount5 = new("UPLINK_COUNT_5");

    public static readonly UplinkCount UplinkCount6 = new("UPLINK_COUNT_6");

    public static readonly UplinkCount UplinkCount7 = new("UPLINK_COUNT_7");

    public static readonly UplinkCount UplinkCount8 = new("UPLINK_COUNT_8");

    public static readonly UplinkCount UplinkCount12 = new("UPLINK_COUNT_12");

    public static readonly UplinkCount UplinkCount16 = new("UPLINK_COUNT_16");

    public TResult Match<TResult>(Func<TResult> onUplinkCount1,
        Func<TResult> onUplinkCount2,
        Func<TResult> onUplinkCount3,
        Func<TResult> onUplinkCount4,
        Func<TResult> onUplinkCount5,
        Func<TResult> onUplinkCount6,
        Func<TResult> onUplinkCount7,
        Func<TResult> onUplinkCount8,
        Func<TResult> onUplinkCount12,
        Func<TResult> onUplinkCount16,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UplinkCount1 => onUplinkCount1(),
            _ when this == UplinkCount2 => onUplinkCount2(),
            _ when this == UplinkCount3 => onUplinkCount3(),
            _ when this == UplinkCount4 => onUplinkCount4(),
            _ when this == UplinkCount5 => onUplinkCount5(),
            _ when this == UplinkCount6 => onUplinkCount6(),
            _ when this == UplinkCount7 => onUplinkCount7(),
            _ when this == UplinkCount8 => onUplinkCount8(),
            _ when this == UplinkCount12 => onUplinkCount12(),
            _ when this == UplinkCount16 => onUplinkCount16(),
            _ => otherwise(Value)
        };

    public void Match(Action onUplinkCount1,
        Action onUplinkCount2,
        Action onUplinkCount3,
        Action onUplinkCount4,
        Action onUplinkCount5,
        Action onUplinkCount6,
        Action onUplinkCount7,
        Action onUplinkCount8,
        Action onUplinkCount12,
        Action onUplinkCount16,
        Action<string> otherwise)
    {
        if (this == UplinkCount1) onUplinkCount1();
        else if (this == UplinkCount2) onUplinkCount2();
        else if (this == UplinkCount3) onUplinkCount3();
        else if (this == UplinkCount4) onUplinkCount4();
        else if (this == UplinkCount5) onUplinkCount5();
        else if (this == UplinkCount6) onUplinkCount6();
        else if (this == UplinkCount7) onUplinkCount7();
        else if (this == UplinkCount8) onUplinkCount8();
        else if (this == UplinkCount12) onUplinkCount12();
        else if (this == UplinkCount16) onUplinkCount16();
        else otherwise(Value);
    }
}
