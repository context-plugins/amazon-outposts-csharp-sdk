using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonOutposts.Core.Extensions;
using AmazonOutposts.Core.Models;
using AmazonOutposts.Models.Enums;

namespace AmazonOutposts.Models;

public record Subscription
{
    /// <summary>
    /// The ID of the subscription that appears on the Amazon Web Services Billing Center console.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubscriptionId")]
    public string? SubscriptionId { get; init; }

    /// <summary>
    /// The type of subscription which can be one of the following: ORIGINAL - The first order on the Amazon Web Services Outposts. RENEWAL - Renewal requests, both month to month and longer term. CAPACITY_INCREASE - Capacity scaling orders.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubscriptionType")]
    public SubscriptionType? SubscriptionType { get; init; }

    /// <summary>
    /// The status of subscription which can be one of the following: INACTIVE - Subscription requests that are inactive. ACTIVE - Subscription requests that are in progress and have an end date in the future. PENDING - Subscription has been created but billing has not yet commenced because the subscription begin date has not been reached. CANCELLED - Subscription requests that are cancelled.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("SubscriptionStatus")]
    public SubscriptionStatus? SubscriptionStatus { get; init; }

    /// <summary>
    /// The order ID for your subscription.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("OrderIds")]
    public IReadOnlyList<string>? OrderIds { get; init; }

    /// <summary>
    /// The date your subscription starts.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("BeginDate")]
    public DateTimeOffset? BeginDate { get; init; }

    /// <summary>
    /// The date your subscription ends.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("EndDate")]
    public DateTimeOffset? EndDate { get; init; }

    /// <summary>
    /// The currency of the subscription price. Currently only USD is supported.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("Currency")]
    public CurrencySubscription? Currency { get; init; }

    /// <summary>
    /// The amount you are billed each month in the subscription period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("MonthlyRecurringPrice")]
    public double? MonthlyRecurringPrice { get; init; }

    /// <summary>
    /// The amount billed when the subscription is created. This is a one-time charge.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("UpfrontPrice")]
    public double? UpfrontPrice { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Subscription? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return SubscriptionId.ValueEquals(other.SubscriptionId)
            && SubscriptionType.ValueEquals(other.SubscriptionType)
            && SubscriptionStatus.ValueEquals(other.SubscriptionStatus)
            && OrderIds.ValueEquals(other.OrderIds)
            && BeginDate.ValueEquals(other.BeginDate)
            && EndDate.ValueEquals(other.EndDate)
            && Currency.ValueEquals(other.Currency)
            && MonthlyRecurringPrice.ValueEquals(other.MonthlyRecurringPrice)
            && UpfrontPrice.ValueEquals(other.UpfrontPrice)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(SubscriptionId);
        hash.AddValue(SubscriptionType);
        hash.AddValue(SubscriptionStatus);
        hash.AddValue(OrderIds);
        hash.AddValue(BeginDate);
        hash.AddValue(EndDate);
        hash.AddValue(Currency);
        hash.AddValue(MonthlyRecurringPrice);
        hash.AddValue(UpfrontPrice);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
