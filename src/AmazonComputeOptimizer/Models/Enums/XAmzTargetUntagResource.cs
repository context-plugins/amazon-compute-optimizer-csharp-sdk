using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetUntagResource>))]
public sealed class XAmzTargetUntagResource : OpenStringEnum<XAmzTargetUntagResource>
{
    private XAmzTargetUntagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetUntagResource ComputeOptimizerAutomationServiceUntagResource = new(
        "ComputeOptimizerAutomationService.UntagResource");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceUntagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceUntagResource => onComputeOptimizerAutomationServiceUntagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceUntagResource, Action<string> otherwise)
    {
        if (this == ComputeOptimizerAutomationServiceUntagResource) onComputeOptimizerAutomationServiceUntagResource();
        else otherwise(Value);
    }
}
