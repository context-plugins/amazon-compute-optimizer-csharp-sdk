using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAutomationRule>))]
public sealed class XAmzTargetGetAutomationRule : OpenStringEnum<XAmzTargetGetAutomationRule>
{
    private XAmzTargetGetAutomationRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAutomationRule ComputeOptimizerAutomationServiceGetAutomationRule = new(
        "ComputeOptimizerAutomationService.GetAutomationRule");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceGetAutomationRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceGetAutomationRule => onComputeOptimizerAutomationServiceGetAutomationRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceGetAutomationRule, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceGetAutomationRule) onComputeOptimizerAutomationServiceGetAutomationRule();
        else otherwise(Value);
    }
}
