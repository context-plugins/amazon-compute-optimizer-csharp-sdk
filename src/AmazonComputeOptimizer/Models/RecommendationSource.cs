using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record RecommendationSource
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the recommendation source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendationSourceArn")]
    public string? RecommendationSourceArn { get; init; }

    /// <summary>
    /// The resource type of the recommendation source.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendationSourceType")]
    public RecommendationSourceType? RecommendationSourceType { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
