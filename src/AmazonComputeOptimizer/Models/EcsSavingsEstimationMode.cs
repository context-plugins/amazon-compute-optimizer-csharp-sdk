using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record EcsSavingsEstimationMode
{
    /// <summary>
    /// Describes the source for calculating the savings opportunity for Amazon ECS services.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("source")]
    public SourceEcsSavingsEstimationMode? Source { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
