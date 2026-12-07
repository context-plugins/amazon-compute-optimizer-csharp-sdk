using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the ListRecommendedActions operation.
/// </summary>
public sealed record ListRecommendedActionsOperationRequest
{
    public required XAmzTargetListRecommendedActions XAmzTarget { get; init; }
}
