using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record RecommendedActionSummary
{
    /// <summary>
    /// The grouping key used to categorize the recommended actions in this summary.
    /// </summary>
    [JsonPropertyName("key")]
    public required string Key
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonPropertyName("total")]
    public required RecommendedActionTotal Total
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
