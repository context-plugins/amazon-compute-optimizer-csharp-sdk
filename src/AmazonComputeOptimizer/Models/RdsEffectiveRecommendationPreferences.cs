using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record RdsEffectiveRecommendationPreferences
{
    /// <summary>
    /// Describes the CPU vendor and architecture for DB instance recommendations.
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
    /// The number of days the utilization metrics of the DB instance are analyzed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriod")]
    public LookBackPeriodAwsComputeOptimizerOperationsApi? LookBackPeriod { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsEstimationMode")]
    public RdsSavingsEstimationMode? SavingsEstimationMode { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(RdsEffectiveRecommendationPreferences? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return CpuVendorArchitectures.ValueEquals(other.CpuVendorArchitectures)
            && EnhancedInfrastructureMetrics.ValueEquals(other.EnhancedInfrastructureMetrics)
            && LookBackPeriod.ValueEquals(other.LookBackPeriod)
            && SavingsEstimationMode.ValueEquals(other.SavingsEstimationMode)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(CpuVendorArchitectures);
        hash.AddValue(EnhancedInfrastructureMetrics);
        hash.AddValue(LookBackPeriod);
        hash.AddValue(SavingsEstimationMode);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
