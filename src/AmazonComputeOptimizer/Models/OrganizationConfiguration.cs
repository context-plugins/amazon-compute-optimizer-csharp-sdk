using System;
using System.Collections.Generic;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Extensions;
using AmazonComputeOptimizer.Core.Models;
using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Models;

public record OrganizationConfiguration
{
    /// <summary>
    /// Specifies when organization rules should be applied relative to account rules.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("ruleApplyOrder")]
    public RuleApplyOrder? RuleApplyOrder { get; init; }

    /// <summary>
    /// List of specific Amazon Web Services account IDs where the organization rule should be applied.
    /// </summary>
    [JsonIgnore(Condition = JsonIgnoreCondition.WhenWritingNull)]
    [JsonPropertyName("accountIds")]
    public IReadOnlyList<string>? AccountIds { get; init; }

    [JsonExtensionData]
    public AdditionalProperties AdditionalProperties { get; init; } = [];

    public virtual bool Equals(OrganizationConfiguration? other)
    {
        if (ReferenceEquals(this, other))
            return true;

        if (other is null || EqualityContract != other.EqualityContract)
            return false;

        return RuleApplyOrder.ValueEquals(other.RuleApplyOrder)
            && AccountIds.ValueEquals(other.AccountIds)
            && AdditionalProperties.ValueEquals(other.AdditionalProperties);
    }

    public override int GetHashCode()
    {
        var hash = new HashCode();
        hash.Add(EqualityContract);
        hash.AddValue(RuleApplyOrder);
        hash.AddValue(AccountIds);
        hash.AddValue(AdditionalProperties);

        return hash.ToHashCode();
    }
}
