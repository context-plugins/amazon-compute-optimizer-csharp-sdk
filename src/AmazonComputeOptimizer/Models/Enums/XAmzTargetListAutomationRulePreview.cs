using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAutomationRulePreview>))]
public sealed class XAmzTargetListAutomationRulePreview : OpenStringEnum<XAmzTargetListAutomationRulePreview>
{
    private XAmzTargetListAutomationRulePreview(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAutomationRulePreview ComputeOptimizerAutomationServiceListAutomationRulePreview = new(
        "ComputeOptimizerAutomationService.ListAutomationRulePreview");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListAutomationRulePreview,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListAutomationRulePreview => onComputeOptimizerAutomationServiceListAutomationRulePreview(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListAutomationRulePreview, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceListAutomationRulePreview) onComputeOptimizerAutomationServiceListAutomationRulePreview();
        else otherwise(Value);
    }
}
