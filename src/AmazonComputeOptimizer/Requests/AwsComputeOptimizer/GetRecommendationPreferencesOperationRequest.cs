using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetRecommendationPreferences operation.
/// </summary>
public sealed record GetRecommendationPreferencesOperationRequest
{
    public required XAmzTargetGetRecommendationPreferences XAmzTarget { get; init; }
}
