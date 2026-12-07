using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record RdsDatabaseRecommendedOptionProjectedMetric
{
    /// <summary>
    /// The recommended DB instance class for the Amazon Aurora or RDS database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedDBInstanceClass")]
    public string? RecommendedDbInstanceClass { get; init; }

    /// <summary>
    /// The rank identifier of the Amazon Aurora or RDS DB instance recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rank")]
    public int? Rank { get; init; }

    /// <summary>
    /// An array of objects that describe the projected metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectedMetrics")]
    public IReadOnlyList<RdsDatabaseProjectedMetric>? ProjectedMetrics { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RdsDatabaseRecommendedOptionProjectedMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommendedDbInstanceClass.ValueEquals(other.RecommendedDbInstanceClass)
            && Rank.ValueEquals(other.Rank)
            && ProjectedMetrics.ValueEquals(other.ProjectedMetrics)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommendedDbInstanceClass);
        hash.AddValue(Rank);
        hash.AddValue(ProjectedMetrics);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
