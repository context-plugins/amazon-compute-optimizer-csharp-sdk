using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUpdateAutomationRule>))]
public sealed class XAmzTargetUpdateAutomationRule : OpenStringEnum<XAmzTargetUpdateAutomationRule>
{
    private XAmzTargetUpdateAutomationRule(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUpdateAutomationRule ComputeOptimizerAutomationServiceUpdateAutomationRule = new(
        "ComputeOptimizerAutomationService.UpdateAutomationRule");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceUpdateAutomationRule,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceUpdateAutomationRule => onComputeOptimizerAutomationServiceUpdateAutomationRule(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceUpdateAutomationRule, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceUpdateAutomationRule) onComputeOptimizerAutomationServiceUpdateAutomationRule();
        else otherwise(Value);
    }
}
