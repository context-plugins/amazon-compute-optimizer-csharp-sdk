using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record TimePeriod
{
    /// <summary>
    /// The start time of the period, inclusive. Events at or after this time are included.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("startTimeInclusive")]
    public string? StartTimeInclusive { get; init; }

    /// <summary>
    /// The end time of the period, exclusive. Events before this time are included.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("endTimeExclusive")]
    public string? EndTimeExclusive { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
