using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record ExternalMetricStatus
{
    /// <summary>
    /// The status code for Compute Optimizer's integration with an external metrics provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusCode")]
    public StatusCode? StatusCode { get; init; }

    /// <summary>
    /// The reason for Compute Optimizer's integration status with your external metric provider.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
