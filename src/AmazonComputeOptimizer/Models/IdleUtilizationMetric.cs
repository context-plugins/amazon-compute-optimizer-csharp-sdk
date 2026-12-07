using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record IdleUtilizationMetric
{
    /// <summary>
    /// The name of the utilization metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public NameIdleUtilizationMetric? Name { get; init; }

    /// <summary>
    /// The statistic of the utilization metric. The Compute Optimizer API, Command Line Interface (CLI), and SDKs return utilization metrics using only the Maximum statistic, which is the highest value observed during the specified period. The Compute Optimizer console displays graphs for some utilization metrics using the Average statistic, which is the value of Sum / SampleCount during the specified period. For more information, see Viewing resource recommendations in the Compute Optimizer User Guide. You can also get averaged utilization metric data for your resources using Amazon CloudWatch. For
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statistic")]
    public Statistic? Statistic { get; init; }

    /// <summary>
    /// The value of the utilization metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("value")]
    public double? Value { get; init; }

    /// <summary>
    /// The dimensions of the utilization metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("dimensions")]
    public IReadOnlyList<IdleDimension>? Dimensions { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(IdleUtilizationMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Statistic.ValueEquals(other.Statistic)
            && Value.ValueEquals(other.Value)
            && Dimensions.ValueEquals(other.Dimensions)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Statistic);
        hash.AddValue(Value);
        hash.AddValue(Dimensions);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
