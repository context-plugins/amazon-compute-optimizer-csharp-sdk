using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record CurrentPerformanceRiskRatings
{
    /// <summary>
    /// A count of the applicable resource types with a high performance risk rating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("high")]
    public int? High { get; init; }

    /// <summary>
    /// A count of the applicable resource types with a medium performance risk rating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("medium")]
    public int? Medium { get; init; }

    /// <summary>
    /// A count of the applicable resource types with a low performance risk rating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("low")]
    public int? Low { get; init; }

    /// <summary>
    /// A count of the applicable resource types with a very low performance risk rating.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("veryLow")]
    public int? VeryLow { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
