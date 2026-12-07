using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetTagResource>))]
public sealed class XAmzTargetTagResource : OpenStringEnum<XAmzTargetTagResource>
{
    private XAmzTargetTagResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetTagResource ComputeOptimizerAutomationServiceTagResource = new(
        "ComputeOptimizerAutomationService.TagResource");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceTagResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceTagResource => onComputeOptimizerAutomationServiceTagResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceTagResource, Action<string> otherwise)
    {
        if (this == ComputeOptimizerAutomationServiceTagResource) onComputeOptimizerAutomationServiceTagResource();
        else otherwise(Value);
    }
}
