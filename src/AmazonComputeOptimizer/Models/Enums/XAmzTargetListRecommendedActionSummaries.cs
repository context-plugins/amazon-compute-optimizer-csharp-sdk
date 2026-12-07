using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRecommendedActionSummaries>))]
public sealed class XAmzTargetListRecommendedActionSummaries : OpenStringEnum<XAmzTargetListRecommendedActionSummaries>
{
    private XAmzTargetListRecommendedActionSummaries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRecommendedActionSummaries ComputeOptimizerAutomationServiceListRecommendedActionSummaries = new(
        "ComputeOptimizerAutomationService.ListRecommendedActionSummaries");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListRecommendedActionSummaries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListRecommendedActionSummaries => onComputeOptimizerAutomationServiceListRecommendedActionSummaries(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListRecommendedActionSummaries,
        Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceListRecommendedActionSummaries) onComputeOptimizerAutomationServiceListRecommendedActionSummaries();
        else otherwise(Value);
    }
}
