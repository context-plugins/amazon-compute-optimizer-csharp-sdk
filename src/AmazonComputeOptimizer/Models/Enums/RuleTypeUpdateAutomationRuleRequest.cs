using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The updated type of automation rule. Can be either OrganizationRule for organization-wide rules or AccountRule for account-specific rules.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleTypeUpdateAutomationRuleRequest>))]
public sealed class RuleTypeUpdateAutomationRuleRequest : OpenStringEnum<RuleTypeUpdateAutomationRuleRequest>
{
    private RuleTypeUpdateAutomationRuleRequest(string value) : base(value)
    {
    }

    public static readonly RuleTypeUpdateAutomationRuleRequest OrganizationRule = new("OrganizationRule");

    public static readonly RuleTypeUpdateAutomationRuleRequest AccountRule = new("AccountRule");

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
