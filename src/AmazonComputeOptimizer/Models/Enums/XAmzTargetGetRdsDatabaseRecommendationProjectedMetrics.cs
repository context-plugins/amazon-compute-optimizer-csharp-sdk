using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRdsDatabaseRecommendationProjectedMetrics>))]
public sealed class XAmzTargetGetRdsDatabaseRecommendationProjectedMetrics : OpenStringEnum<XAmzTargetGetRdsDatabaseRecommendationProjectedMetrics>
{
    private XAmzTargetGetRdsDatabaseRecommendationProjectedMetrics(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRdsDatabaseRecommendationProjectedMetrics ComputeOptimizerServiceGetRdsDatabaseRecommendationProjectedMetrics = new(
        "ComputeOptimizerService.GetRDSDatabaseRecommendationProjectedMetrics");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetRdsDatabaseRecommendationProjectedMetrics,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetRdsDatabaseRecommendationProjectedMetrics => onComputeOptimizerServiceGetRdsDatabaseRecommendationProjectedMetrics(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetRdsDatabaseRecommendationProjectedMetrics,
        Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetRdsDatabaseRecommendationProjectedMetrics) onComputeOptimizerServiceGetRdsDatabaseRecommendationProjectedMetrics();
        else otherwise(Value);
    }
}
