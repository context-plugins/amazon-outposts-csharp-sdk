using System;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record RenewalsRequest
{
    /// <summary>
    /// The payment option.
    /// </summary>
    [JsonPropertyName("PaymentOption")]
    public required PaymentOption PaymentOption
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The payment term.
    /// </summary>
    [JsonPropertyName("PaymentTerm")]
    public required PaymentTerm PaymentTerm
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The ID or ARN of the Outpost.
    /// </summary>
    [JsonPropertyName("OutpostIdentifier")]
    public required string OutpostIdentifier
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ClientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
