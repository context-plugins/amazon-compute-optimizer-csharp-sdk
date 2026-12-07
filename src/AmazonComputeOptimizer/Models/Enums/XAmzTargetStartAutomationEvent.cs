using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetStartAutomationEvent>))]
public sealed class XAmzTargetStartAutomationEvent : OpenStringEnum<XAmzTargetStartAutomationEvent>
{
    private XAmzTargetStartAutomationEvent(string value) : base(value)
    {
    }

    public static readonly XAmzTargetStartAutomationEvent ComputeOptimizerAutomationServiceStartAutomationEvent = new(
        "ComputeOptimizerAutomationService.StartAutomationEvent");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceStartAutomationEvent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceStartAutomationEvent => onComputeOptimizerAutomationServiceStartAutomationEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceStartAutomationEvent, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceStartAutomationEvent) onComputeOptimizerAutomationServiceStartAutomationEvent();
        else otherwise(Value);
    }
}
