using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record RecommendedAction
{
    /// <summary>
    /// The unique identifier of the recommended action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedActionId")]
    public string? RecommendedActionId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the resource that the recommendation applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceArn")]
    public string? ResourceArn { get; init; }

    /// <summary>
    /// The ID of the resource that the recommendation applies to.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceId")]
    public string? ResourceId { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID that owns the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The Amazon Web Services Region where the resource is located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public string? Region { get; init; }

    /// <summary>
    /// The type of resource being evaluated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public ResourceTypeWithoutEc2Instance? ResourceType { get; init; }

    /// <summary>
    /// The number of days of historical data used to generate the recommendation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriodInDays")]
    public int? LookBackPeriodInDays { get; init; }

    /// <summary>
    /// The type of action being recommended.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedActionType")]
    public RecommendedActionTypeRecommendedAction? RecommendedActionType { get; init; }

    /// <summary>
    /// A summary of the resource's current configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentResourceSummary")]
    public string? CurrentResourceSummary { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentResourceDetails")]
    public ResourceDetails? CurrentResourceDetails { get; init; }

    /// <summary>
    /// A summary of the resource's recommended configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedResourceSummary")]
    public string? RecommendedResourceSummary { get; init; }

    /// <summary>
    /// Exactly one member is set.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedResourceDetails")]
    public ResourceDetails? RecommendedResourceDetails { get; init; }

    /// <summary>
    /// Indicates whether implementing the recommended action requires a resource restart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("restartNeeded")]
    public bool? RestartNeeded { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedMonthlySavings")]
    public AcoAutomationEstimatedMonthlySavings? EstimatedMonthlySavings { get; init; }

    /// <summary>
    /// The tags associated with the resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceTags")]
    public IReadOnlyList<AcoAutomationTag>? ResourceTags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecommendedAction? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RecommendedActionId.ValueEquals(other.RecommendedActionId)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && ResourceId.ValueEquals(other.ResourceId)
            && AccountId.ValueEquals(other.AccountId)
            && Region.ValueEquals(other.Region)
            && ResourceType.ValueEquals(other.ResourceType)
            && LookBackPeriodInDays.ValueEquals(other.LookBackPeriodInDays)
            && RecommendedActionType.ValueEquals(other.RecommendedActionType)
            && CurrentResourceSummary.ValueEquals(other.CurrentResourceSummary)
            && CurrentResourceDetails.ValueEquals(other.CurrentResourceDetails)
            && RecommendedResourceSummary.ValueEquals(other.RecommendedResourceSummary)
            && RecommendedResourceDetails.ValueEquals(other.RecommendedResourceDetails)
            && RestartNeeded.ValueEquals(other.RestartNeeded)
            && EstimatedMonthlySavings.ValueEquals(other.EstimatedMonthlySavings)
            && ResourceTags.ValueEquals(other.ResourceTags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RecommendedActionId);
        hash.AddValue(ResourceArn);
        hash.AddValue(ResourceId);
        hash.AddValue(AccountId);
        hash.AddValue(Region);
        hash.AddValue(ResourceType);
        hash.AddValue(LookBackPeriodInDays);
        hash.AddValue(RecommendedActionType);
        hash.AddValue(CurrentResourceSummary);
        hash.AddValue(CurrentResourceDetails);
        hash.AddValue(RecommendedResourceSummary);
        hash.AddValue(RecommendedResourceDetails);
        hash.AddValue(RestartNeeded);
        hash.AddValue(EstimatedMonthlySavings);
        hash.AddValue(ResourceTags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
