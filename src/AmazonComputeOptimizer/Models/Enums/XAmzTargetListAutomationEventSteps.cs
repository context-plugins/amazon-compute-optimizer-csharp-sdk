using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAutomationEventSteps>))]
public sealed class XAmzTargetListAutomationEventSteps : OpenStringEnum<XAmzTargetListAutomationEventSteps>
{
    private XAmzTargetListAutomationEventSteps(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAutomationEventSteps ComputeOptimizerAutomationServiceListAutomationEventSteps = new(
        "ComputeOptimizerAutomationService.ListAutomationEventSteps");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListAutomationEventSteps,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListAutomationEventSteps => onComputeOptimizerAutomationServiceListAutomationEventSteps(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListAutomationEventSteps, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceListAutomationEventSteps) onComputeOptimizerAutomationServiceListAutomationEventSteps();
        else otherwise(Value);
    }
}
