using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the ListRecommendedActionSummaries operation.
/// </summary>
public sealed record ListRecommendedActionSummariesOperationRequest
{
    public required XAmzTargetListRecommendedActionSummaries XAmzTarget { get; init; }
}
