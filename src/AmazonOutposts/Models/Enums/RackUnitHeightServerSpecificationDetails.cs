using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The rack unit height of the server. HEIGHT_2U - 2 rack units. HEIGHT_1U - 1 rack unit.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RackUnitHeightServerSpecificationDetails>))]
public sealed class RackUnitHeightServerSpecificationDetails : OpenStringEnum<RackUnitHeightServerSpecificationDetails>
{
    private RackUnitHeightServerSpecificationDetails(string value) : base(value)
    {
    }

    public static readonly RackUnitHeightServerSpecificationDetails Height42U = new("HEIGHT_42U");

    public static readonly RackUnitHeightServerSpecificationDetails Height2U = new("HEIGHT_2U");

    public static readonly RackUnitHeightServerSpecificationDetails Height1U = new("HEIGHT_1U");

    public TResult Match<TResult>(Func<TResult> onHeight42U,
        Func<TResult> onHeight2U,
        Func<TResult> onHeight1U,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == Height42U => onHeight42U(),
            _ when this == Height2U => onHeight2U(),
            _ when this == Height1U => onHeight1U(),
            _ => otherwise(Value)
        };

    public void Match(Action onHeight42U, Action onHeight2U, Action onHeight1U, Action<string> otherwise)
    {
        if (this == Height42U) onHeight42U();
        else if (this == Height2U) onHeight2U();
        else if (this == Height1U) onHeight1U();
        else otherwise(Value);
    }
}
