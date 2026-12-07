using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record InstanceRecommendation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the current instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceArn")]
    public string? InstanceArn { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The name of the current instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceName")]
    public string? InstanceName { get; init; }

    /// <summary>
    /// The instance type of the current instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentInstanceType")]
    public string? CurrentInstanceType { get; init; }

    /// <summary>
    /// The finding classification of the instance. Findings for instances include: Underprovisioned —An instance is considered under-provisioned when at least one specification of your instance, such as CPU, memory, or network, does not meet the performance requirements of your workload. Under-provisioned instances may lead to poor application performance. Overprovisioned —An instance is considered over-provisioned when at least one specification of your instance, such as CPU, memory, or network, can be sized down while still meeting the performance requirements of your workload, and no specification
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finding")]
    public FindingInstanceRecommendation? Finding { get; init; }

    /// <summary>
    /// The reason for the finding classification of the instance. Finding reason codes for instances include: CPUOverprovisioned — The instance’s CPU configuration can be sized down while still meeting the performance requirements of your workload. This is identified by analyzing the CPUUtilization metric of the current instance during the look-back period. CPUUnderprovisioned — The instance’s CPU configuration doesn't meet the performance requirements of your workload and there is an alternative instance type that provides better CPU performance. This is identified by analyzing the CPUUtilization me
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingReasonCodes")]
    public IReadOnlyList<FindingReasonCodeInstanceRecommendation>? FindingReasonCodes { get; init; }

    /// <summary>
    /// An array of objects that describe the utilization metrics of the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationMetrics")]
    public IReadOnlyList<UtilizationMetric>? UtilizationMetrics { get; init; }

    /// <summary>
    /// The number of days for which utilization metrics were analyzed for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriodInDays")]
    public double? LookBackPeriodInDays { get; init; }

    /// <summary>
    /// An array of objects that describe the recommendation options for the instance.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendationOptions")]
    public IReadOnlyList<InstanceRecommendationOption>? RecommendationOptions { get; init; }

    /// <summary>
    /// An array of objects that describe the source resource of the recommendation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendationSources")]
    public IReadOnlyList<RecommendationSource>? RecommendationSources { get; init; }

    /// <summary>
    /// The timestamp of when the instance recommendation was last generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTimestamp")]
    public DateTimeOffset? LastRefreshTimestamp { get; init; }

    /// <summary>
    /// The risk of the current instance not meeting the performance needs of its workloads. The higher the risk, the more likely the current instance cannot meet the performance requirements of its workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentPerformanceRisk")]
    public CurrentPerformanceRiskInstanceRecommendation? CurrentPerformanceRisk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveRecommendationPreferences")]
    public EffectiveRecommendationPreferences? EffectiveRecommendationPreferences { get; init; }

    /// <summary>
    /// The applications that might be running on the instance as inferred by Compute Optimizer. Compute Optimizer can infer if one of the following applications might be running on the instance: AmazonEmr - Infers that Amazon EMR might be running on the instance. ApacheCassandra - Infers that Apache Cassandra might be running on the instance. ApacheHadoop - Infers that Apache Hadoop might be running on the instance. Memcached - Infers that Memcached might be running on the instance. NGINX - Infers that NGINX might be running on the instance. PostgreSql - Infers that PostgreSQL might be running on the
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("inferredWorkloadTypes")]
    public IReadOnlyList<InferredWorkloadTypesAmazonEmr>? InferredWorkloadTypes { get; init; }

    /// <summary>
    /// The state of the instance when the recommendation was generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceState")]
    public InstanceState? InstanceState { get; init; }

    /// <summary>
    /// A list of tags assigned to your Amazon EC2 instance recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("externalMetricStatus")]
    public ExternalMetricStatus? ExternalMetricStatus { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentInstanceGpuInfo")]
    public GpuInfo? CurrentInstanceGpuInfo { get; init; }

    /// <summary>
    /// Describes if an Amazon EC2 instance is idle.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("idle")]
    public Idle? Idle { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceRecommendation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceArn.ValueEquals(other.InstanceArn)
            && AccountId.ValueEquals(other.AccountId)
            && InstanceName.ValueEquals(other.InstanceName)
            && CurrentInstanceType.ValueEquals(other.CurrentInstanceType)
            && Finding.ValueEquals(other.Finding)
            && FindingReasonCodes.ValueEquals(other.FindingReasonCodes)
            && UtilizationMetrics.ValueEquals(other.UtilizationMetrics)
            && LookBackPeriodInDays.ValueEquals(other.LookBackPeriodInDays)
            && RecommendationOptions.ValueEquals(other.RecommendationOptions)
            && RecommendationSources.ValueEquals(other.RecommendationSources)
            && LastRefreshTimestamp.ValueEquals(other.LastRefreshTimestamp)
            && CurrentPerformanceRisk.ValueEquals(other.CurrentPerformanceRisk)
            && EffectiveRecommendationPreferences.ValueEquals(other.EffectiveRecommendationPreferences)
            && InferredWorkloadTypes.ValueEquals(other.InferredWorkloadTypes)
            && InstanceState.ValueEquals(other.InstanceState)
            && Tags.ValueEquals(other.Tags)
            && ExternalMetricStatus.ValueEquals(other.ExternalMetricStatus)
            && CurrentInstanceGpuInfo.ValueEquals(other.CurrentInstanceGpuInfo)
            && Idle.ValueEquals(other.Idle)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceArn);
        hash.AddValue(AccountId);
        hash.AddValue(InstanceName);
        hash.AddValue(CurrentInstanceType);
        hash.AddValue(Finding);
        hash.AddValue(FindingReasonCodes);
        hash.AddValue(UtilizationMetrics);
        hash.AddValue(LookBackPeriodInDays);
        hash.AddValue(RecommendationOptions);
        hash.AddValue(RecommendationSources);
        hash.AddValue(LastRefreshTimestamp);
        hash.AddValue(CurrentPerformanceRisk);
        hash.AddValue(EffectiveRecommendationPreferences);
        hash.AddValue(InferredWorkloadTypes);
        hash.AddValue(InstanceState);
        hash.AddValue(Tags);
        hash.AddValue(ExternalMetricStatus);
        hash.AddValue(CurrentInstanceGpuInfo);
        hash.AddValue(Idle);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
