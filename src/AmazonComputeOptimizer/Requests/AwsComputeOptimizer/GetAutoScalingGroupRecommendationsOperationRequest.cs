using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetAutoScalingGroupRecommendations operation.
/// </summary>
public sealed record GetAutoScalingGroupRecommendationsOperationRequest
{
    public required XAmzTargetGetAutoScalingGroupRecommendations XAmzTarget { get; init; }
}
