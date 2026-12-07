using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record Criteria
{
    /// <summary>
    /// Filter criteria for Amazon Web Services regions where resources must be located.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("region")]
    public IReadOnlyList<StringCriteriaCondition>? Region { get; init; }

    /// <summary>
    /// Filter criteria for specific resource ARNs to include or exclude.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceArn")]
    public IReadOnlyList<StringCriteriaCondition>? ResourceArn { get; init; }

    /// <summary>
    /// Filter criteria for EBS volume types, such as gp2, gp3, io1, io2, st1, or sc1.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsVolumeType")]
    public IReadOnlyList<StringCriteriaCondition>? EbsVolumeType { get; init; }

    /// <summary>
    /// Filter criteria for EBS volume sizes in gibibytes (GiB).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ebsVolumeSizeInGib")]
    public IReadOnlyList<IntegerCriteriaCondition>? EbsVolumeSizeInGib { get; init; }

    /// <summary>
    /// Filter criteria for estimated monthly cost savings from the recommended action.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedMonthlySavings")]
    public IReadOnlyList<DoubleCriteriaCondition>? EstimatedMonthlySavings { get; init; }

    /// <summary>
    /// Filter criteria for resource tags, allowing filtering by tag key and value combinations.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("resourceTag")]
    public IReadOnlyList<ResourceTagsCriteriaCondition>? ResourceTag { get; init; }

    /// <summary>
    /// Filter criteria for the lookback period in days used to analyze resource utilization.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lookBackPeriodInDays")]
    public IReadOnlyList<IntegerCriteriaCondition>? LookBackPeriodInDays { get; init; }

    /// <summary>
    /// Filter criteria indicating whether the recommended action requires a resource restart.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("restartNeeded")]
    public IReadOnlyList<StringCriteriaCondition>? RestartNeeded { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(Criteria? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Region.ValueEquals(other.Region)
            && ResourceArn.ValueEquals(other.ResourceArn)
            && EbsVolumeType.ValueEquals(other.EbsVolumeType)
            && EbsVolumeSizeInGib.ValueEquals(other.EbsVolumeSizeInGib)
            && EstimatedMonthlySavings.ValueEquals(other.EstimatedMonthlySavings)
            && ResourceTag.ValueEquals(other.ResourceTag)
            && LookBackPeriodInDays.ValueEquals(other.LookBackPeriodInDays)
            && RestartNeeded.ValueEquals(other.RestartNeeded)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Region);
        hash.AddValue(ResourceArn);
        hash.AddValue(EbsVolumeType);
        hash.AddValue(EbsVolumeSizeInGib);
        hash.AddValue(EstimatedMonthlySavings);
        hash.AddValue(ResourceTag);
        hash.AddValue(LookBackPeriodInDays);
        hash.AddValue(RestartNeeded);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
