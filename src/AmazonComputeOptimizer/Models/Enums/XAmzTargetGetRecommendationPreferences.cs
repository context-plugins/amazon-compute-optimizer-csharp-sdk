using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetRecommendationPreferences>))]
public sealed class XAmzTargetGetRecommendationPreferences : OpenStringEnum<XAmzTargetGetRecommendationPreferences>
{
    private XAmzTargetGetRecommendationPreferences(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetRecommendationPreferences ComputeOptimizerServiceGetRecommendationPreferences = new(
        "ComputeOptimizerService.GetRecommendationPreferences");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetRecommendationPreferences,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetRecommendationPreferences => onComputeOptimizerServiceGetRecommendationPreferences(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetRecommendationPreferences, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetRecommendationPreferences) onComputeOptimizerServiceGetRecommendationPreferences();
        else otherwise(Value);
    }
}
