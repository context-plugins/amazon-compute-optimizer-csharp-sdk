using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record EcsServiceRecommendation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the current Amazon ECS service. The following is the format of the ARN: arn:aws:ecs:region:aws_account_id:service/cluster-name/service-name
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceArn")]
    public string? ServiceArn { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentServiceConfiguration")]
    public ServiceConfiguration? CurrentServiceConfiguration { get; init; }

    /// <summary>
    /// An array of objects that describe the utilization metrics of the Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationMetrics")]
    public IReadOnlyList<EcsServiceUtilizationMetric>? UtilizationMetrics { get; init; }

    /// <summary>
    /// The number of days the Amazon ECS service utilization metrics were analyzed.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookbackPeriodInDays")]
    public double? LookbackPeriodInDays { get; init; }

    /// <summary>
    /// The launch type the Amazon ECS service is using. Compute Optimizer only supports the Fargate launch type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("launchType")]
    public LaunchType? LaunchType { get; init; }

    /// <summary>
    /// The timestamp of when the Amazon ECS service recommendation was last generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTimestamp")]
    public DateTimeOffset? LastRefreshTimestamp { get; init; }

    /// <summary>
    /// The finding classification of an Amazon ECS service. Findings for Amazon ECS services include: Underprovisioned — When Compute Optimizer detects that there’s not enough memory or CPU, an Amazon ECS service is considered under-provisioned. An under-provisioned service might result in poor application performance. Overprovisioned — When Compute Optimizer detects that there’s excessive memory or CPU, an Amazon ECS service is considered over-provisioned. An over-provisioned service might result in additional infrastructure costs. Optimized — When both the CPU and memory of your Amazon ECS service
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finding")]
    public FindingEcsServiceRecommendation? Finding { get; init; }

    /// <summary>
    /// The reason for the finding classification of an Amazon ECS service. Finding reason codes for Amazon ECS services include: CPUUnderprovisioned — The service CPU configuration can be sized up to enhance the performance of your workload. This is identified by analyzing the CPUUtilization metric of the current service during the look-back period. CPUOverprovisioned — The service CPU configuration can be sized down while still meeting the performance requirements of your workload. This is identified by analyzing the CPUUtilization metric of the current service during the look-back period. MemoryUnd
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingReasonCodes")]
    public IReadOnlyList<FindingReasonCode>? FindingReasonCodes { get; init; }

    /// <summary>
    /// An array of objects that describe the recommendation options for the Amazon ECS service.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("serviceRecommendationOptions")]
    public IReadOnlyList<EcsServiceRecommendationOption>? ServiceRecommendationOptions { get; init; }

    /// <summary>
    /// The risk of the current Amazon ECS service not meeting the performance needs of its workloads. The higher the risk, the more likely the current service can't meet the performance requirements of its workload.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentPerformanceRisk")]
    public CurrentPerformanceRiskEcsServiceRecommendation? CurrentPerformanceRisk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveRecommendationPreferences")]
    public EcsEffectiveRecommendationPreferences? EffectiveRecommendationPreferences { get; init; }

    /// <summary>
    /// A list of tags assigned to your Amazon ECS service recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsServiceRecommendation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return ServiceArn.ValueEquals(other.ServiceArn)
            && AccountId.ValueEquals(other.AccountId)
            && CurrentServiceConfiguration.ValueEquals(other.CurrentServiceConfiguration)
            && UtilizationMetrics.ValueEquals(other.UtilizationMetrics)
            && LookbackPeriodInDays.ValueEquals(other.LookbackPeriodInDays)
            && LaunchType.ValueEquals(other.LaunchType)
            && LastRefreshTimestamp.ValueEquals(other.LastRefreshTimestamp)
            && Finding.ValueEquals(other.Finding)
            && FindingReasonCodes.ValueEquals(other.FindingReasonCodes)
            && ServiceRecommendationOptions.ValueEquals(other.ServiceRecommendationOptions)
            && CurrentPerformanceRisk.ValueEquals(other.CurrentPerformanceRisk)
            && EffectiveRecommendationPreferences.ValueEquals(other.EffectiveRecommendationPreferences)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(ServiceArn);
        hash.AddValue(AccountId);
        hash.AddValue(CurrentServiceConfiguration);
        hash.AddValue(UtilizationMetrics);
        hash.AddValue(LookbackPeriodInDays);
        hash.AddValue(LaunchType);
        hash.AddValue(LastRefreshTimestamp);
        hash.AddValue(Finding);
        hash.AddValue(FindingReasonCodes);
        hash.AddValue(ServiceRecommendationOptions);
        hash.AddValue(CurrentPerformanceRisk);
        hash.AddValue(EffectiveRecommendationPreferences);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
