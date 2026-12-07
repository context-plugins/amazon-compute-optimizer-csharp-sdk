using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The updated type of automation rule.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleTypeUpdateAutomationRuleResponse>))]
public sealed class RuleTypeUpdateAutomationRuleResponse : OpenStringEnum<RuleTypeUpdateAutomationRuleResponse>
{
    private RuleTypeUpdateAutomationRuleResponse(string value) : base(value)
    {
    }

    public static readonly RuleTypeUpdateAutomationRuleResponse OrganizationRule = new("OrganizationRule");

    public static readonly RuleTypeUpdateAutomationRuleResponse AccountRule = new("AccountRule");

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
