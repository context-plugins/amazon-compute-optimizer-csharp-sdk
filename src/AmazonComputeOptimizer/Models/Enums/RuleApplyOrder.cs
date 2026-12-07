using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

/// <summary>
/// Specifies when organization rules should be applied relative to account rules.
/// </summary>
[JsonConverter(typeof(StringEnumConverter<RuleApplyOrder>))]
public sealed class RuleApplyOrder : OpenStringEnum<RuleApplyOrder>
{
    private RuleApplyOrder(string value) : base(value)
    {
    }

    public static readonly RuleApplyOrder BeforeAccountRules = new("BeforeAccountRules");

    public static readonly RuleApplyOrder AfterAccountRules = new("AfterAccountRules");

    public TResult Match<TResult>(Func<TResult> onBeforeAccountRules,
        Func<TResult> onAfterAccountRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this == BeforeAccountRules => onBeforeAccountRules(),
            _ when this == AfterAccountRules => onAfterAccountRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onBeforeAccountRules, Action onAfterAccountRules, Action<string> otherwise)
    {
        if (this == BeforeAccountRules) onBeforeAccountRules();
        else if (this == AfterAccountRules) onAfterAccountRules();
        else otherwise(Value);
    }
}
