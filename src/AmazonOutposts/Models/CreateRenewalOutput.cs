using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record CreateRenewalOutput
{
    /// <summary>
    /// The payment option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentOption")]
    public PaymentOption? PaymentOption { get; init; }

    /// <summary>
    /// The payment term.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("PaymentTerm")]
    public PaymentTerm? PaymentTerm { get; init; }

    /// <summary>
    /// The ID of the Outpost.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OutpostId")]
    public string? OutpostId { get; init; }

    /// <summary>
    /// The upfront price of the renewal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpfrontPrice")]
    public double? UpfrontPrice { get; init; }

    /// <summary>
    /// The monthly recurring price of the renewal.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonthlyRecurringPrice")]
    public double? MonthlyRecurringPrice { get; init; }

    /// <summary>
    /// The currency of the renewal price.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Currency")]
    public Currency? Currency { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
