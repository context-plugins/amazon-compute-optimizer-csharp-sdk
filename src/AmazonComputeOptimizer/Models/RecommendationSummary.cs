using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record RecommendationSummary
{
    /// <summary>
    /// An array of objects that describe a recommendation summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("summaries")]
    public IReadOnlyList<Summary>? Summaries { get; init; }

    /// <summary>
    /// Describes the findings summary of the idle resources.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idleSummaries")]
    public IReadOnlyList<IdleSummary>? IdleSummaries { get; init; }

    /// <summary>
    /// The resource type that the recommendation summary applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendationResourceType")]
    public RecommendationResourceType? RecommendationResourceType { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the recommendation summary.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunity")]
    public SavingsOpportunity? SavingsOpportunity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idleSavingsOpportunity")]
    public SavingsOpportunity? IdleSavingsOpportunity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("aggregatedSavingsOpportunity")]
    public SavingsOpportunity? AggregatedSavingsOpportunity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentPerformanceRiskRatings")]
    public CurrentPerformanceRiskRatings? CurrentPerformanceRiskRatings { get; init; }

    /// <summary>
    /// An array of objects that describes the estimated monthly saving amounts for the instances running on the specified inferredWorkloadTypes. The array contains the top five savings opportunites for the instances that run inferred workload types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferredWorkloadSavings")]
    public IReadOnlyList<InferredWorkloadSaving>? InferredWorkloadSavings { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecommendationSummary? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Summaries.ValueEquals(other.Summaries)
            && IdleSummaries.ValueEquals(other.IdleSummaries)
            && RecommendationResourceType.ValueEquals(other.RecommendationResourceType)
            && AccountId.ValueEquals(other.AccountId)
            && SavingsOpportunity.ValueEquals(other.SavingsOpportunity)
            && IdleSavingsOpportunity.ValueEquals(other.IdleSavingsOpportunity)
            && AggregatedSavingsOpportunity.ValueEquals(other.AggregatedSavingsOpportunity)
            && CurrentPerformanceRiskRatings.ValueEquals(other.CurrentPerformanceRiskRatings)
            && InferredWorkloadSavings.ValueEquals(other.InferredWorkloadSavings)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Summaries);
        hash.AddValue(IdleSummaries);
        hash.AddValue(RecommendationResourceType);
        hash.AddValue(AccountId);
        hash.AddValue(SavingsOpportunity);
        hash.AddValue(IdleSavingsOpportunity);
        hash.AddValue(AggregatedSavingsOpportunity);
        hash.AddValue(CurrentPerformanceRiskRatings);
        hash.AddValue(InferredWorkloadSavings);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
