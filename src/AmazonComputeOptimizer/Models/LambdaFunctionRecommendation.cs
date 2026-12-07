using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record LambdaFunctionRecommendation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the current function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionArn")]
    public string? FunctionArn { get; init; }

    /// <summary>
    /// The version number of the current function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("functionVersion")]
    public string? FunctionVersion { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    /// <summary>
    /// The amount of memory, in MB, that's allocated to the current function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentMemorySize")]
    public int? CurrentMemorySize { get; init; }

    /// <summary>
    /// The number of times your function code was applied during the look-back period.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("numberOfInvocations")]
    public int? NumberOfInvocations { get; init; }

    /// <summary>
    /// An array of objects that describe the utilization metrics of the function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationMetrics")]
    public IReadOnlyList<LambdaFunctionUtilizationMetric>? UtilizationMetrics { get; init; }

    /// <summary>
    /// The number of days for which utilization metrics were analyzed for the function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookbackPeriodInDays")]
    public double? LookbackPeriodInDays { get; init; }

    /// <summary>
    /// The timestamp of when the function recommendation was last generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTimestamp")]
    public DateTimeOffset? LastRefreshTimestamp { get; init; }

    /// <summary>
    /// The finding classification of the function. Findings for functions include: Optimized — The function is correctly provisioned to run your workload based on its current configuration and its utilization history. This finding classification does not include finding reason codes. NotOptimized — The function is performing at a higher level (over-provisioned) or at a lower level (under-provisioned) than required for your workload because its current configuration is not optimal. Over-provisioned resources might lead to unnecessary infrastructure cost, and under-provisioned resources might lead to p
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finding")]
    public FindingLambdaFunctionRecommendation? Finding { get; init; }

    /// <summary>
    /// The reason for the finding classification of the function. Functions that have a finding classification of Optimized don't have a finding reason code. Finding reason codes for functions include: MemoryOverprovisioned — The function is over-provisioned when its memory configuration can be sized down while still meeting the performance requirements of your workload. An over-provisioned function might lead to unnecessary infrastructure cost. This finding reason code is part of the NotOptimized finding classification. MemoryUnderprovisioned — The function is under-provisioned when its memory confi
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("findingReasonCodes")]
    public IReadOnlyList<FindingReasonCodeLambdaFunctionRecommendation>? FindingReasonCodes { get; init; }

    /// <summary>
    /// An array of objects that describe the memory configuration recommendation options for the function.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("memorySizeRecommendationOptions")]
    public IReadOnlyList<LambdaFunctionMemoryRecommendationOption>? MemorySizeRecommendationOptions { get; init; }

    /// <summary>
    /// The risk of the current Lambda function not meeting the performance needs of its workloads. The higher the risk, the more likely the current Lambda function requires more memory.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentPerformanceRisk")]
    public CurrentPerformanceRiskLambdaFunctionRecommendation? CurrentPerformanceRisk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveRecommendationPreferences")]
    public LambdaEffectiveRecommendationPreferences? EffectiveRecommendationPreferences { get; init; }

    /// <summary>
    /// A list of tags assigned to your Lambda function recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(LambdaFunctionRecommendation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return FunctionArn.ValueEquals(other.FunctionArn)
            && FunctionVersion.ValueEquals(other.FunctionVersion)
            && AccountId.ValueEquals(other.AccountId)
            && CurrentMemorySize.ValueEquals(other.CurrentMemorySize)
            && NumberOfInvocations.ValueEquals(other.NumberOfInvocations)
            && UtilizationMetrics.ValueEquals(other.UtilizationMetrics)
            && LookbackPeriodInDays.ValueEquals(other.LookbackPeriodInDays)
            && LastRefreshTimestamp.ValueEquals(other.LastRefreshTimestamp)
            && Finding.ValueEquals(other.Finding)
            && FindingReasonCodes.ValueEquals(other.FindingReasonCodes)
            && MemorySizeRecommendationOptions.ValueEquals(other.MemorySizeRecommendationOptions)
            && CurrentPerformanceRisk.ValueEquals(other.CurrentPerformanceRisk)
            && EffectiveRecommendationPreferences.ValueEquals(other.EffectiveRecommendationPreferences)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(FunctionArn);
        hash.AddValue(FunctionVersion);
        hash.AddValue(AccountId);
        hash.AddValue(CurrentMemorySize);
        hash.AddValue(NumberOfInvocations);
        hash.AddValue(UtilizationMetrics);
        hash.AddValue(LookbackPeriodInDays);
        hash.AddValue(LastRefreshTimestamp);
        hash.AddValue(Finding);
        hash.AddValue(FindingReasonCodes);
        hash.AddValue(MemorySizeRecommendationOptions);
        hash.AddValue(CurrentPerformanceRisk);
        hash.AddValue(EffectiveRecommendationPreferences);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
