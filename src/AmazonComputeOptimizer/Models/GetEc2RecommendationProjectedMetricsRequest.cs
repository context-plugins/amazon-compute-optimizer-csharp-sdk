using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record GetEc2RecommendationProjectedMetricsRequest
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the instances for which to return recommendation projected metrics.
    /// </summary>
    [JsonPropertyName("instanceArn")]
    public required string InstanceArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The statistic of the projected metrics.
    /// </summary>
    [JsonPropertyName("stat")]
    public required Stat Stat
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The granularity, in seconds, of the projected metrics data points.
    /// </summary>
    [JsonPropertyName("period")]
    public required int Period { get; init; }

    /// <summary>
    /// The timestamp of the first projected metrics data point to return.
    /// </summary>
    [JsonPropertyName("startTime")]
    public required DateTimeOffset StartTime { get; init; }

    /// <summary>
    /// The timestamp of the last projected metrics data point to return.
    /// </summary>
    [JsonPropertyName("endTime")]
    public required DateTimeOffset EndTime { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendationPreferences")]
    public RecommendationPreferences? RecommendationPreferences { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
