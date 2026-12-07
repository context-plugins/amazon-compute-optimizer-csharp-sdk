using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record UpdateEnrollmentConfigurationResponse
{
    /// <summary>
    /// The updated enrollment status.
    /// </summary>
    [JsonPropertyName("status")]
    public required StatusUpdateEnrollmentConfigurationResponse Status
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The reason for the updated enrollment status.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("statusReason")]
    public string? StatusReason { get; init; }

    /// <summary>
    /// The timestamp when the enrollment configuration was last updated.
    /// </summary>
    [JsonPropertyName("lastUpdatedTimestamp")]
    public required string LastUpdatedTimestamp
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
