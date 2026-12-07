using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record EcsEffectiveRecommendationPreferences
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsEstimationMode")]
    public EcsSavingsEstimationMode? SavingsEstimationMode { get; init; }

    /// <summary>
    /// The number of days the Amazon ECS service utilization metrics were analyzed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriod")]
    public LookBackPeriodEcsEffectiveRecommendationPreferences? LookBackPeriod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
