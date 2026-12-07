using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.Operations;

/// <summary>
/// The inputs of the GetRdsDatabaseRecommendationProjectedMetrics operation.
/// </summary>
public sealed record GetRdsDatabaseRecommendationProjectedMetricsOperationRequest
{
    public required XAmzTargetGetRdsDatabaseRecommendationProjectedMetrics XAmzTarget { get; init; }
}
