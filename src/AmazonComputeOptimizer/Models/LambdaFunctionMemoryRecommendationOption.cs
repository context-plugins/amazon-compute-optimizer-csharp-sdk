using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record LambdaFunctionMemoryRecommendationOption
{
    /// <summary>
    /// The rank of the function recommendation option. The top recommendation option is ranked as 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rank")]
    public int? Rank { get; init; }

    /// <summary>
    /// The memory size, in MB, of the function recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memorySize")]
    public int? MemorySize { get; init; }

    /// <summary>
    /// An array of objects that describe the projected utilization metrics of the function recommendation option.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectedUtilizationMetrics")]
    public IReadOnlyList<LambdaFunctionMemoryProjectedMetric>? ProjectedUtilizationMetrics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunity")]
    public SavingsOpportunity? SavingsOpportunity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunityAfterDiscounts")]
    public LambdaSavingsOpportunityAfterDiscounts? SavingsOpportunityAfterDiscounts { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LambdaFunctionMemoryRecommendationOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Rank.ValueEquals(other.Rank)
            && MemorySize.ValueEquals(other.MemorySize)
            && ProjectedUtilizationMetrics.ValueEquals(other.ProjectedUtilizationMetrics)
            && SavingsOpportunity.ValueEquals(other.SavingsOpportunity)
            && SavingsOpportunityAfterDiscounts.ValueEquals(other.SavingsOpportunityAfterDiscounts)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Rank);
        hash.AddValue(MemorySize);
        hash.AddValue(ProjectedUtilizationMetrics);
        hash.AddValue(SavingsOpportunity);
        hash.AddValue(SavingsOpportunityAfterDiscounts);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
