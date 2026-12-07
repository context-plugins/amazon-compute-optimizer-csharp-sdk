using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record EffectiveRecommendationPreferences
{
    /// <summary>
    /// Describes the CPU vendor and architecture for an instance or Auto Scaling group recommendations. For example, when you specify AWS_ARM64 with: A GetEC2InstanceRecommendations or GetAutoScalingGroupRecommendations request, Compute Optimizer returns recommendations that consist of Graviton instance types only. A GetEC2RecommendationProjectedMetrics request, Compute Optimizer returns projected utilization metrics for Graviton instance type recommendations only. A ExportEC2InstanceRecommendations or ExportAutoScalingGroupRecommendations request, Compute Optimizer exports recommendations that consi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("cpuVendorArchitectures")]
    public IReadOnlyList<CpuVendorArchitecture>? CpuVendorArchitectures { get; init; }

    /// <summary>
    /// Describes the activation status of the enhanced infrastructure metrics preference. A status of Active confirms that the preference is applied in the latest recommendation refresh, and a status of Inactive confirms that it's not yet applied to recommendations. For more information, see Enhanced infrastructure metrics in the Compute Optimizer User Guide.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("enhancedInfrastructureMetrics")]
    public EnhancedInfrastructureMetrics? EnhancedInfrastructureMetrics { get; init; }

    /// <summary>
    /// Describes the activation status of the inferred workload types preference. A status of Active confirms that the preference is applied in the latest recommendation refresh. A status of Inactive confirms that it's not yet applied to recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferredWorkloadTypes")]
    public InferredWorkloadTypes? InferredWorkloadTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalMetricsPreference")]
    public ExternalMetricsPreference? ExternalMetricsPreference { get; init; }

    /// <summary>
    /// The number of days the utilization metrics of the Amazon Web Services resource are analyzed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriod")]
    public LookBackPeriod? LookBackPeriod { get; init; }

    /// <summary>
    /// The resource’s CPU and memory utilization preferences, such as threshold and headroom, that are used to generate rightsizing recommendations. This preference is only available for the Amazon EC2 instance resource type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationPreferences")]
    public IReadOnlyList<UtilizationPreference>? UtilizationPreferences { get; init; }

    /// <summary>
    /// The resource type values that are considered as candidates when generating rightsizing recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("preferredResources")]
    public IReadOnlyList<EffectivePreferredResource>? PreferredResources { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsEstimationMode")]
    public InstanceSavingsEstimationMode? SavingsEstimationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EffectiveRecommendationPreferences? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CpuVendorArchitectures.ValueEquals(other.CpuVendorArchitectures)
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
        hash.AddValue(CpuVendorArchitectures);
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
