using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListAutomationRulePreviewSummaries>))]
public sealed class XAmzTargetListAutomationRulePreviewSummaries : OpenStringEnum<XAmzTargetListAutomationRulePreviewSummaries>
{
    private XAmzTargetListAutomationRulePreviewSummaries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListAutomationRulePreviewSummaries ComputeOptimizerAutomationServiceListAutomationRulePreviewSummaries = new(
        "ComputeOptimizerAutomationService.ListAutomationRulePreviewSummaries");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListAutomationRulePreviewSummaries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListAutomationRulePreviewSummaries => onComputeOptimizerAutomationServiceListAutomationRulePreviewSummaries(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListAutomationRulePreviewSummaries,
        Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceListAutomationRulePreviewSummaries) onComputeOptimizerAutomationServiceListAutomationRulePreviewSummaries();
        else otherwise(Value);
    }
}
