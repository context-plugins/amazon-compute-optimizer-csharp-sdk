using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record VolumeRecommendation
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the current volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeArn")]
    public string? VolumeArn { get; init; }

    /// <summary>
    /// The Amazon Web Services account ID of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentConfiguration")]
    public VolumeConfiguration? CurrentConfiguration { get; init; }

    /// <summary>
    /// The finding classification of the volume. Findings for volumes include: NotOptimized —A volume is considered not optimized when Compute Optimizer identifies a recommendation that can provide better performance for your workload. Optimized —An volume is considered optimized when Compute Optimizer determines that the volume is correctly provisioned to run your workload based on the chosen volume type. For optimized resources, Compute Optimizer might recommend a new generation volume type.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("finding")]
    public FindingVolumeRecommendation? Finding { get; init; }

    /// <summary>
    /// An array of objects that describe the utilization metrics of the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("utilizationMetrics")]
    public IReadOnlyList<EbsUtilizationMetric>? UtilizationMetrics { get; init; }

    /// <summary>
    /// The number of days for which utilization metrics were analyzed for the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriodInDays")]
    public double? LookBackPeriodInDays { get; init; }

    /// <summary>
    /// An array of objects that describe the recommendation options for the volume.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("volumeRecommendationOptions")]
    public IReadOnlyList<VolumeRecommendationOption>? VolumeRecommendationOptions { get; init; }

    /// <summary>
    /// The timestamp of when the volume recommendation was last generated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastRefreshTimestamp")]
    public DateTimeOffset? LastRefreshTimestamp { get; init; }

    /// <summary>
    /// The risk of the current EBS volume not meeting the performance needs of its workloads. The higher the risk, the more likely the current EBS volume doesn't have sufficient capacity.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("currentPerformanceRisk")]
    public CurrentPerformanceRiskVolumeRecommendation? CurrentPerformanceRisk { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveRecommendationPreferences")]
    public EbsEffectiveRecommendationPreferences? EffectiveRecommendationPreferences { get; init; }

    /// <summary>
    /// A list of tags assigned to your Amazon EBS volume recommendations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<Tag>? Tags { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(VolumeRecommendation? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return VolumeArn.ValueEquals(other.VolumeArn)
            && AccountId.ValueEquals(other.AccountId)
            && CurrentConfiguration.ValueEquals(other.CurrentConfiguration)
            && Finding.ValueEquals(other.Finding)
            && UtilizationMetrics.ValueEquals(other.UtilizationMetrics)
            && LookBackPeriodInDays.ValueEquals(other.LookBackPeriodInDays)
            && VolumeRecommendationOptions.ValueEquals(other.VolumeRecommendationOptions)
            && LastRefreshTimestamp.ValueEquals(other.LastRefreshTimestamp)
            && CurrentPerformanceRisk.ValueEquals(other.CurrentPerformanceRisk)
            && EffectiveRecommendationPreferences.ValueEquals(other.EffectiveRecommendationPreferences)
            && Tags.ValueEquals(other.Tags)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(VolumeArn);
        hash.AddValue(AccountId);
        hash.AddValue(CurrentConfiguration);
        hash.AddValue(Finding);
        hash.AddValue(UtilizationMetrics);
        hash.AddValue(LookBackPeriodInDays);
        hash.AddValue(VolumeRecommendationOptions);
        hash.AddValue(LastRefreshTimestamp);
        hash.AddValue(CurrentPerformanceRisk);
        hash.AddValue(EffectiveRecommendationPreferences);
        hash.AddValue(Tags);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
