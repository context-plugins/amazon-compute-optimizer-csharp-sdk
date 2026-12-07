using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record CreateAutomationRuleResponse
{
    /// <summary>
    /// The Amazon Resource Name (ARN) of the created rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleArn")]
    public string? RuleArn { get; init; }

    /// <summary>
    /// The unique identifier of the created rule.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleId")]
    public string? RuleId { get; init; }

    /// <summary>
    /// The name of the automation rule. Must be 1-128 characters long and contain only alphanumeric characters, underscores, and hyphens.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// A description of the automation rule. Can be up to 1024 characters long and contain alphanumeric characters, underscores, hyphens, spaces, and certain special characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The type of automation rule. Can be either OrganizationRule for organization-wide rules or AccountRule for account-specific rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleType")]
    public RuleTypeCreateAutomationRuleResponse? RuleType { get; init; }

    /// <summary>
    /// The revision number of the automation rule. This is incremented each time the rule is updated.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleRevision")]
    public int? RuleRevision { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationConfiguration")]
    public OrganizationConfiguration? OrganizationConfiguration { get; init; }

    /// <summary>
    /// The priority level of the automation rule, used to determine execution order when multiple rules apply to the same resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public string? Priority { get; init; }

    /// <summary>
    /// List of recommended action types that this rule can execute, such as SnapshotAndDeleteUnattachedEbsVolume or UpgradeEbsVolumeType.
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
    /// The current status of the automation rule. Can be Active or Inactive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusCreateAutomationRuleResponse? Status { get; init; }

    /// <summary>
    /// A list of key-value pairs used to categorize and organize the automation rule. Maximum of 200 tags allowed.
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

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(CreateAutomationRuleResponse? other)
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
            && OrganizationConfiguration.ValueEquals(other.OrganizationConfiguration)
            && Priority.ValueEquals(other.Priority)
            && RecommendedActionTypes.ValueEquals(other.RecommendedActionTypes)
            && Criteria.ValueEquals(other.Criteria)
            && Schedule.ValueEquals(other.Schedule)
            && Status.ValueEquals(other.Status)
            && Tags.ValueEquals(other.Tags)
            && CreatedTimestamp.ValueEquals(other.CreatedTimestamp)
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
        hash.AddValue(OrganizationConfiguration);
        hash.AddValue(Priority);
        hash.AddValue(RecommendedActionTypes);
        hash.AddValue(Criteria);
        hash.AddValue(Schedule);
        hash.AddValue(Status);
        hash.AddValue(Tags);
        hash.AddValue(CreatedTimestamp);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
