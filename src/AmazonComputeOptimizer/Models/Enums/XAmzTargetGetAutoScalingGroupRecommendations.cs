using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetAutoScalingGroupRecommendations>))]
public sealed class XAmzTargetGetAutoScalingGroupRecommendations : OpenStringEnum<XAmzTargetGetAutoScalingGroupRecommendations>
{
    private XAmzTargetGetAutoScalingGroupRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetAutoScalingGroupRecommendations ComputeOptimizerServiceGetAutoScalingGroupRecommendations = new(
        "ComputeOptimizerService.GetAutoScalingGroupRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetAutoScalingGroupRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetAutoScalingGroupRecommendations => onComputeOptimizerServiceGetAutoScalingGroupRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetAutoScalingGroupRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetAutoScalingGroupRecommendations) onComputeOptimizerServiceGetAutoScalingGroupRecommendations();
        else otherwise(Value);
    }
}
