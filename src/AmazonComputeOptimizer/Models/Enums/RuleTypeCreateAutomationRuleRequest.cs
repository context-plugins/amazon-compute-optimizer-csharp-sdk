using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of rule. Only the management account or a delegated administrator can set the ruleType to be OrganizationRule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleTypeCreateAutomationRuleRequest>))]
public sealed class RuleTypeCreateAutomationRuleRequest : OpenStringEnum<RuleTypeCreateAutomationRuleRequest>
{
    private RuleTypeCreateAutomationRuleRequest(string value) : base(value)
    {
    }

    public static readonly RuleTypeCreateAutomationRuleRequest OrganizationRule = new("OrganizationRule");

    public static readonly RuleTypeCreateAutomationRuleRequest AccountRule = new("AccountRule");

    public TResult Match<TResult>(Func<TResult> onOrganizationRule,
        Func<TResult> onAccountRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == OrganizationRule => onOrganizationRule(),
            _ when this == AccountRule => onAccountRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onOrganizationRule, Action onAccountRule, Action<string> otherwise)
    {
        if (this == OrganizationRule) onOrganizationRule();
        else if (this == AccountRule) onAccountRule();
        else otherwise(Value);
    }
}
