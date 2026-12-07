using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record RecommendationPreferencesDetail
{
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("scope")]
    public Scope? Scope { get; init; }

    /// <summary>
    /// The target resource type of the recommendation preference to create. The Ec2Instance option encompasses standalone instances and instances that are part of Auto Scaling groups. The AutoScalingGroup option encompasses only instances that are part of an Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceType")]
    public ResourceTypeVariantSwisbd? ResourceType { get; init; }

    /// <summary>
    /// The status of the enhanced infrastructure metrics recommendation preference. When the recommendations page is refreshed, a status of Active confirms that the preference is applied to the recommendations, and a status of Inactive confirms that the preference isn't yet applied to recommendations. For more information, see Enhanced infrastructure metrics in the Compute Optimizer User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enhancedInfrastructureMetrics")]
    public EnhancedInfrastructureMetricsRecommendationPreferencesDetail? EnhancedInfrastructureMetrics { get; init; }

    /// <summary>
    /// The status of the inferred workload types recommendation preference. When the recommendations page is refreshed, a status of Active confirms that the preference is applied to the recommendations, and a status of Inactive confirms that the preference isn't yet applied to recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferredWorkloadTypes")]
    public InferredWorkloadTypesRecommendationPreferencesDetail? InferredWorkloadTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalMetricsPreference")]
    public ExternalMetricsPreference? ExternalMetricsPreference { get; init; }

    /// <summary>
    /// The preference to control the number of days the utilization metrics of the Amazon Web Services resource are analyzed. If the preference isn’t set, this object is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriod")]
    public LookBackPeriodRecommendationPreferencesDetail? LookBackPeriod { get; init; }

    /// <summary>
    /// The preference to control the resource’s CPU utilization threshold, CPU utilization headroom, and memory utilization headroom. If the preference isn’t set, this object is null. This preference is only available for the Amazon EC2 instance resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationPreferences")]
    public IReadOnlyList<UtilizationPreference>? UtilizationPreferences { get; init; }

    /// <summary>
    /// The preference to control which resource type values are considered when generating rightsizing recommendations. This object resolves any wildcard expressions and returns the effective list of candidate resource type values. If the preference isn’t set, this object is null.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredResources")]
    public IReadOnlyList<EffectivePreferredResource>? PreferredResources { get; init; }

    /// <summary>
    /// Describes the savings estimation mode used for calculating savings opportunity. Only the account manager or delegated administrator of your organization can activate this preference.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsEstimationMode")]
    public SavingsEstimationModeAwsComputeOptimizerAwsComputeOptimizerApi? SavingsEstimationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RecommendationPreferencesDetail? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Scope.ValueEquals(other.Scope)
            && ResourceType.ValueEquals(other.ResourceType)
            && EnhancedInfrastructureMetrics.ValueEquals(other.EnhancedInfrastructureMetrics)
            && InferredWorkloadTypes.ValueEquals(other.InferredWorkloadTypes)
            && ExternalMetricsPreference.ValueEquals(other.ExternalMetricsPreference)
            && LookBackPeriod.ValueEquals(other.LookBackPeriod)
            && UtilizationPreferences.ValueEquals(other.UtilizationPreferences)
            && PreferredResources.ValueEquals(other.PreferredResources)
            && SavingsEstimationMode.ValueEquals(other.SavingsEstimationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Scope);
        hash.AddValue(ResourceType);
        hash.AddValue(EnhancedInfrastructureMetrics);
        hash.AddValue(InferredWorkloadTypes);
        hash.AddValue(ExternalMetricsPreference);
        hash.AddValue(LookBackPeriod);
        hash.AddValue(UtilizationPreferences);
        hash.AddValue(PreferredResources);
        hash.AddValue(SavingsEstimationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
