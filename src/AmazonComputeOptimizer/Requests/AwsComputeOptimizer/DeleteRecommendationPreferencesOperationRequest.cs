using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the DeleteRecommendationPreferences operation.
/// </summary>
public sealed record DeleteRecommendationPreferencesOperationRequest
{
    public required XAmzTargetAwsComputeOptimizerAwsComputeOptimizerApi XAmzTarget { get; init; }
}
