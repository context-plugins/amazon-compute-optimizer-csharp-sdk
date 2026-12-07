using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetExportAutoScalingGroupRecommendations>))]
public sealed class XAmzTargetExportAutoScalingGroupRecommendations : OpenStringEnum<XAmzTargetExportAutoScalingGroupRecommendations>
{
    private XAmzTargetExportAutoScalingGroupRecommendations(string value) : base(value)
    {
    }

    public static readonly XAmzTargetExportAutoScalingGroupRecommendations ComputeOptimizerServiceExportAutoScalingGroupRecommendations = new(
        "ComputeOptimizerService.ExportAutoScalingGroupRecommendations");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceExportAutoScalingGroupRecommendations,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceExportAutoScalingGroupRecommendations => onComputeOptimizerServiceExportAutoScalingGroupRecommendations(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceExportAutoScalingGroupRecommendations, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceExportAutoScalingGroupRecommendations) onComputeOptimizerServiceExportAutoScalingGroupRecommendations();
        else otherwise(Value);
    }
}
