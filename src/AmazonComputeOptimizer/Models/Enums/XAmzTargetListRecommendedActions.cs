using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetListRecommendedActions>))]
public sealed class XAmzTargetListRecommendedActions : OpenStringEnum<XAmzTargetListRecommendedActions>
{
    private XAmzTargetListRecommendedActions(string value) : base(value)
    {
    }

    public static readonly XAmzTargetListRecommendedActions ComputeOptimizerAutomationServiceListRecommendedActions = new(
        "ComputeOptimizerAutomationService.ListRecommendedActions");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerAutomationServiceListRecommendedActions,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerAutomationServiceListRecommendedActions => onComputeOptimizerAutomationServiceListRecommendedActions(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerAutomationServiceListRecommendedActions, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerAutomationServiceListRecommendedActions) onComputeOptimizerAutomationServiceListRecommendedActions();
        else otherwise(Value);
    }
}
