using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAutomationRules>))]
public sealed class XAmzTargetListAutomationRules : OpenStringEnum<XAmzTargetListAutomationRules>
{
    private XAmzTargetListAutomationRules(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAutomationRules ComputeOptimizerAutomationServiceListAutomationRules = new(
        "ComputeOptimizerAutomationService.ListAutomationRules");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListAutomationRules,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListAutomationRules => onComputeOptimizerAutomationServiceListAutomationRules(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListAutomationRules, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceListAutomationRules) onComputeOptimizerAutomationServiceListAutomationRules();
        else otherwise(Value);
    }
}
