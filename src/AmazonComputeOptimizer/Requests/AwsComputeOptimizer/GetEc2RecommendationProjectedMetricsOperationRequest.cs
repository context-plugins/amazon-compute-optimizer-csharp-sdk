using AmazonComputeOptimizer.Models.Enums;

namespace AmazonComputeOptimizer.Requests.AwsComputeOptimizer;

/// <summary>
/// The inputs of the GetEc2RecommendationProjectedMetrics operation.
/// </summary>
public sealed record GetEc2RecommendationProjectedMetricsOperationRequest
{
    public required XAmzTargetGetEc2RecommendationProjectedMetrics XAmzTarget { get; init; }
}
