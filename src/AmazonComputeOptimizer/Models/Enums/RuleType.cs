using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// The type of automation rule (OrganizationRule or AccountRule).
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleType>))]
public sealed class RuleType : OpenStringEnum<RuleType>
{
    private RuleType(string value) : base(value)
    {
    }

    public static readonly RuleType OrganizationRule = new("OrganizationRule");

    public static readonly RuleType AccountRule = new("AccountRule");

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
