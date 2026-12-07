using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetEffectiveRecommendationPreferences operation.
/// </summary>
public sealed record GetEffectiveRecommendationPreferencesOperationRequest
{
    public required XAmzTargetGetEffectiveRecommendationPreferences XAmzTarget { get; init; }
}
