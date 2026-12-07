using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record RulePreviewTotal
{
    /// <summary>
    /// The total number of recommended actions matching the rule preview configuration.
    /// </summary>
    [JsonPropertyName("recommendedActionCount")]
    public required int RecommendedActionCount { get; init; }

    [JsonPropertyName("estimatedMonthlySavings")]
    public required AcoAutomationEstimatedMonthlySavings EstimatedMonthlySavings
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
