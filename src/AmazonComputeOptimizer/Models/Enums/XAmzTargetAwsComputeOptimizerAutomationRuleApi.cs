using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsComputeOptimizerAutomationRuleApi>))]
public sealed class XAmzTargetAwsComputeOptimizerAutomationRuleApi : OpenStringEnum<XAmzTargetAwsComputeOptimizerAutomationRuleApi>
{
    private XAmzTargetAwsComputeOptimizerAutomationRuleApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsComputeOptimizerAutomationRuleApi ComputeOptimizerAutomationServiceCreateAutomationRule = new(
        "ComputeOptimizerAutomationService.CreateAutomationRule");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceCreateAutomationRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceCreateAutomationRule => onComputeOptimizerAutomationServiceCreateAutomationRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceCreateAutomationRule, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceCreateAutomationRule) onComputeOptimizerAutomationServiceCreateAutomationRule();
        else otherwise(Value);
    }
}
