using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetIdleRecommendations>))]
public sealed class XAmzTargetGetIdleRecommendations : OpenStringEnum<XAmzTargetGetIdleRecommendations>
{
    private XAmzTargetGetIdleRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetIdleRecommendations ComputeOptimizerServiceGetIdleRecommendations = new(
        "ComputeOptimizerService.GetIdleRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetIdleRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetIdleRecommendations => onComputeOptimizerServiceGetIdleRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetIdleRecommendations, Action<string> otherwise)
    {
        if (this == ComputeOptimizerServiceGetIdleRecommendations) onComputeOptimizerServiceGetIdleRecommendations();
        else otherwise(Value);
    }
}
