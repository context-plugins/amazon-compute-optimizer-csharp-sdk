using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEc2RecommendationProjectedMetrics>))]
public sealed class XAmzTargetGetEc2RecommendationProjectedMetrics : OpenStringEnum<XAmzTargetGetEc2RecommendationProjectedMetrics>
{
    private XAmzTargetGetEc2RecommendationProjectedMetrics(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEc2RecommendationProjectedMetrics ComputeOptimizerServiceGetEc2RecommendationProjectedMetrics = new(
        "ComputeOptimizerService.GetEC2RecommendationProjectedMetrics");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetEc2RecommendationProjectedMetrics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetEc2RecommendationProjectedMetrics => onComputeOptimizerServiceGetEc2RecommendationProjectedMetrics(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetEc2RecommendationProjectedMetrics, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetEc2RecommendationProjectedMetrics) onComputeOptimizerServiceGetEc2RecommendationProjectedMetrics();
        else otherwise(Value);
    }
}
