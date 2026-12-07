using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record LambdaFunctionMemoryProjectedMetric
{
    /// <summary>
    /// The name of the projected utilization metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public NameLambdaFunctionMemoryProjectedMetric? Name { get; init; }

    /// <summary>
    /// The statistic of the projected utilization metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statistic")]
    public StatisticLambdaFunctionMemoryProjectedMetric? Statistic { get; init; }

    /// <summary>
    /// The values of the projected utilization metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public double? Value { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
