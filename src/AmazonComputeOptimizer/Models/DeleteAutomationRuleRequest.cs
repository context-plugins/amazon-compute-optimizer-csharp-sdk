using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record DeleteAutomationRuleRequest
{
    /// <summary>
    /// The ARN of the rule to delete.
    /// </summary>
    [JsonPropertyName("ruleArn")]
    public required string RuleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision number of the rule to delete.
    /// </summary>
    [JsonPropertyName("ruleRevision")]
    public required int RuleRevision { get; init; }

    /// <summary>
    /// A unique identifier to ensure idempotency of the request.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
