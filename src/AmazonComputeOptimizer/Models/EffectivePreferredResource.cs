using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record EffectivePreferredResource
{
    /// <summary>
    /// The name of the preferred resource list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public NameEffectivePreferredResource? Name { get; init; }

    /// <summary>
    /// The list of preferred resource values that you want considered as rightsizing recommendation candidates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("includeList")]
    public IReadOnlyList<string>? IncludeList { get; init; }

    /// <summary>
    /// The expanded version of your preferred resource's include list.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("effectiveIncludeList")]
    public IReadOnlyList<string>? EffectiveIncludeList { get; init; }

    /// <summary>
    /// The list of preferred resources values that you want excluded from rightsizing recommendation candidates.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("excludeList")]
    public IReadOnlyList<string>? ExcludeList { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(EffectivePreferredResource? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return Name.ValueEquals(other.Name)
            && IncludeList.ValueEquals(other.IncludeList)
            && EffectiveIncludeList.ValueEquals(other.EffectiveIncludeList)
            && ExcludeList.ValueEquals(other.ExcludeList)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(Name);
        hash.AddValue(IncludeList);
        hash.AddValue(EffectiveIncludeList);
        hash.AddValue(ExcludeList);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
