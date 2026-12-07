using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record AcoAutomationEstimatedMonthlySavings
{
    /// <summary>
    /// The currency of the estimated savings.
    /// </summary>
    [JsonPropertyName("currency")]
    public required string Currency
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The estimated monthly savings before applying any discounts.
    /// </summary>
    [JsonPropertyName("beforeDiscountSavings")]
    public required double BeforeDiscountSavings { get; init; }

    /// <summary>
    /// The estimated monthly savings after applying any discounts.
    /// </summary>
    [JsonPropertyName("afterDiscountSavings")]
    public required double AfterDiscountSavings { get; init; }

    /// <summary>
    /// The mode used to calculate savings, either BeforeDiscount or AfterDiscount.
    /// </summary>
    [JsonPropertyName("savingsEstimationMode")]
    public required SavingsEstimationMode SavingsEstimationMode
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
