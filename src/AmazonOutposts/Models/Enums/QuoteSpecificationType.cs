using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Enum;

namespace AmazonOutposts.Models.Enums;

/// <summary>
/// The type of specification. Valid values are NEW_RACK, UPDATED_RACK, EXISTING_RACK, and SERVER.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<QuoteSpecificationType>))]
public sealed class QuoteSpecificationType : OpenStringEnum<QuoteSpecificationType>
{
    private QuoteSpecificationType(string value) : base(value)
    {
    }

    public static readonly QuoteSpecificationType UpdatedRack = new("UPDATED_RACK");

    public static readonly QuoteSpecificationType NewRack = new("NEW_RACK");

    public static readonly QuoteSpecificationType ExistingRack = new("EXISTING_RACK");

    public static readonly QuoteSpecificationType Server = new("SERVER");

    public TResult Match<TResult>(Func<TResult> onUpdatedRack,
        Func<TResult> onNewRack,
        Func<TResult> onExistingRack,
        Func<TResult> onServer,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == UpdatedRack => onUpdatedRack(),
            _ when this == NewRack => onNewRack(),
            _ when this == ExistingRack => onExistingRack(),
            _ when this == Server => onServer(),
            _ => otherwise(Value)
        };

    public void Match(Action onUpdatedRack,
        Action onNewRack,
        Action onExistingRack,
        Action onServer,
        Action<string> otherwise)
    {
        if (this == UpdatedRack) onUpdatedRack();
        else if (this == NewRack) onNewRack();
        else if (this == ExistingRack) onExistingRack();
        else if (this == Server) onServer();
        else otherwise(Value);
    }
}
