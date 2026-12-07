using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record EcsServiceProjectedMetric
{
    /// <summary>
    /// The name of the projected metric. The following metrics are available: Cpu — The percentage of allocated compute units that are currently in use on the service tasks. Memory — The percentage of memory that's currently in use on the service tasks.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public NameEcsServiceProjectedMetric? Name { get; init; }

    /// <summary>
    /// The timestamps of the projected metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("timestamps")]
    public IReadOnlyList<DateTimeOffset>? Timestamps { get; init; }

    /// <summary>
    /// The upper bound values for the projected metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("upperBoundValues")]
    public IReadOnlyList<double>? UpperBoundValues { get; init; }

    /// <summary>
    /// The lower bound values for the projected metric.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lowerBoundValues")]
    public IReadOnlyList<double>? LowerBoundValues { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EcsServiceProjectedMetric? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && Timestamps.ValueEquals(other.Timestamps)
            && UpperBoundValues.ValueEquals(other.UpperBoundValues)
            && LowerBoundValues.ValueEquals(other.LowerBoundValues)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(Timestamps);
        hash.AddValue(UpperBoundValues);
        hash.AddValue(LowerBoundValues);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
