using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record ListAutomationRulePreviewRequest
{
    /// <summary>
    /// The type of rule. Only the management account or a delegated administrator can set the ruleType to be OrganizationRule.
    /// </summary>
    [JsonPropertyName("ruleType")]
    public required RuleTypeCreateAutomationRuleRequest RuleType
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationScope")]
    public OrganizationScope? OrganizationScope { get; init; }

    /// <summary>
    /// The types of recommended actions to include in the preview.
    /// </summary>
    [JsonPropertyName("recommendedActionTypes")]
    public required IReadOnlyList<RecommendedActionType> RecommendedActionTypes
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("criteria")]
    public Criteria? Criteria { get; init; }

    /// <summary>
    /// The maximum number of automation rule preview results to return in a single response. Valid range is 1-1000.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("maxResults")]
    public int? MaxResults { get; init; }

    /// <summary>
    /// A token used for pagination to retrieve the next set of results when the response is truncated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("nextToken")]
    public string? NextToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(ListAutomationRulePreviewRequest? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleType.ValueEquals(other.RuleType)
            && OrganizationScope.ValueEquals(other.OrganizationScope)
            && RecommendedActionTypes.ValueEquals(other.RecommendedActionTypes)
            && Criteria.ValueEquals(other.Criteria)
            && MaxResults.ValueEquals(other.MaxResults)
            && NextToken.ValueEquals(other.NextToken)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleType);
        hash.AddValue(OrganizationScope);
        hash.AddValue(RecommendedActionTypes);
        hash.AddValue(Criteria);
        hash.AddValue(MaxResults);
        hash.AddValue(NextToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
