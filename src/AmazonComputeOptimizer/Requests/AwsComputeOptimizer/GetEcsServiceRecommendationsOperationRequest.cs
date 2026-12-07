using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetEcsServiceRecommendations operation.
/// </summary>
public sealed record GetEcsServiceRecommendationsOperationRequest
{
    public required XAmzTargetGetEcsServiceRecommendations XAmzTarget { get; init; }
}
