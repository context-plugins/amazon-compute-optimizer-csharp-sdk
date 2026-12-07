using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record InstanceRecommendationOption
{
    /// <summary>
    /// The instance type of the instance recommendation.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceType")]
    public string? InstanceType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceGpuInfo")]
    public GpuInfo? InstanceGpuInfo { get; init; }

    /// <summary>
    /// An array of objects that describe the projected utilization metrics of the instance recommendation option. The Cpu and Memory metrics are the only projected utilization metrics returned. Additionally, the Memory metric is returned only for resources that have the unified CloudWatch agent installed on them. For more information, see Enabling Memory Utilization with the CloudWatch Agent.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("projectedUtilizationMetrics")]
    public IReadOnlyList<UtilizationMetric>? ProjectedUtilizationMetrics { get; init; }

    /// <summary>
    /// Describes the configuration differences between the current instance and the recommended instance type. You should consider the configuration differences before migrating your workloads from the current instance to the recommended instance type. The Change the instance type guide for Linux and Change the instance type guide for Windows provide general guidance for getting started with an instance migration. Platform differences include: Hypervisor — The hypervisor of the recommended instance type is different than that of the current instance. For example, the recommended instance type uses a
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("platformDifferences")]
    public IReadOnlyList<PlatformDifference>? PlatformDifferences { get; init; }

    /// <summary>
    /// The performance risk of the instance recommendation option. Performance risk indicates the likelihood of the recommended instance type not meeting the resource needs of your workload. Compute Optimizer calculates an individual performance risk score for each specification of the recommended instance, including CPU, memory, EBS throughput, EBS IOPS, disk throughput, disk IOPS, network throughput, and network PPS. The performance risk of the recommended instance is calculated as the maximum performance risk score across the analyzed resource specifications. The value ranges from 0 - 4, with 0 me
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("performanceRisk")]
    public double? PerformanceRisk { get; init; }

    /// <summary>
    /// The rank of the instance recommendation option. The top recommendation option is ranked as 1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("rank")]
    public int? Rank { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunity")]
    public SavingsOpportunity? SavingsOpportunity { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("savingsOpportunityAfterDiscounts")]
    public InstanceSavingsOpportunityAfterDiscounts? SavingsOpportunityAfterDiscounts { get; init; }

    /// <summary>
    /// The level of effort required to migrate from the current instance type to the recommended instance type. For example, the migration effort is Low if Amazon EMR is the inferred workload type and an Amazon Web Services Graviton instance type is recommended. The migration effort is Medium if a workload type couldn't be inferred but an Amazon Web Services Graviton instance type is recommended. The migration effort is VeryLow if both the current and recommended instance types are of the same CPU architecture.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("migrationEffort")]
    public MigrationEffort? MigrationEffort { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(InstanceRecommendationOption? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return InstanceType.ValueEquals(other.InstanceType)
            && InstanceGpuInfo.ValueEquals(other.InstanceGpuInfo)
            && ProjectedUtilizationMetrics.ValueEquals(other.ProjectedUtilizationMetrics)
            && PlatformDifferences.ValueEquals(other.PlatformDifferences)
            && PerformanceRisk.ValueEquals(other.PerformanceRisk)
            && Rank.ValueEquals(other.Rank)
            && SavingsOpportunity.ValueEquals(other.SavingsOpportunity)
            && SavingsOpportunityAfterDiscounts.ValueEquals(other.SavingsOpportunityAfterDiscounts)
            && MigrationEffort.ValueEquals(other.MigrationEffort)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(InstanceType);
        hash.AddValue(InstanceGpuInfo);
        hash.AddValue(ProjectedUtilizationMetrics);
        hash.AddValue(PlatformDifferences);
        hash.AddValue(PerformanceRisk);
        hash.AddValue(Rank);
        hash.AddValue(SavingsOpportunity);
        hash.AddValue(SavingsOpportunityAfterDiscounts);
        hash.AddValue(MigrationEffort);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
