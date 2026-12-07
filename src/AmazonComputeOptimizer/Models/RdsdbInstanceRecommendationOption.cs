using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record RdsdbInstanceRecommendationOption
{
    /// <summary>
    /// Describes the DB instance class recommendation option for your Amazon Aurora or RDS database.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dbInstanceClass")]
    public string? DbInstanceClass { get; init; }

    /// <summary>
    /// An array of objects that describe the projected utilization metrics of the DB instance recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectedUtilizationMetrics")]
    public IReadOnlyList<RdsdbUtilizationMetric>? ProjectedUtilizationMetrics { get; init; }

    /// <summary>
    /// The performance risk of the DB instance recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performanceRisk")]
    public double? PerformanceRisk { get; init; }

    /// <summary>
    /// The rank identifier of the DB instance recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rank")]
    public int? Rank { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunity")]
    public SavingsOpportunity? SavingsOpportunity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunityAfterDiscounts")]
    public RdsInstanceSavingsOpportunityAfterDiscounts? SavingsOpportunityAfterDiscounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RdsdbInstanceRecommendationOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DbInstanceClass.ValueEquals(other.DbInstanceClass)
            && ProjectedUtilizationMetrics.ValueEquals(other.ProjectedUtilizationMetrics)
            && PerformanceRisk.ValueEquals(other.PerformanceRisk)
            && Rank.ValueEquals(other.Rank)
            && SavingsOpportunity.ValueEquals(other.SavingsOpportunity)
            && SavingsOpportunityAfterDiscounts.ValueEquals(other.SavingsOpportunityAfterDiscounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DbInstanceClass);
        hash.AddValue(ProjectedUtilizationMetrics);
        hash.AddValue(PerformanceRisk);
        hash.AddValue(Rank);
        hash.AddValue(SavingsOpportunity);
        hash.AddValue(SavingsOpportunityAfterDiscounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
