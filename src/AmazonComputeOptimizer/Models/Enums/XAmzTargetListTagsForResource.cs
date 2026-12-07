using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListTagsForResource>))]
public sealed class XAmzTargetListTagsForResource : OpenStringEnum<XAmzTargetListTagsForResource>
{
    private XAmzTargetListTagsForResource(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListTagsForResource ComputeOptimizerAutomationServiceListTagsForResource = new(
        "ComputeOptimizerAutomationService.ListTagsForResource");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListTagsForResource,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListTagsForResource => onComputeOptimizerAutomationServiceListTagsForResource(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListTagsForResource, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceListTagsForResource) onComputeOptimizerAutomationServiceListTagsForResource();
        else otherwise(Value);
    }
}
