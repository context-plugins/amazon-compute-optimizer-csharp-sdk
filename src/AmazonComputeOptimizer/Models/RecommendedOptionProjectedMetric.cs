using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record RecommendedOptionProjectedMetric
{
    /// <summary>
    /// The recommended instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedInstanceType")]
    public string? RecommendedInstanceType { get; init; }

    /// <summary>
    /// The rank of the recommendation option projected metric. The top recommendation option is ranked as 1. The projected metric rank correlates to the recommendation option rank. For example, the projected metric ranked as 1 is related to the recommendation option that is also ranked as 1 in the same response.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rank")]
    public int? Rank { get; init; }

    /// <summary>
    /// An array of objects that describe a projected utilization metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectedMetrics")]
    public IReadOnlyList<ProjectedMetric>? ProjectedMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecommendedOptionProjectedMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommendedInstanceType.ValueEquals(other.RecommendedInstanceType)
            && Rank.ValueEquals(other.Rank)
            && ProjectedMetrics.ValueEquals(other.ProjectedMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommendedInstanceType);
        hash.AddValue(Rank);
        hash.AddValue(ProjectedMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
