using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetEcsServiceRecommendationProjectedMetrics operation.
/// </summary>
public sealed record GetEcsServiceRecommendationProjectedMetricsOperationRequest
{
    public required XAmzTargetGetEcsServiceRecommendationProjectedMetrics XAmzTarget { get; init; }
}
