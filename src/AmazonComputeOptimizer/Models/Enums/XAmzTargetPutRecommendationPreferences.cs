using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetPutRecommendationPreferences>))]
public sealed class XAmzTargetPutRecommendationPreferences : OpenStringEnum<XAmzTargetPutRecommendationPreferences>
{
    private XAmzTargetPutRecommendationPreferences(string value) : base(value)
    {
    }

    public static readonly XAmzTargetPutRecommendationPreferences ComputeOptimizerServicePutRecommendationPreferences = new(
        "ComputeOptimizerService.PutRecommendationPreferences");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServicePutRecommendationPreferences,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServicePutRecommendationPreferences => onComputeOptimizerServicePutRecommendationPreferences(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServicePutRecommendationPreferences, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServicePutRecommendationPreferences) onComputeOptimizerServicePutRecommendationPreferences();
        else otherwise(Value);
    }
}
