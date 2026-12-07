using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsComputeOptimizerAutomationEventApi>))]
public sealed class XAmzTargetAwsComputeOptimizerAutomationEventApi : OpenStringEnum<XAmzTargetAwsComputeOptimizerAutomationEventApi>
{
    private XAmzTargetAwsComputeOptimizerAutomationEventApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsComputeOptimizerAutomationEventApi ComputeOptimizerAutomationServiceGetAutomationEvent = new(
        "ComputeOptimizerAutomationService.GetAutomationEvent");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceGetAutomationEvent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceGetAutomationEvent => onComputeOptimizerAutomationServiceGetAutomationEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceGetAutomationEvent, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceGetAutomationEvent) onComputeOptimizerAutomationServiceGetAutomationEvent();
        else otherwise(Value);
    }
}
