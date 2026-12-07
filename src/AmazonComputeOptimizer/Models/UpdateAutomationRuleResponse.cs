using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record UpdateAutomationRuleResponse
{
    /// <summary>
    /// The ARN of the updated rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleArn")]
    public string? RuleArn { get; init; }

    /// <summary>
    /// The new revision number of the updated rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleRevision")]
    public int? RuleRevision { get; init; }

    /// <summary>
    /// The updated name of the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The updated description of the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The updated type of automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleType")]
    public RuleTypeUpdateAutomationRuleResponse? RuleType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationConfiguration")]
    public OrganizationConfiguration? OrganizationConfiguration { get; init; }

    /// <summary>
    /// The updated priority level of the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public string? Priority { get; init; }

    /// <summary>
    /// The updated list of recommended action types.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("recommendedActionTypes")]
    public IReadOnlyList<RecommendedActionType>? RecommendedActionTypes { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("criteria")]
    public Criteria? Criteria { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("schedule")]
    public Schedule? Schedule { get; init; }

    /// <summary>
    /// The updated status of the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusUpdateAutomationRuleResponse? Status { get; init; }

    /// <summary>
    /// The timestamp when the automation rule was originally created.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("createdTimestamp")]
    public string? CreatedTimestamp { get; init; }

    /// <summary>
    /// The timestamp when the automation rule was last updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("lastUpdatedTimestamp")]
    public string? LastUpdatedTimestamp { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateAutomationRuleResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleArn.ValueEquals(other.RuleArn)
            && RuleRevision.ValueEquals(other.RuleRevision)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && RuleType.ValueEquals(other.RuleType)
            && OrganizationConfiguration.ValueEquals(other.OrganizationConfiguration)
            && Priority.ValueEquals(other.Priority)
            && RecommendedActionTypes.ValueEquals(other.RecommendedActionTypes)
            && Criteria.ValueEquals(other.Criteria)
            && Schedule.ValueEquals(other.Schedule)
            && Status.ValueEquals(other.Status)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && LastUpdatedTimestamp.ValueEquals(other.LastUpdatedTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleArn);
        hash.AddValue(RuleRevision);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(RuleType);
        hash.AddValue(OrganizationConfiguration);
        hash.AddValue(Priority);
        hash.AddValue(RecommendedActionTypes);
        hash.AddValue(Criteria);
        hash.AddValue(Schedule);
        hash.AddValue(Status);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(LastUpdatedTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
