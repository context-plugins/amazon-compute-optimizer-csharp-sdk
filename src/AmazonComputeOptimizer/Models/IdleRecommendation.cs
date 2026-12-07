using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record IdleRecommendation
{
    /// <summary>
    /// The ARN of the current idle resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The unique identifier for the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The type of resource that is idle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public ResourceTypeAwsComputeOptimizerOperationsApi? ResourceType { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the idle resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The finding classification of an idle resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finding")]
    public FindingAwsComputeOptimizerOperationsApi? Finding { get; init; }

    /// <summary>
    /// A summary of the findings for the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingDescription")]
    public string? FindingDescription { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunity")]
    public IdleSavingsOpportunity? SavingsOpportunity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunityAfterDiscounts")]
    public IdleSavingsOpportunityAfterDiscounts? SavingsOpportunityAfterDiscounts { get; init; }

    /// <summary>
    /// An array of objects that describe the utilization metrics of the idle resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationMetrics")]
    public IReadOnlyList<IdleUtilizationMetric>? UtilizationMetrics { get; init; }

    /// <summary>
    /// The number of days the idle resource utilization metrics were analyzed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriodInDays")]
    public double? LookBackPeriodInDays { get; init; }

    /// <summary>
    /// The timestamp of when the idle resource recommendation was last generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTimestamp")]
    public DateTimeOffset? LastRefreshTimestamp { get; init; }

    /// <summary>
    /// A list of tags assigned to your idle resource recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdleRecommendation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceArn.ValueEquals(other.ResourceArn)
            && ResourceId.ValueEquals(other.ResourceId)
            && ResourceType.ValueEquals(other.ResourceType)
            && AccountId.ValueEquals(other.AccountId)
            && Finding.ValueEquals(other.Finding)
            && FindingDescription.ValueEquals(other.FindingDescription)
            && SavingsOpportunity.ValueEquals(other.SavingsOpportunity)
            && SavingsOpportunityAfterDiscounts.ValueEquals(other.SavingsOpportunityAfterDiscounts)
            && UtilizationMetrics.ValueEquals(other.UtilizationMetrics)
            && LookBackPeriodInDays.ValueEquals(other.LookBackPeriodInDays)
            && LastRefreshTimestamp.ValueEquals(other.LastRefreshTimestamp)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceArn);
        hash.AddValue(ResourceId);
        hash.AddValue(ResourceType);
        hash.AddValue(AccountId);
        hash.AddValue(Finding);
        hash.AddValue(FindingDescription);
        hash.AddValue(SavingsOpportunity);
        hash.AddValue(SavingsOpportunityAfterDiscounts);
        hash.AddValue(UtilizationMetrics);
        hash.AddValue(LookBackPeriodInDays);
        hash.AddValue(LastRefreshTimestamp);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
