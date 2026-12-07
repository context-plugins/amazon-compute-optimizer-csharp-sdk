using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsComputeOptimizerOperationsApi>))]
public sealed class XAmzTargetAwsComputeOptimizerOperationsApi : OpenStringEnum<XAmzTargetAwsComputeOptimizerOperationsApi>
{
    private XAmzTargetAwsComputeOptimizerOperationsApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsComputeOptimizerOperationsApi ComputeOptimizerAutomationServiceRollbackAutomationEvent = new(
        "ComputeOptimizerAutomationService.RollbackAutomationEvent");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceRollbackAutomationEvent,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceRollbackAutomationEvent => onComputeOptimizerAutomationServiceRollbackAutomationEvent(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceRollbackAutomationEvent, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceRollbackAutomationEvent) onComputeOptimizerAutomationServiceRollbackAutomationEvent();
        else otherwise(Value);
    }
}
