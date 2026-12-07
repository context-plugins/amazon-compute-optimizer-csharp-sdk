using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAutomationEventSummaries>))]
public sealed class XAmzTargetListAutomationEventSummaries : OpenStringEnum<XAmzTargetListAutomationEventSummaries>
{
    private XAmzTargetListAutomationEventSummaries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAutomationEventSummaries ComputeOptimizerAutomationServiceListAutomationEventSummaries = new(
        "ComputeOptimizerAutomationService.ListAutomationEventSummaries");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListAutomationEventSummaries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListAutomationEventSummaries => onComputeOptimizerAutomationServiceListAutomationEventSummaries(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListAutomationEventSummaries, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceListAutomationEventSummaries) onComputeOptimizerAutomationServiceListAutomationEventSummaries();
        else otherwise(Value);
    }
}
