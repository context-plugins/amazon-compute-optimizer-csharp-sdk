using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record UpdateAutomationRuleRequest
{
    /// <summary>
    /// The ARN of the rule to update.
    /// </summary>
    [JsonPropertyName("ruleArn")]
    public required string RuleArn
    {
        get;
        init => field = value ?? throw new ArgumentNullException(nameof(value));
    }

    /// <summary>
    /// The revision number of the rule to update.
    /// </summary>
    [JsonPropertyName("ruleRevision")]
    public required int RuleRevision { get; init; }

    /// <summary>
    /// The updated name of the automation rule. Must be 1-128 characters long and contain only alphanumeric characters, underscores, and hyphens.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("name")]
    public string? Name { get; init; }

    /// <summary>
    /// The updated description of the automation rule. Can be up to 1024 characters long and contain alphanumeric characters, underscores, hyphens, spaces, and certain special characters.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("description")]
    public string? Description { get; init; }

    /// <summary>
    /// The updated type of automation rule. Can be either OrganizationRule for organization-wide rules or AccountRule for account-specific rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleType")]
    public RuleTypeUpdateAutomationRuleRequest? RuleType { get; init; }

    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("organizationConfiguration")]
    public OrganizationConfiguration? OrganizationConfiguration { get; init; }

    /// <summary>
    /// The updated priority level of the automation rule, used to determine execution order when multiple rules apply to the same resource.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("priority")]
    public string? Priority { get; init; }

    /// <summary>
    /// Updated list of recommended action types that this rule can execute, such as SnapshotAndDeleteUnattachedEbsVolume or UpgradeEbsVolumeType.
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
    /// The updated status of the automation rule. Can be Active or Inactive.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("status")]
    public StatusUpdateAutomationRuleRequest? Status { get; init; }

    /// <summary>
    /// A unique, case-sensitive identifier that you provide to ensure the idempotency of the request. Must be 1-64 characters long and contain only alphanumeric characters, underscores, and hyphens.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("clientToken")]
    public string? ClientToken { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(UpdateAutomationRuleRequest? other)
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
            && ClientToken.ValueEquals(other.ClientToken)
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
        hash.AddValue(ClientToken);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
