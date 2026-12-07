using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetGetEffectiveRecommendationPreferences>))]
public sealed class XAmzTargetGetEffectiveRecommendationPreferences : OpenStringEnum<XAmzTargetGetEffectiveRecommendationPreferences>
{
    private XAmzTargetGetEffectiveRecommendationPreferences(string value) : base(value)
    {
    }

    public static readonly XAmzTargetGetEffectiveRecommendationPreferences ComputeOptimizerServiceGetEffectiveRecommendationPreferences = new(
        "ComputeOptimizerService.GetEffectiveRecommendationPreferences");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceGetEffectiveRecommendationPreferences,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceGetEffectiveRecommendationPreferences => onComputeOptimizerServiceGetEffectiveRecommendationPreferences(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceGetEffectiveRecommendationPreferences, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceGetEffectiveRecommendationPreferences) onComputeOptimizerServiceGetEffectiveRecommendationPreferences();
        else otherwise(Value);
    }
}
