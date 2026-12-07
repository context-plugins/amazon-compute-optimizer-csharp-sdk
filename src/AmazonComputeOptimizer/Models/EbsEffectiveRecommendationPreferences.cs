using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record EbsEffectiveRecommendationPreferences
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsEstimationMode")]
    public EbsSavingsEstimationMode? SavingsEstimationMode { get; init; }

    /// <summary>
    /// The number of days for which utilization metrics were analyzed for the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriod")]
    public LookBackPeriodEbsEffectiveRecommendationPreferences? LookBackPeriod { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
