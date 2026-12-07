using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record DeleteRecommendationPreferencesRequest
{
    /// <summary>
    /// The target resource type of the recommendation preference to delete. The Ec2Instance option encompasses standalone instances and instances that are part of Auto Scaling groups. The AutoScalingGroup option encompasses only instances that are part of an Auto Scaling group.
    /// </summary>
    [JsonPropertyName("resourceType")]
    public required ResourceTypeAwsComputeOptimizerAwsComputeOptimizerApi ResourceType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public Scope? Scope { get; init; }

    /// <summary>
    /// The name of the recommendation preference to delete.
    /// </summary>
    [JsonPropertyName("recommendationPreferenceNames")]
    public required IReadOnlyList<RecommendationPreferenceName> RecommendationPreferenceNames
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(DeleteRecommendationPreferencesRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ResourceType.ValueEquals(other.ResourceType)
            && Scope.ValueEquals(other.Scope)
            && RecommendationPreferenceNames.ValueEquals(other.RecommendationPreferenceNames)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ResourceType);
        hash.AddValue(Scope);
        hash.AddValue(RecommendationPreferenceNames);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
