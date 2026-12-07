using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the PutRecommendationPreferences operation.
/// </summary>
public sealed record PutRecommendationPreferencesOperationRequest
{
    public required XAmzTargetPutRecommendationPreferences XAmzTarget { get; init; }
}
