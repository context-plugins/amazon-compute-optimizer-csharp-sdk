using System;
using System.Text.Json.Serialization;
using AmazonComputeOptimizer.Core.Enum;

namespace AmazonComputeOptimizer.Models.Enums;

[JsonConverter(typeof(StringEnumConverter<XAmzTargetAwsComputeOptimizerAwsComputeOptimizerApi>))]
public sealed class XAmzTargetAwsComputeOptimizerAwsComputeOptimizerApi : OpenStringEnum<XAmzTargetAwsComputeOptimizerAwsComputeOptimizerApi>
{
    private XAmzTargetAwsComputeOptimizerAwsComputeOptimizerApi(string value) : base(value)
    {
    }

    public static readonly XAmzTargetAwsComputeOptimizerAwsComputeOptimizerApi ComputeOptimizerServiceDeleteRecommendationPreferences = new(
        "ComputeOptimizerService.DeleteRecommendationPreferences");

    public TResult Match<TResult>(Func<TResult> onComputeOptimizerServiceDeleteRecommendationPreferences,
        Func<string, TResult> otherwise) =>
        this switch
        {
            _ when this ==
                ComputeOptimizerServiceDeleteRecommendationPreferences => onComputeOptimizerServiceDeleteRecommendationPreferences(),
            _ => otherwise(Value)
        };

    public void Match(Action onComputeOptimizerServiceDeleteRecommendationPreferences, Action<string> otherwise)
    {
        if (this ==
            ComputeOptimizerServiceDeleteRecommendationPreferences) onComputeOptimizerServiceDeleteRecommendationPreferences();
        else otherwise(Value);
    }
}
