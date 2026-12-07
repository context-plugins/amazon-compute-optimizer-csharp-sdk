using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record AutoScalingGroupConfiguration
{
    /// <summary>
    /// The desired capacity, or number of instances, for the EC2 Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("desiredCapacity")]
    public int? DesiredCapacity { get; init; }

    /// <summary>
    /// The minimum size, or minimum number of instances, for the EC2 Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("minSize")]
    public int? MinSize { get; init; }

    /// <summary>
    /// The maximum size, or maximum number of instances, for the EC2 Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxSize")]
    public int? MaxSize { get; init; }

    /// <summary>
    /// The instance type for the EC2 Auto Scaling group.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("instanceType")]
    public string? InstanceType { get; init; }

    /// <summary>
    /// Describes the allocation strategy that the EC2 Auto Scaling group uses. This field is only available for EC2 Auto Scaling groups with mixed instance types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("allocationStrategy")]
    public AllocationStrategy? AllocationStrategy { get; init; }

    /// <summary>
    /// Describes the projected percentage reduction in instance hours after adopting the recommended configuration. This field is only available for EC2 Auto Scaling groups with scaling policies.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("estimatedInstanceHourReductionPercentage")]
    public double? EstimatedInstanceHourReductionPercentage { get; init; }

    /// <summary>
    /// Describes whether the EC2 Auto Scaling group has a single instance type or a mixed instance type configuration.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("type")]
    public TypeEnum? Type { get; init; }

    /// <summary>
    /// List the instance types within an EC2 Auto Scaling group that has mixed instance types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("mixedInstanceTypes")]
    public IReadOnlyList<string>? MixedInstanceTypes { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(AutoScalingGroupConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return DesiredCapacity.ValueEquals(other.DesiredCapacity)
            && MinSize.ValueEquals(other.MinSize)
            && MaxSize.ValueEquals(other.MaxSize)
            && InstanceType.ValueEquals(other.InstanceType)
            && AllocationStrategy.ValueEquals(other.AllocationStrategy)
            && EstimatedInstanceHourReductionPercentage.ValueEquals(other.EstimatedInstanceHourReductionPercentage)
            && Type.ValueEquals(other.Type)
            && MixedInstanceTypes.ValueEquals(other.MixedInstanceTypes)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(DesiredCapacity);
        hash.AddValue(MinSize);
        hash.AddValue(MaxSize);
        hash.AddValue(InstanceType);
        hash.AddValue(AllocationStrategy);
        hash.AddValue(EstimatedInstanceHourReductionPercentage);
        hash.AddValue(Type);
        hash.AddValue(MixedInstanceTypes);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
