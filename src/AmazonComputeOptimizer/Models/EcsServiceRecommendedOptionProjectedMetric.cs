using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record EcsServiceRecommendedOptionProjectedMetric
{
    /// <summary>
    /// The recommended CPU size for the Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedCpuUnits")]
    public int? RecommendedCpuUnits { get; init; }

    /// <summary>
    /// The recommended memory size for the Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedMemorySize")]
    public int? RecommendedMemorySize { get; init; }

    /// <summary>
    /// An array of objects that describe the projected metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectedMetrics")]
    public IReadOnlyList<EcsServiceProjectedMetric>? ProjectedMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsServiceRecommendedOptionProjectedMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommendedCpuUnits.ValueEquals(other.RecommendedCpuUnits)
            && RecommendedMemorySize.ValueEquals(other.RecommendedMemorySize)
            && ProjectedMetrics.ValueEquals(other.ProjectedMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommendedCpuUnits);
        hash.AddValue(RecommendedMemorySize);
        hash.AddValue(ProjectedMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
