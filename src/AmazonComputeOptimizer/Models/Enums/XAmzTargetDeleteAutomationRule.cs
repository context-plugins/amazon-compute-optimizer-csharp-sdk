using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetDeleteAutomationRule>))]
public sealed class XAmzTargetDeleteAutomationRule : OpenStringEnum<XAmzTargetDeleteAutomationRule>
{
    private XAmzTargetDeleteAutomationRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetDeleteAutomationRule ComputeOptimizerAutomationServiceDeleteAutomationRule = new(
        "ComputeOptimizerAutomationService.DeleteAutomationRule");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceDeleteAutomationRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceDeleteAutomationRule => onComputeOptimizerAutomationServiceDeleteAutomationRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceDeleteAutomationRule, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceDeleteAutomationRule) onComputeOptimizerAutomationServiceDeleteAutomationRule();
        else otherwise(Value);
    }
}
