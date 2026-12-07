using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Models;

namespace AmazonComputeOptimizer.Models;

public record GetAutomationRuleRequest
{
    /// <summary>
    /// The ARN of the rule to retrieve.
    /// </summary>
    [JsonPropertyName("ruleArn")]
    public required string RuleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];
}
