using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record GetEffectiveRecommendationPreferencesResponse
{
    /// <summary>
    /// The status of the enhanced infrastructure metrics recommendation preference. Considers all applicable preferences that you might have set at the resource, account, and organization level. A status of Active confirms that the preference is applied in the latest recommendation refresh, and a status of Inactive confirms that it's not yet applied to recommendations. To validate whether the preference is applied to your last generated set of recommendations, review the effectiveRecommendationPreferences value in the response of the GetAutoScalingGroupRecommendations and GetEC2InstanceRecommendation
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enhancedInfrastructureMetrics")]
    public EnhancedInfrastructureMetricsGetEffectiveRecommendationPreferencesResponse? EnhancedInfrastructureMetrics { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalMetricsPreference")]
    public ExternalMetricsPreference? ExternalMetricsPreference { get; init; }

    /// <summary>
    /// The number of days the utilization metrics of the Amazon Web Services resource are analyzed. To validate that the preference is applied to your last generated set of recommendations, review the effectiveRecommendationPreferences value in the response of the GetAutoScalingGroupRecommendations, GetEC2InstanceRecommendations, GetEBSVolumeRecommendations, GetECSServiceRecommendations, or GetRDSDatabaseRecommendations actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriod")]
    public LookBackPeriodGetEffectiveRecommendationPreferencesResponse? LookBackPeriod { get; init; }

    /// <summary>
    /// The resource’s CPU and memory utilization preferences, such as threshold and headroom, that were used to generate rightsizing recommendations. It considers all applicable preferences that you set at the resource, account, and organization level. To validate that the preference is applied to your last generated set of recommendations, review the effectiveRecommendationPreferences value in the response of the GetAutoScalingGroupRecommendations or GetEC2InstanceRecommendations actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationPreferences")]
    public IReadOnlyList<UtilizationPreference>? UtilizationPreferences { get; init; }

    /// <summary>
    /// The resource type values that are considered as candidates when generating rightsizing recommendations. This object resolves any wildcard expressions and returns the effective list of candidate resource type values. It also considers all applicable preferences that you set at the resource, account, and organization level. To validate that the preference is applied to your last generated set of recommendations, review the effectiveRecommendationPreferences value in the response of the GetAutoScalingGroupRecommendations or GetEC2InstanceRecommendations actions.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredResources")]
    public IReadOnlyList<EffectivePreferredResource>? PreferredResources { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(GetEffectiveRecommendationPreferencesResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return EnhancedInfrastructureMetrics.ValueEquals(other.EnhancedInfrastructureMetrics)
            && ExternalMetricsPreference.ValueEquals(other.ExternalMetricsPreference)
            && LookBackPeriod.ValueEquals(other.LookBackPeriod)
            && UtilizationPreferences.ValueEquals(other.UtilizationPreferences)
            && PreferredResources.ValueEquals(other.PreferredResources)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(EnhancedInfrastructureMetrics);
        hash.AddValue(ExternalMetricsPreference);
        hash.AddValue(LookBackPeriod);
        hash.AddValue(UtilizationPreferences);
        hash.AddValue(PreferredResources);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
