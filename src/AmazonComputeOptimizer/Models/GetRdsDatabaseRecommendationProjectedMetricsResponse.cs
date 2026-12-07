using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record GetRdsDatabaseRecommendationProjectedMetricsResponse
{
    /// <summary>
    /// An array of objects that describes the projected metrics.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedOptionProjectedMetrics")]
    public IReadOnlyList<RdsDatabaseRecommendedOptionProjectedMetric>? RecommendedOptionProjectedMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetRdsDatabaseRecommendationProjectedMetricsResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommendedOptionProjectedMetrics.ValueEquals(other.RecommendedOptionProjectedMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommendedOptionProjectedMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
