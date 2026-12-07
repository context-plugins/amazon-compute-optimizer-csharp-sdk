using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetEc2InstanceRecommendations operation.
/// </summary>
public sealed record GetEc2InstanceRecommendationsOperationRequest
{
    public required XAmzTargetGetEc2InstanceRecommendations XAmzTarget { get; init; }
}
