using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRecommendationSummaries>))]
public sealed class XAmzTargetGetRecommendationSummaries : OpenStringEnum<XAmzTargetGetRecommendationSummaries>
{
    private XAmzTargetGetRecommendationSummaries(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRecommendationSummaries ComputeOptimizerServiceGetRecommendationSummaries = new(
        "ComputeOptimizerService.GetRecommendationSummaries");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetRecommendationSummaries,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetRecommendationSummaries => onComputeOptimizerServiceGetRecommendationSummaries(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetRecommendationSummaries, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetRecommendationSummaries) onComputeOptimizerServiceGetRecommendationSummaries();
        else otherwise(Value);
    }
}
