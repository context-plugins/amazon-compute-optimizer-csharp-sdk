using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAutomationEvents>))]
public sealed class XAmzTargetListAutomationEvents : OpenStringEnum<XAmzTargetListAutomationEvents>
{
    private XAmzTargetListAutomationEvents(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAutomationEvents ComputeOptimizerAutomationServiceListAutomationEvents = new(
        "ComputeOptimizerAutomationService.ListAutomationEvents");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListAutomationEvents,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListAutomationEvents => onComputeOptimizerAutomationServiceListAutomationEvents(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListAutomationEvents, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceListAutomationEvents) onComputeOptimizerAutomationServiceListAutomationEvents();
        else otherwise(Value);
    }
}
