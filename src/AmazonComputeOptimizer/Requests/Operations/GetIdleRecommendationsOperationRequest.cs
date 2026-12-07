using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the GetIdleRecommendations operation.
/// </summary>
public sealed record GetIdleRecommendationsOperationRequest
{
    public required XAmzTargetGetIdleRecommendations XAmzTarget { get; init; }
}
