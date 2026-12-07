using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetRecommendationSummaries operation.
/// </summary>
public sealed record GetRecommendationSummariesOperationRequest
{
    public required XAmzTargetGetRecommendationSummaries XAmzTarget { get; init; }
}
