using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEcsServiceRecommendationProjectedMetrics>))]
public sealed class XAmzTargetGetEcsServiceRecommendationProjectedMetrics : OpenStringEnum<XAmzTargetGetEcsServiceRecommendationProjectedMetrics>
{
    private XAmzTargetGetEcsServiceRecommendationProjectedMetrics(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEcsServiceRecommendationProjectedMetrics ComputeOptimizerServiceGetEcsServiceRecommendationProjectedMetrics = new(
        "ComputeOptimizerService.GetECSServiceRecommendationProjectedMetrics");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetEcsServiceRecommendationProjectedMetrics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetEcsServiceRecommendationProjectedMetrics => onComputeOptimizerServiceGetEcsServiceRecommendationProjectedMetrics(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetEcsServiceRecommendationProjectedMetrics,
        Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetEcsServiceRecommendationProjectedMetrics) onComputeOptimizerServiceGetEcsServiceRecommendationProjectedMetrics();
        else otherwise(Value);
    }
}
