using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the GetRdsDatabaseRecommendations operation.
/// </summary>
public sealed record GetRdsDatabaseRecommendationsOperationRequest
{
    public required XAmzTargetGetRdsDatabaseRecommendations XAmzTarget { get; init; }
}
