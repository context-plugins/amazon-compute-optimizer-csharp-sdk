using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record AutoScalingGroupRecommendation
{
    /// <summary>
    /// The Amazon Web Services account ID of the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The Amazon Resource Name (ARN) of the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroupArn")]
    public string? AutoScalingGroupArn { get; init; }

    /// <summary>
    /// The name of the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("autoScalingGroupName")]
    public string? AutoScalingGroupName { get; init; }

    /// <summary>
    /// The finding classification of the Auto Scaling group. Findings for Auto Scaling groups include: NotOptimized —An Auto Scaling group is considered not optimized when Compute Optimizer identifies a recommendation that can provide better performance for your workload. Optimized —An Auto Scaling group is considered optimized when Compute Optimizer determines that the group is correctly provisioned to run your workload based on the chosen instance type. For optimized resources, Compute Optimizer might recommend a new generation instance type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finding")]
    public Finding? Finding { get; init; }

    /// <summary>
    /// An array of objects that describe the utilization metrics of the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationMetrics")]
    public IReadOnlyList<UtilizationMetric>? UtilizationMetrics { get; init; }

    /// <summary>
    /// The number of days for which utilization metrics were analyzed for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriodInDays")]
    public double? LookBackPeriodInDays { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentConfiguration")]
    public AutoScalingGroupConfiguration? CurrentConfiguration { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentInstanceGpuInfo")]
    public GpuInfo? CurrentInstanceGpuInfo { get; init; }

    /// <summary>
    /// An array of objects that describe the recommendation options for the Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendationOptions")]
    public IReadOnlyList<AutoScalingGroupRecommendationOption>? RecommendationOptions { get; init; }

    /// <summary>
    /// The timestamp of when the Auto Scaling group recommendation was last generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTimestamp")]
    public DateTimeOffset? LastRefreshTimestamp { get; init; }

    /// <summary>
    /// The risk of the current Auto Scaling group not meeting the performance needs of its workloads. The higher the risk, the more likely the current Auto Scaling group configuration has insufficient capacity and cannot meet workload requirements.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentPerformanceRisk")]
    public CurrentPerformanceRisk? CurrentPerformanceRisk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveRecommendationPreferences")]
    public EffectiveRecommendationPreferences? EffectiveRecommendationPreferences { get; init; }

    /// <summary>
    /// The applications that might be running on the instances in the Auto Scaling group as inferred by Compute Optimizer. Compute Optimizer can infer if one of the following applications might be running on the instances: AmazonEmr - Infers that Amazon EMR might be running on the instances. ApacheCassandra - Infers that Apache Cassandra might be running on the instances. ApacheHadoop - Infers that Apache Hadoop might be running on the instances. Memcached - Infers that Memcached might be running on the instances. NGINX - Infers that NGINX might be running on the instances. PostgreSql - Infers that P
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferredWorkloadTypes")]
    public IReadOnlyList<InferredWorkloadTypesAmazonEmr>? InferredWorkloadTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoScalingGroupRecommendation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return AccountId.ValueEquals(other.AccountId)
            && AutoScalingGroupArn.ValueEquals(other.AutoScalingGroupArn)
            && AutoScalingGroupName.ValueEquals(other.AutoScalingGroupName)
            && Finding.ValueEquals(other.Finding)
            && UtilizationMetrics.ValueEquals(other.UtilizationMetrics)
            && LookBackPeriodInDays.ValueEquals(other.LookBackPeriodInDays)
            && CurrentConfiguration.ValueEquals(other.CurrentConfiguration)
            && CurrentInstanceGpuInfo.ValueEquals(other.CurrentInstanceGpuInfo)
            && RecommendationOptions.ValueEquals(other.RecommendationOptions)
            && LastRefreshTimestamp.ValueEquals(other.LastRefreshTimestamp)
            && CurrentPerformanceRisk.ValueEquals(other.CurrentPerformanceRisk)
            && EffectiveRecommendationPreferences.ValueEquals(other.EffectiveRecommendationPreferences)
            && InferredWorkloadTypes.ValueEquals(other.InferredWorkloadTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(AccountId);
        hash.AddValue(AutoScalingGroupArn);
        hash.AddValue(AutoScalingGroupName);
        hash.AddValue(Finding);
        hash.AddValue(UtilizationMetrics);
        hash.AddValue(LookBackPeriodInDays);
        hash.AddValue(CurrentConfiguration);
        hash.AddValue(CurrentInstanceGpuInfo);
        hash.AddValue(RecommendationOptions);
        hash.AddValue(LastRefreshTimestamp);
        hash.AddValue(CurrentPerformanceRisk);
        hash.AddValue(EffectiveRecommendationPreferences);
        hash.AddValue(InferredWorkloadTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
