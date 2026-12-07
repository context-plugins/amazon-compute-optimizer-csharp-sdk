using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record GetAutomationRuleResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleArn")]
    public string? RuleArn { get; init; }

    /// <summary>
    /// The unique identifier of the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleId")]
    public string? RuleId { get; init; }

    /// <summary>
    /// The name of the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description of the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleType")]
    public RuleTypeGetAutomationRuleResponse? RuleType { get; init; }

    /// <summary>
    /// The revision number of the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleRevision")]
    public int? RuleRevision { get; init; }

    /// <summary>
    /// The 12-digit Amazon Web Services account ID that owns this automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountId")]
    public string? AccountId { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationConfiguration")]
    public OrganizationConfiguration? OrganizationConfiguration { get; init; }

    /// <summary>
    /// A string representation of a decimal number between 0 and 1 (having up to 30 digits after the decimal point) that determines the priority of the rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public string? Priority { get; init; }

    /// <summary>
    /// List of recommended action types that this rule can execute.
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
    /// The current status of the automation rule (Active or Inactive).
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusAwsComputeOptimizerAutomationRuleApi? Status { get; init; }

    /// <summary>
    /// The tags associated with the automation rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("tags")]
    public IReadOnlyList<AcoAutomationTag>? Tags { get; init; }

    /// <summary>
    /// The timestamp when the automation rule was created.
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

    public virtual bool Equals(GetAutomationRuleResponse? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleArn.ValueEquals(other.RuleArn)
            && RuleId.ValueEquals(other.RuleId)
            && Name.ValueEquals(other.Name)
            && Description.ValueEquals(other.Description)
            && RuleType.ValueEquals(other.RuleType)
            && RuleRevision.ValueEquals(other.RuleRevision)
            && AccountId.ValueEquals(other.AccountId)
            && OrganizationConfiguration.ValueEquals(other.OrganizationConfiguration)
            && Priority.ValueEquals(other.Priority)
            && RecommendedActionTypes.ValueEquals(other.RecommendedActionTypes)
            && Criteria.ValueEquals(other.Criteria)
            && Schedule.ValueEquals(other.Schedule)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
            && LastUpdatedTimestamp.ValueEquals(other.LastUpdatedTimestamp)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleArn);
        hash.AddValue(RuleId);
        hash.AddValue(Name);
        hash.AddValue(Description);
        hash.AddValue(RuleType);
        hash.AddValue(RuleRevision);
        hash.AddValue(AccountId);
        hash.AddValue(OrganizationConfiguration);
        hash.AddValue(Priority);
        hash.AddValue(RecommendedActionTypes);
        hash.AddValue(Criteria);
        hash.AddValue(Schedule);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(LastUpdatedTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
